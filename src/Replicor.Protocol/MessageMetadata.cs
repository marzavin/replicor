namespace Replicor.Protocol;

public readonly struct MessageMetadata
{
    public MessageMetadata(MessageType type)
    {
        Type = type;
    }

    public MessageType Type { get; }
}
