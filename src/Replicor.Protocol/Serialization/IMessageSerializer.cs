namespace Replicor.Protocol.Serialization;

public interface IMessageSerializer
{
    ReadOnlyMemory<byte> Serialize(Message message);

    Message Deserialize(ReadOnlyMemory<byte> data);
}
