namespace Replicor.Protocol;

public enum MessageType : ushort
{
    Init = 1,
    InitAck = 2,
    Ping = 3,
    Pong = 4,
    Error = 5
}
