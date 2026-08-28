using Replicor.Protocol;
using Replicor.Protocol.Payloads;
using Replicor.Protocol.Serialization;
using Replicor.Server.Core.Connections;

namespace Replicor.Server.Core.Pipeline;

public class MessageWriter : IMessageWriter
{
    private readonly IPayloadSerializer _payloadSerializer;

    private readonly IMessageSerializer _messageSerializer;

    private readonly IMessageTypeRegistry _messageTypeRegistry;

    public MessageWriter(
        IPayloadSerializer payloadSerializer, 
        IMessageSerializer messageSerializer,
        IMessageTypeRegistry messageTypeRegistry)
    {
        _payloadSerializer = payloadSerializer ?? throw new ArgumentNullException(nameof(payloadSerializer));
        _messageSerializer = messageSerializer ?? throw new ArgumentNullException(nameof(messageSerializer));
        _messageTypeRegistry = messageTypeRegistry ?? throw new ArgumentNullException(nameof(messageTypeRegistry));
    }

    public async Task WriteAsync(IClientConnection connection, IMessagePayload payload, CancellationToken cancellationToken)
    {
        var type = payload.GetType();
        var messageType = _messageTypeRegistry.GetByPayload(type);

        var message = new Message
        {
            Metadata = new MessageMetadata(messageType),
            Payload = _payloadSerializer.Serialize(type, payload)
        };

        var messageBytes = _messageSerializer.Serialize(message);

        await connection.SendAsync(messageBytes, cancellationToken);
    }
}
