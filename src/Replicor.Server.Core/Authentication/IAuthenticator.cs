using Replicor.Server.Core.Connections;

namespace Replicor.Server.Core.Authentication;

public interface IAuthenticator
{
    Task<Device> AuthenticateAsync(IClientConnection connection, CancellationToken cancellationToken);
}
