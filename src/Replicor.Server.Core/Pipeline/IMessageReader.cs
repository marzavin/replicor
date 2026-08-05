using Replicor.Protocol;
using Replicor.Server.Core.Connections;

namespace Replicor.Server.Core.Pipeline;

public interface IMessageReader
{
    Task<ReceivedMessage> ReadAsync(IClientConnection connection, CancellationToken cancellationToken);
}
