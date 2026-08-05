using Replicor.Protocol.Payloads;

namespace Replicor.Protocol;

public class ReceivedMessage
{
    public MessageType Type { get; set; }

    public IMessagePayload Payload { get; set; }
}
