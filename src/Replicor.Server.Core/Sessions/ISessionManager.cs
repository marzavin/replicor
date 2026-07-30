using System.Net.WebSockets;

namespace Replicor.Server.Core.Sessions;

public interface ISessionManager
{
    Task RunAsync(WebSocket socket, CancellationToken cancellationToken = default);
}
