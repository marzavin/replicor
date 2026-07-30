using Replicor.Server.Core.Connections;

namespace Replicor.Server.Core.Authentication;

public interface IAuthenticator
{
    Task<AuthenticationResult> AuthenticateAsync(IClientConnection connection, CancellationToken cancellationToken = default);
}
