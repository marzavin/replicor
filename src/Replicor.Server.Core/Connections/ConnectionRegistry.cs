using System.Collections.Concurrent;

namespace Replicor.Server.Core.Connections;

public class ConnectionRegistry : IConnectionRegistry
{
    private readonly ConcurrentDictionary<string, IClientConnection> _connections = new();

    public void Add(string deviceId, IClientConnection connection)
    {
        if (string.IsNullOrWhiteSpace(deviceId))
        {
            throw new InvalidOperationException("Connection is not authenticated.");
        }

        if (!_connections.TryAdd(deviceId, connection))
        { 
            throw new InvalidOperationException($"Device '{deviceId}' is already connected.");
        }
    }

    public void Remove(string deviceId)
    {
        _connections.TryRemove(deviceId, out _);
    }

    public bool TryGet(string deviceId, out IClientConnection connection)
    {
        return _connections.TryGetValue(deviceId, out connection);
    }
}
