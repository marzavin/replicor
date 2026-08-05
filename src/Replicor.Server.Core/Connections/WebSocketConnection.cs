using System.Buffers;
using System.Net.WebSockets;

namespace Replicor.Server.Core.Connections;

internal class WebSocketConnection : IClientConnection
{
    private readonly WebSocket _socket;

    private readonly SemaphoreSlim _sendLock = new(1, 1);

    public WebSocketConnection(WebSocket socket)
    {
        _socket = socket ?? throw new ArgumentNullException(nameof(socket));
    }

    public async ValueTask<ReadOnlyMemory<byte>> ReceiveAsync(CancellationToken cancellationToken)
    {
        var buffer = ArrayPool<byte>.Shared.Rent(8192);

        try
        {
            using var message = new MemoryStream();

            while (true)
            {
                var result = await _socket.ReceiveAsync(buffer, cancellationToken);

                switch (result.MessageType)
                {
                    case WebSocketMessageType.Close:
                        {
                            return null;
                        }
                    case WebSocketMessageType.Binary:
                    case WebSocketMessageType.Text:
                        {
                            message.Write(buffer, 0, result.Count);
                            if (result.EndOfMessage)
                            {
                                return message.ToArray();
                            }

                            break;
                        }
                    default: throw new InvalidOperationException("Message Type is not supported.");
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
            await _socket.SendAsync(data, WebSocketMessageType.Binary, true, cancellationToken);
        }
        finally
        {
            _sendLock.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_socket.State is WebSocketState.Open or WebSocketState.CloseReceived)
        {
            try
            {
                await _socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", CancellationToken.None);
            }
            catch
            { }
        }

        _sendLock.Dispose();

        _socket.Dispose();
    }
}
