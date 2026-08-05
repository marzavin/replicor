namespace Replicor.Protocol;

public class Message
{
    public MessageMetadata Metadata { get; set; }

    public ReadOnlyMemory<byte> Payload { get; set; }
}
