using Replicor.Protocol.Payloads;

namespace Replicor.Protocol.Serialization;

public interface IPayloadSerializer
{
    byte[] Serialize<TPayload>(TPayload payload)
        where TPayload: IMessagePayload;

    byte[] Serialize(Type type, object payload);

    TPayload Deserialize<TPayload>(ReadOnlyMemory<byte> payload)
        where TPayload : IMessagePayload;

    object Deserialize(Type type, ReadOnlyMemory<byte> payload);
}
