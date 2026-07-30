using Replicor.Server.Core.Connections;

namespace Replicor.Server.Core.Authentication;

public class Authenticator : IAuthenticator
{
    public Task<AuthenticationResult> AuthenticateAsync(IClientConnection connection, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
