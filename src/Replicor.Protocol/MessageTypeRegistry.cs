using Replicor.Protocol.Payloads;

namespace Replicor.Protocol;

public class MessageTypeRegistry : IMessageTypeRegistry
{
    private readonly Dictionary<MessageType, Type> _types = [];

    private readonly Dictionary<Type, MessageType> _payloads = [];

    public MessageTypeRegistry()
    {
        Register<ConnectPayload>(MessageType.Connect);
        Register<ConnectAckPayload>(MessageType.ConnectAck);
        Register<PingPayload>(MessageType.Ping);
        Register<PongPayload>(MessageType.Pong);
        Register<ErrorPayload>(MessageType.Error);
    }

    private void Register<TPayload>(MessageType type)
    {
        _types[type] = typeof(TPayload);
        _payloads[typeof(TPayload)] = type;
    }

    public Type GetByMessageType(MessageType messageType)
    {
        return _types[messageType];
    }

    public MessageType GetByPayload(Type payloadType)
    {
        return _payloads[payloadType];
    }
}
