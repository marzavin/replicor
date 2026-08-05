using Replicor.Protocol;
using Replicor.Server.Core.Connections;

namespace Replicor.Server.Core.Pipeline;

public interface IMessageProcessor
{
    Task ProcessAsync(IClientConnection connection, ReceivedMessage message, CancellationToken cancellationToken);
}
