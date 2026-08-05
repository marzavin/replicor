using System.Net.WebSockets;

namespace Replicor.Server.Core.Connections;

public class WebSocketConnectionFactory : IConnectionFactory
{
    public Task<IClientConnection> CreateAsync(WebSocket socket)
    {
        return Task.FromResult<IClientConnection>(new WebSocketConnection(socket));
    }
}
