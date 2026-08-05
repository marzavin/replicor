using Replicor.Protocol;
using Replicor.Server.Core.Connections;

namespace Replicor.Server.Core.Pipeline;

public class MessageProcessor : IMessageProcessor
{
    public Task ProcessAsync(IClientConnection connection, ReceivedMessage message, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
