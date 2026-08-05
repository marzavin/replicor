namespace Replicor.Protocol;

public interface IMessageTypeRegistry
{
    Type GetByMessageType(MessageType messageType);

    MessageType GetByPayload(Type payloadType);
}
