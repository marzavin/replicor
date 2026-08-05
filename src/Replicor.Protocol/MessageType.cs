namespace Replicor.Protocol;

public enum MessageType : ushort
{
    Connect = 1,
    ConnectAck = 2,
    Ping = 3,
    Pong = 4,
    Error = 5
}
