using System.Net.Sockets;
using NewLife;
using NewLife.Data;
using NewLife.Http;
using NewLife.Log;
using NewLife.Messaging;
using NewLife.Net;

namespace NewLife.Remoting.Clients;

/// <summary>WebSocket通道</summary>
/// <remarks>
/// 基于自研轻量级WebSocket客户端实现的长连接通道。
/// 用于非NETCOREAPP平台，支持接收服务端主动下发的消息。
/// </remarks>
/// <param name="client">客户端基类实例</param>
class WsChannel(ClientBase client) : DisposeBase
{
    private readonly ClientBase _client = client;

    /// <summary>是否已连接</summary>
    /// <remarks>
    /// 以会话的 <see cref="SessionBase.Active"/> 为准。会话对象一次性，对端关闭后处于“已关闭但未销毁”状态，
    /// 此时发送会触发自动重连并抛 InvalidOperationException，必须判定为断开后新建会话。
    /// </remarks>
    public virtual Boolean Active => IsOpen;

    /// <summary>当前WebSocket会话是否可用。已关闭的会话不可再用，必须新建</summary>
    private Boolean IsOpen => _websocket != null && _websocket.Active;

    /// <summary>最后一次收到Pong的时间戳（TickCount64）。仅由 OnPing 在收到 Pong 时更新</summary>
    protected Int64 _lastPongTime;

    /// <summary>最后一次发送 Ping 的时间戳（TickCount64）。用于无 Pong 响应时的超时兜底</summary>
    protected Int64 _lastPingTime;

    /// <summary>当前连接握手时使用的令牌，用于心跳续期后检测令牌变化并重连</summary>
    protected String? _token;

    /// <summary>销毁资源</summary>
    /// <param name="disposing">是否释放托管资源</param>
    protected override void Dispose(Boolean disposing)
    {
        base.Dispose(disposing);

        StopWebSocket();
    }

    /// <summary>验证并维护WebSocket连接</summary>
    /// <remarks>
    /// 检查WebSocket连接状态，若已连接则发送心跳保活。
    /// 若未连接或已断开，则重新建立连接并启动消息接收循环。
    /// 由 ClientBase.OnPing 周期性驱动调用。
    /// </remarks>
    /// <param name="http">Http客户端</param>
    /// <returns></returns>
    public virtual async Task ValidWebSocket(ApiHttpClient http)
    {
        var svc = http.Current;
        if (svc == null) return;

        // 使用过滤器内部token，因为它有过期刷新机制
        var token = http.Token;
        if (http.Filter is TokenHttpFilter thf) token = thf.Token?.AccessToken;

        var span = DefaultSpan.Current;
        span?.AppendTag($"svc={svc.Address} Token=[{token?.Length}]");

        if (token.IsNullOrEmpty()) return;

        // 心跳续期拿到新令牌后，已有连接仍携带旧握手令牌；主动断开并在下方用新令牌重建
        if (IsOpen && !String.Equals(_token, token, StringComparison.Ordinal))
        {
            _client.WriteLog("WebSocket token changed, reconnecting");
            DisposeOldSocket();
            _source?.Cancel();
        }

        if (IsOpen)
        {
            try
            {
                // 在websocket链路上定时发送心跳，避免长连接被断开
                await _websocket!.SendTextAsync("Ping").ConfigureAwait(false);

                // 记录发送时间，用于超时兜底。_lastPongTime 只在收到 Pong 时更新，此处不碰它
                _lastPingTime = Runtime.TickCount64;

                // 首次发送 Ping 时初始化超时计时，确保即使服务端不回复也能在 3 周期后触发重连
                if (_lastPongTime == 0) _lastPongTime = _lastPingTime;
            }
            catch (Exception ex)
            {
                span?.SetError(ex, null);
                _client.WriteLog("{0}", ex.ToString());

                _websocket.TryDispose();
                _websocket = null;
                _token = null;
            }
        }

        // 检查心跳响应——如果连续3个周期未收到Pong，判定为死连接，强制重连
        // 确保断连判断周期至少180秒，避免服务端 KeepAlive(60s) 与客户端心跳周期叠加导致频繁误判
        var pingPeriod = Math.Max(_client.PingPeriod, 60_000);
        if (IsOpen &&
            _lastPongTime > 0 &&
            Runtime.TickCount64 - _lastPongTime > pingPeriod * 3)
        {
            _client.Log?.InfoPrefixed("[" + _client.Name + "]", "WebSocket heartbeat timed out, forcing reconnect");

            _websocket.TryDispose();
            _websocket = null;
            _token = null;
        }

        if (!IsOpen)
        {
            // 确保创建新连接前彻底清理旧资源
            DisposeOldSocket();

            var url = svc.Address.ToString().Replace("http://", "ws://").Replace("https://", "wss://");
            var uri = new Uri(new Uri(url), _client.Actions[Features.Notify]);

            using var span2 = _client.Tracer?.NewSpan("WebSocketConnect", uri + "");

            var ws = (uri.CreateRemote() as WebSocketClient)!;
            ws.SetRequestHeader("Authorization", "Bearer " + token);

            span?.AppendTag($"WebSocket.Connect {uri}");
            if (!ws.Open())
            {
                // 打开失败：释放失败会话，等待下一次心跳重试。会话对象一次性，不能留着复用
                ws.TryDispose();
                return;
            }

            _websocket = ws;
            _token = token;

            // 新连接重置Pong计时，避免旧连接的残留时间导致误判心跳超时
            _lastPongTime = 0;

            // 释放旧的CancellationTokenSource
            _source?.Cancel();
            _source.TryDispose();

            _source = new CancellationTokenSource();
            _ = Task.Factory.StartNew(() => DoPull(ws, _source), TaskCreationOptions.LongRunning);
        }
    }

    private WebSocketClient? _websocket;
    private CancellationTokenSource? _source;

    /// <summary>清理旧WebSocket资源。在创建新连接前确保旧资源被释放</summary>
    protected void DisposeOldSocket()
    {
        var old = _websocket;
        if (old != null && !old.Disposed)
        {
            try
            {
                _ = old.CloseAsync(1000, "reconnect");
            }
            catch { }
            old.TryDispose();
        }
        _websocket = null;
        _token = null;
    }

    /// <summary>消息接收循环</summary>
    /// <param name="socket">WebSocket客户端</param>
    /// <param name="source">取消令牌源</param>
    /// <returns></returns>
    private async Task DoPull(WebSocketClient socket, CancellationTokenSource source)
    {
        DefaultSpan.Current = null;

        // 捕获 Close 帧的状态码，用于回显
        Int32? closeStatus = null;
        String? closeReason = null;

        while (!source.IsCancellationRequested && socket.Active)
        {
            // try-catch 放在循环内，避免单次异常退出循环
            try
            {
                using var rs = await socket.ReceiveMessageAsync(source.Token).ConfigureAwait(false);
                // 连接已关闭或已取消：必须退出循环。关闭后 ReceiveMessageAsync 立即返回 null，继续循环会空转烧CPU
                if (rs == null) break;

                if (rs.Type == WebSocketMessageType.Ping)
                {
                    // 控制帧 Ping 由 Core 的 WebSocketClient 自动回 Pong（RFC 6455 §5.5.3，回显同一负载），这里跳过业务处理即可
                    continue;
                }
                if (rs.Type == WebSocketMessageType.Close)
                {
                    closeStatus = rs.CloseStatus > 0 ? rs.CloseStatus : 1000;
                    closeReason = rs.StatusDescription ?? "finish";
                    break;
                }
                if (rs.Type is WebSocketMessageType.Text or WebSocketMessageType.Binary)
                {
                    if (rs.Payload != null)
                    {
                        // 检查是否为WebSocket文本心跳 Ping/Pong
                        if (rs.Payload.Total == 4)
                        {
                            var msg = rs.Payload.ToStr();
                            if (msg == "Ping")
                            {
                                // 自动回复 Pong，维持 WebSocket 心跳。必须用捕获的会话发送，避免 _websocket 已被替换后串到新连接
                                await socket.SendTextAsync((ArrayPacket)"Pong".GetBytes(), source.Token).ConfigureAwait(false);

                                await OnPing(rs.Payload, source.Token).ConfigureAwait(false);
                                continue;
                            }
                            if (msg == "Pong")
                            {
                                await OnPing(rs.Payload, source.Token).ConfigureAwait(false);
                                continue;
                            }
                        }

                        await OnReceive(rs.Payload, source.Token).ConfigureAwait(false);
                    }
                }
            }
            catch (ThreadAbortException) { break; }
            catch (ThreadInterruptedException) { break; }
            catch (TaskCanceledException) { }
            catch (OperationCanceledException) { }
            catch (ObjectDisposedException) { break; }
            catch (SocketException sex) when (IsNormalDisconnect(sex.SocketErrorCode))
            {
                _client.Log?.WritePrefixed(LogLevel.Debug, "[" + _client.Name + "]", "WebSocket connection closed [{0}]", sex.SocketErrorCode);
                break;
            }
            catch (Exception ex)
            {
                if (source.IsCancellationRequested) break;

                _client.Log?.ErrorPrefixed("[" + _client.Name + "]", "WebSocket error [{0}]: {1}", ex.GetType().Name, ex.Message);
                if (ex is SocketException) break;
            }
        }

        // 通知取消
        try
        {
            if (!source.IsCancellationRequested) source.Cancel();
        }
        catch (ObjectDisposedException) { }

        if (!socket.Disposed) await socket.CloseAsync(closeStatus ?? 1000, closeReason ?? "finish").ConfigureAwait(false);
    }

    /// <summary>收到WebSocket文本心跳时调用。收到"Ping"或"Pong"均触发，基类更新心跳计时</summary>
    /// <param name="data">数据包，可通过 ToStr() 判断是 Ping 还是 Pong</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns></returns>
    protected virtual Task OnPing(IPacket data, CancellationToken cancellationToken)
    {
        _lastPongTime = Runtime.TickCount64;

        return Task.FromResult<Object>(null!);
    }

    /// <summary>收到服务端主动下发消息。默认转为CommandModel命令处理</summary>
    /// <param name="data">数据包</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns></returns>
    protected virtual async Task OnReceive(IPacket data, CancellationToken cancellationToken)
    {
        var ctx = new EventContext { ["Source"] = "WebSocket" };
        await _client.HandleAsync(data, ctx, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>判断是否为正常断开的SocketError，这类错误降级为Debug日志</summary>
    /// <param name="socketError">Socket错误码</param>
    /// <returns>是否为正常断开</returns>
    protected static Boolean IsNormalDisconnect(SocketError socketError) =>
        socketError is SocketError.ConnectionReset       // 10054 - 对方重置连接
            or SocketError.ConnectionAborted             // 10053 - 连接被中止
            or SocketError.OperationAborted;             // 995   - 操作被中止（本地socket关闭时）

    /// <summary>发送文本消息。自研 WebSocketClient 为同步发送，本方法保持 Task 形态供上层统一 await</summary>
    /// <param name="data">数据包</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns></returns>
    public virtual Task SendTextAsync(IPacket data, CancellationToken cancellationToken = default)
    {
        var ws = _websocket;
        if (ws == null || !ws.Active) throw new InvalidOperationException(L.T("The WebSocket channel is unavailable; cannot send upstream messages"));

        return ws.SendTextAsync(data, cancellationToken);
    }

    /// <summary>停止WebSocket连接</summary>
    private void StopWebSocket()
    {
        // 取消接收循环
        _source?.Cancel();
        try
        {
            if (_websocket != null && _websocket.Active)
                _ = _websocket.CloseAsync(1000, "finish");
        }
        catch { }

        // 释放资源
        _source.TryDispose();
        _source = null;
        _websocket = null;
        _token = null;
    }
}