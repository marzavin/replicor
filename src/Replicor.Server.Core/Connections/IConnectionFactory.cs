using System.Net.WebSockets;

namespace Replicor.Server.Core.Connections;

public interface IConnectionFactory
{
    Task<IClientConnection> CreateAsync(WebSocket socket, CancellationToken cancellationToken = default);
}
