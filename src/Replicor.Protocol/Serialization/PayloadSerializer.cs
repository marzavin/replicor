using MessagePack;
using Replicor.Protocol.Payloads;

namespace Replicor.Protocol.Serialization;

public class PayloadSerializer : IPayloadSerializer
{
    private readonly MessagePackSerializerOptions _options;

    public PayloadSerializer()
    {
        _options = MessagePackSerializerOptions.Standard;
    }

    public object Deserialize(Type type, ReadOnlyMemory<byte> payload)
    {
        return MessagePackSerializer.Deserialize(type, payload, _options);
    }

    public byte[] Serialize(Type type, object payload)
    {
        return MessagePackSerializer.Serialize(type, payload, _options);
    }

    public TPayload Deserialize<TPayload>(ReadOnlyMemory<byte> bytes) 
        where TPayload : IMessagePayload
    {
        return MessagePackSerializer.Deserialize<TPayload>(bytes, _options);
    }

    public byte[] Serialize<TPayload>(TPayload payload) 
        where TPayload : IMessagePayload
    {
        return MessagePackSerializer.Serialize(payload, _options);
    }
}
