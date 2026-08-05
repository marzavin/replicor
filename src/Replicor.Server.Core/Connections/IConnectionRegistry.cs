namespace Replicor.Server.Core.Connections;

public interface IConnectionRegistry
{
    void Add(string deviceId, IClientConnection connection);

    void Remove(string deviceId);

    bool TryGet(string deviceId, out IClientConnection connection);
}
