using Replicor.Protocol.Payloads;

namespace Replicor.Protocol.Serialization;

public interface IPayloadSerializer
{
    byte[] Serialize<TPayload>(TPayload payload)
        where TPayload: IMessagePayload;

    TPayload Deserialize<TPayload>(ReadOnlyMemory<byte> payload)
        where TPayload : IMessagePayload;

    object Deserialize(Type type, ReadOnlyMemory<byte> payload);
}
