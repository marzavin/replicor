namespace Replicor.Server.Core.Connections;

public interface IClientConnection : IAsyncDisposable
{
    ValueTask<ReadOnlyMemory<byte>> ReceiveAsync(CancellationToken cancellationToken);

    ValueTask SendAsync(ReadOnlyMemory<byte> data, CancellationToken cancellationToken);

    ValueTask CloseAsync(ConnectionCloseReason reason, CancellationToken cancellationToken = default);
}
