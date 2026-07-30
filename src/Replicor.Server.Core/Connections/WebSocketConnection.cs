using Replicor.Server.Core.Serialization;
using System.Buffers;
using System.Net.WebSockets;

namespace Replicor.Server.Core.Connections;

internal class WebSocketConnection : IClientConnection
{
    private readonly WebSocket _socket;

    private readonly IMessageSerializer _messageSerializer;

    private readonly SemaphoreSlim _sendLock = new(1, 1);

    public WebSocketConnection(WebSocket socket, IMessageSerializer messageSerializer)
    {
        _socket = socket ?? throw new ArgumentNullException(nameof(socket));
        _messageSerializer = messageSerializer ?? throw new ArgumentNullException(nameof(messageSerializer));
    }

    #region IClientConnection members

    public async ValueTask CloseAsync(ConnectionCloseReason reason, CancellationToken cancellationToken = default)
    {
        if (_socket.State == WebSocketState.Open)
        {
            var details = GetCloseReasonDetails(reason);
            await _socket.CloseAsync(details.Item1, details.Item2, cancellationToken);
        }
    }

    public async ValueTask<ReadOnlyMemory<byte>> ReceiveAsync(CancellationToken cancellationToken)
    {
        var buffer = ArrayPool<byte>.Shared.Rent(8192);

        try
        {
            using var stream = new MemoryStream();

            while (true)
            {
                var result = await _socket.ReceiveAsync(buffer, cancellationToken);

                switch (result.MessageType)
                {
                    case WebSocketMessageType.Close:
                        return null;

                    case WebSocketMessageType.Binary:
                    case WebSocketMessageType.Text:

                        stream.Write(buffer, 0, result.Count);

                        if (result.EndOfMessage)
                        {
                            return stream.ToArray();
                        }

                        break;

                    default:
                        throw new InvalidOperationException($"Unsupported message type: {result.MessageType}");
                }
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    public async ValueTask SendAsync(ReadOnlyMemory<byte> data, CancellationToken cancellationToken)
    {
        await _sendLock.WaitAsync(cancellationToken);

        try
        {
            await _socket.SendAsync(data, WebSocketMessageType.Binary, endOfMessage: true, cancellationToken);
        }
        finally
        {
            _sendLock.Release();
        }
    }

    #endregion

    #region IAsyncDisposable members

    public ValueTask DisposeAsync()
    {
        _socket.Dispose();

        _sendLock.Dispose();

        return ValueTask.CompletedTask;
    }

    #endregion

    private Tuple<WebSocketCloseStatus, string> GetCloseReasonDetails(ConnectionCloseReason reason)
    {
        var description = $"Connection close reason: '{reason}'.";

        return reason switch
        {
            ConnectionCloseReason.AuthenticationFailed => new Tuple<WebSocketCloseStatus, string>(WebSocketCloseStatus.Empty, description),
            ConnectionCloseReason.InternalError => new Tuple<WebSocketCloseStatus, string>(WebSocketCloseStatus.InternalServerError, description),
            _ => new Tuple<WebSocketCloseStatus, string>(WebSocketCloseStatus.NormalClosure, description),
        };
    }
}
