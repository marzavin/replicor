using Replicor.Server.Core.Connections;

namespace Replicor.Server.Core.Pipeline;

public interface IReceiveLoopFactory
{
    Task<ReceiveLoop> CreateAsync(IClientConnection connection, CancellationToken cancellationToken = default);
}
