using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NewLife;
using NewLife.Log;
using NewLife.Remoting;
using NewLife.Remoting.Clients;
using Xunit;

namespace XUnitTest.Clients;

public class ApiContextClientBaseTests
{
    private sealed class TestModel
    {
        public String? Name { get; set; }
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
        public Func<HttpRequestMessage, HttpResponseMessage>? Respond { get; set; }

        public String? RequestText { get; private set; }

        public Byte[]? RequestBytes { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.Content != null)
            {
                RequestBytes = await request.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                RequestText = Encoding.UTF8.GetString(RequestBytes);
            }

            return Respond?.Invoke(request) ?? new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new ByteArrayContent("{\"code\":0,\"data\":{\"name\":\"ok\"}}".GetBytes())
                {
                    Headers = { ContentType = new MediaTypeHeaderValue("application/json") }
                }
            };
        }
    }

    private sealed class TestableHttpClient : ApiHttpClient
    {
        private readonly HttpMessageHandler _handler;

        public TestableHttpClient(HttpMessageHandler handler) : base("http://127.0.0.1:8080") => _handler = handler;

        protected override HttpClient CreateClient() => new(_handler)
        {
            Timeout = TimeSpan.FromMilliseconds(Timeout)
        };
    }

    private sealed class TestClient : ClientBase
    {
        public TestClient(ApiHttpClient client)
        {
            Features = (Features)0;
            Client = client;
        }
    }

    private sealed class CaptureLog : Logger
    {
        private readonly StringBuilder _sb = new();

        public String GetText()
        {
            lock (_sb) return _sb.ToString();
        }

        protected override void OnWrite(LogLevel level, String format, params Object?[] args)
        {
            var msg = args == null || args.Length == 0 ? format : String.Format(format, args);
            lock (_sb) _sb.AppendLine(msg);
        }
    }

    private static HttpResponseMessage JsonResponse(String raw, HttpStatusCode status = HttpStatusCode.OK)
        => new(status)
        {
            Content = new ByteArrayContent(raw.GetBytes())
            {
                Headers = { ContentType = new MediaTypeHeaderValue("application/json") }
            }
        };

    [Fact(DisplayName = "ClientBase上下文重载获取原始请求响应")]
    public async Task InvokeAsync_WithContextUsesRawPayloads()
    {
        var rawResponse = "{\"code\":0,\"data\":{\"name\":\"client\"},\"extra\":\"keep\"}";
        var handler = new RecordingHandler { Respond = _ => JsonResponse(rawResponse) };
        using var http = new TestableHttpClient(handler);
        using var client = new TestClient(http);
        var context = new ApiContext();

        var result = await client.InvokeAsync<TestModel>("Test/Save", new { name = "request" }, context, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("client", result!.Name);
        Assert.Equal("POST", context.Method);
        Assert.Equal(handler.RequestText, context.RequestText);
        Assert.Equal(handler.RequestBytes, context.RequestBytes);
        Assert.Equal(rawResponse, context.ResponseText);
        Assert.Equal(rawResponse.GetBytes(), context.ResponseBytes);
    }

    [Fact(DisplayName = "ClientBase Debug日志使用原始请求响应而非结果ToJson")]
    public async Task InvokeAsync_DebugLogUsesRawPayloads()
    {
        var rawResponse = "{\r\n  \"code\": 0,\r\n  \"data\": { \"name\": \"log\" },\r\n  \"extra\": \"keep\"\r\n}";
        var handler = new RecordingHandler { Respond = _ => JsonResponse(rawResponse) };
        using var http = new TestableHttpClient(handler);
        using var client = new TestClient(http);
        var log = new CaptureLog { Level = LogLevel.All, Enable = true };
        client.Log = log;

        var result = await client.InvokeAsync<TestModel>("Test/Save", new { name = "request" });

        var text = log.GetText();
        Assert.NotNull(result);
        Assert.NotNull(handler.RequestText);
        Assert.Contains(handler.RequestText!, text);
        Assert.Contains(rawResponse, text);
        Assert.Contains("\"extra\": \"keep\"", text);
    }
}
