using Replicor.Server.Core.Connections;

namespace Replicor.Server.Core.Pipeline;

public class ReceiveLoopFactory : IReceiveLoopFactory
{
    public Task<ReceiveLoop> CreateAsync(IClientConnection connection, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new ReceiveLoop());
    }
}
