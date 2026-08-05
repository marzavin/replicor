using Replicor.Protocol;
using Replicor.Protocol.Payloads;
using Replicor.Protocol.Serialization;
using Replicor.Server.Core.Connections;

namespace Replicor.Server.Core.Pipeline;

public class MessageReader : IMessageReader
{
    private readonly IPayloadSerializer _payloadSerializer;

    private readonly IMessageSerializer _messageSerializer;

    private readonly IMessageTypeRegistry _messageTypeRegistry;

    public MessageReader(
        IPayloadSerializer payloadSerializer, 
        IMessageSerializer messageSerializer,
        IMessageTypeRegistry messageTypeRegistry)
    {
        _payloadSerializer = payloadSerializer ?? throw new ArgumentNullException(nameof(payloadSerializer));
        _messageSerializer = messageSerializer ?? throw new ArgumentNullException(nameof(messageSerializer));
        _messageTypeRegistry = messageTypeRegistry ?? throw new ArgumentNullException(nameof(messageTypeRegistry));
    }

    public async Task<ReceivedMessage> ReadAsync(IClientConnection connection, CancellationToken cancellationToken)
    {
        var data = await connection.ReceiveAsync(cancellationToken);
        if (data.IsEmpty)
        { 
            return null;
        }

        var message = _messageSerializer.Deserialize(data);

        var payloadType = _messageTypeRegistry.GetByMessageType(message.Metadata.Type);

        var payload = _payloadSerializer.Deserialize(payloadType, message.Payload);

        return new ReceivedMessage { Type = message.Metadata.Type, Payload = payload as IMessagePayload };
    }
}
