using System.Net.WebSockets;

namespace Replicor.Server.Core.Sessions;

public interface ISessionHandler
{
    Task HandleAsync(WebSocket socket, CancellationToken cancellationToken = default);
}
