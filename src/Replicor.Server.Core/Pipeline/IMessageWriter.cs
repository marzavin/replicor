using Replicor.Protocol.Payloads;
using Replicor.Server.Core.Connections;

namespace Replicor.Server.Core.Pipeline;

public interface IMessageWriter
{
    Task WriteAsync(IClientConnection connection, IMessagePayload payload, CancellationToken cancellationToken);
}
