using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NewLife;
using NewLife.Http;
using NewLife.Remoting;
using NewLife.Remoting.Clients;
using Xunit;

namespace XUnitTest.Clients;

/// <summary>WsChannel 断线重连测试。验证对端关闭会话后，下一次心跳新建连接，而不是复用已关闭的会话</summary>
public class WsChannelReconnectTests
{
    /// <summary>测试用 ClientBase 子类，避免依赖真实登录流程</summary>
    private class TestClientBase : ClientBase
    {
        public TestClientBase()
        {
            Name = "Test";
            Server = "http://localhost:12345";

            // 不启动完整客户端，仅补齐动作路径（正常流程由 Init 填充）
            SetActions("Device/");
        }
    }

    /// <summary>握手完成后主动关闭连接的处理器，模拟服务端断开（如重复节点被踢下线）</summary>
    private class CloseAfterHandshakeHandler : WebSocketHandler
    {
        /// <summary>已接受的连接数</summary>
        public Int32 Connections;

        /// <summary>通知首个连接可以关闭，避免依赖固定等待时间造成竞态</summary>
        public TaskCompletionSource CloseSignal { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public override Task ProcessRequestAsync(IHttpContext context)
        {
            var count = Interlocked.Increment(ref Connections);

            var rs = base.ProcessRequestAsync(context);

            // 握手响应写回后再发关闭帧，确保客户端先完成连接；仅关闭首个连接，后续重连保持可用
            var socket = context.WebSocket;
            if (count == 1 && socket != null)
            {
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await CloseSignal.Task.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(false);
                        socket.Close(1000, "server close");
                    }
                    catch { }
                });
            }

            return rs;
        }
    }

    /// <summary>记录每次 WebSocket 握手携带的 Authorization 头</summary>
    private class CaptureAuthorizationHandler : WebSocketHandler
    {
        /// <summary>已接受的连接对应的 Authorization 头</summary>
        public ConcurrentQueue<String> Authorizations { get; } = new();

        public override Task ProcessRequestAsync(IHttpContext context)
        {
            Authorizations.Enqueue(context.Request.Headers["Authorization"] + "");

            return base.ProcessRequestAsync(context);
        }
    }

    private static async Task AssertReconnectOnTokenRefresh(Func<TestClientBase, WsChannel> createChannel)
    {
        var server = new HttpServer { Port = 0, ReuseAddress = true };
        var handler = new CaptureAuthorizationHandler();
        server.Map("/Device/Notify", handler);
        server.Map("/ping", () => new { value = "ok" });
        server.Start();

        try
        {
            using var client = new TestClientBase();
            using var http = new ApiHttpClient($"http://127.0.0.1:{server.Port}");
            http.Token = "token-1";

            await http.GetAsync<Object>("/ping");
            Assert.NotNull(http.Current);

            using var channel = createChannel(client);
            await channel.ValidWebSocket(http);
            Assert.True(channel.Active);
            var sw = Stopwatch.StartNew();
            while (handler.Authorizations.Count < 1 && sw.ElapsedMilliseconds < 2_000) await Task.Delay(20);
            Assert.Equal("Bearer token-1", handler.Authorizations.Last());

            // 同一令牌再次维护连接：不重连
            await channel.ValidWebSocket(http);
            Assert.True(channel.Active);
            Assert.Single(handler.Authorizations);

            // 模拟心跳拿到新令牌：下一次连接维护立即用新令牌重连
            http.Token = "token-2";
            await channel.ValidWebSocket(http);
            Assert.True(channel.Active);
            sw.Restart();
            while (handler.Authorizations.Count < 2 && sw.ElapsedMilliseconds < 2_000) await Task.Delay(20);
            Assert.Equal(2, handler.Authorizations.Count);
            Assert.Equal("Bearer token-2", handler.Authorizations.Last());
        }
        finally
        {
            server.TryDispose();
        }
    }

    [Fact]
    [DisplayName("WsChannel_对端关闭会话后_下一次心跳新建连接")]
    public async Task ReconnectAfterRemoteClose()
    {
        var server = new HttpServer { Port = 0, ReuseAddress = true };
        var handler = new CloseAfterHandshakeHandler();
        server.Map("/Device/Notify", handler);
        server.Map("/ping", () => new { value = "ok" });
        server.Start();

        try
        {
            using var client = new TestClientBase();
            using var http = new ApiHttpClient($"http://127.0.0.1:{server.Port}");
            http.Token = "test-token";

            // 先成功调用一次，WsChannel 依赖 Current 获取服务端地址
            await http.GetAsync<Object>("/ping");
            Assert.NotNull(http.Current);

            using var channel = new WsChannel(client);
            await channel.ValidWebSocket(http);
            Assert.True(channel.Active);
            handler.CloseSignal.TrySetResult();

            // 接收循环应把对端关闭识别为断开。旧实现此状态仍算活动，且空转等待下一次心跳
            var sw = Stopwatch.StartNew();
            while (channel.Active && sw.ElapsedMilliseconds < 5_000) await Task.Delay(50);
            Assert.False(channel.Active);

            // 旧实现复用已关闭的会话发送心跳，撞上“会话对象一次性”保护抛异常；修复后应新建连接
            await channel.ValidWebSocket(http);
            Assert.True(channel.Active);
            Assert.True(handler.Connections >= 2);
        }
        finally
        {
            server.TryDispose();
        }
    }

    [Fact(DisplayName = "WsChannel_心跳令牌更新后_立即用新令牌重连")]
    public Task ReconnectAfterTokenChanged() => AssertReconnectOnTokenRefresh(client => new WsChannel(client));

#if NETCOREAPP
    [Fact(DisplayName = "WsChannelCore_心跳令牌更新后_立即用新令牌重连")]
    public Task CoreReconnectAfterTokenChanged() => AssertReconnectOnTokenRefresh(client => new WsChannelCore(client));
#endif
}
