using System;
using System.ComponentModel;
using System.Diagnostics;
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

        public override Task ProcessRequestAsync(IHttpContext context)
        {
            Interlocked.Increment(ref Connections);

            var rs = base.ProcessRequestAsync(context);

            // 握手响应写回后再发关闭帧，确保客户端先完成连接
            var socket = context.WebSocket;
            if (socket != null)
            {
                _ = Task.Run(async () =>
                {
                    await Task.Delay(100).ConfigureAwait(false);
                    try { socket.Close(1000, "server close"); } catch { }
                });
            }

            return rs;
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
}
