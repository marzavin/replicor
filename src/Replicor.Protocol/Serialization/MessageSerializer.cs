using System.Buffers.Binary;

namespace Replicor.Protocol.Serialization;

public class MessageSerializer : IMessageSerializer
{
    public Message Deserialize(ReadOnlyMemory<byte> data)
    {
        var span = data.Span;

        var type = (MessageType)BinaryPrimitives.ReadUInt16BigEndian(span);

        var payload = data[sizeof(MessageType)..];

        return new Message 
        {
            Metadata = new MessageMetadata(type),
            Payload = payload
        };
    }

    public ReadOnlyMemory<byte> Serialize(Message message)
    {
        var buffer = new byte[sizeof(MessageType) + message.Payload.Length];

        var span = buffer.AsSpan();

        BinaryPrimitives.WriteUInt16BigEndian(span, (ushort)message.Metadata.Type);

        message.Payload.Span.CopyTo(span[sizeof(MessageType)..]);

        return buffer;
    }
}
