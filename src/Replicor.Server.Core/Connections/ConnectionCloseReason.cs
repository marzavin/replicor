namespace Replicor.Server.Core.Connections;

public enum ConnectionCloseReason
{
    Normal = 0,
    AuthenticationFailed = 1,
    InternalError = 2
}
