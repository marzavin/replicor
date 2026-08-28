using Replicor.Protocol;
using Replicor.Protocol.Payloads;
using Replicor.Protocol.Serialization;
using Replicor.Server.Core.Connections;
using Replicor.Server.Core.Pipeline;
using System.Net.WebSockets;

namespace Replicor.Server.IntegrationTests;

internal static class TestClientFactory 
{
    public static TestClient Create()
    {
        var messageSerializer = new MessageSerializer();
        var payloadSerializer = new PayloadSerializer();
        var messageTypeRegistry = new MessageTypeRegistry();

        var writer = new MessageWriter(payloadSerializer, messageSerializer, messageTypeRegistry);
        var reader = new MessageReader(payloadSerializer, messageSerializer, messageTypeRegistry);

        return new TestClient(writer, reader);
    }
}

internal sealed class TestClient : IAsyncDisposable
{
    private readonly ClientWebSocket _socket;

    private readonly IClientConnection _connection;

    private readonly IMessageWriter _writer;

    private readonly IMessageReader _reader;

    public TestClient(IMessageWriter writer, IMessageReader reader)
    {
        _socket = new ClientWebSocket();
        _connection = new WebSocketConnection(_socket);

        _writer = writer ?? throw new ArgumentNullException(nameof(writer));
        _reader = reader ?? throw new ArgumentNullException(nameof(reader));
    }

    public async Task ConnectAsync(Uri uri, CancellationToken cancellationToken = default)
    {
        await _socket.ConnectAsync(uri, cancellationToken);
    }

    public async Task ConnectAndAuthenticateAsync(Uri uri, CancellationToken cancellationToken = default)
    {
        await ConnectAsync(uri, cancellationToken);

        await SendInitAsync(new InitPayload(), cancellationToken);

        var response = await ReceiveAsync(cancellationToken);

        if (response.Payload is not InitAckPayload)
        {
            throw new InvalidOperationException("Authentication failed.");
        }
    }

    public async Task SendInitAsync(InitPayload payload, CancellationToken cancellationToken = default)
    {
        await SendAsync(payload, cancellationToken);
    }

    public async Task<ReceivedMessage> ReceiveAsync(CancellationToken cancellationToken = default)
    {
        return await _reader.ReadAsync(_connection, cancellationToken);
    }

    private async Task SendAsync(IMessagePayload payload, CancellationToken cancellationToken)
    {
        if (_socket.State != WebSocketState.Open)
        {
            throw new InvalidOperationException($"WebSocket is not open. Current state: {_socket.State}.");
        }

        await _writer.WriteAsync(_connection, payload, cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        if (_socket.State == WebSocketState.Open)
        {
            await _socket.CloseAsync(WebSocketCloseStatus.NormalClosure, null, CancellationToken.None);
        }

        _socket.Dispose();
    }
}
