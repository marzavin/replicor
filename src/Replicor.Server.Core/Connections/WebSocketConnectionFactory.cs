using Replicor.Server.Core.Serialization;
using System.Net.WebSockets;

namespace Replicor.Server.Core.Connections;

public class WebSocketConnectionFactory : IConnectionFactory
{
    private readonly IMessageSerializer _messageSerializer;

    public WebSocketConnectionFactory(IMessageSerializer messageSerializer)
    {
        _messageSerializer = messageSerializer ?? throw new ArgumentNullException(nameof(messageSerializer));
    }

    public Task<IClientConnection> CreateAsync(WebSocket socket, CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IClientConnection>(new WebSocketConnection(socket, _messageSerializer));
    }
}
