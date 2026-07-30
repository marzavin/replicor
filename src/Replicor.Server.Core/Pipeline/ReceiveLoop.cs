namespace Replicor.Server.Core.Pipeline;

public class ReceiveLoop
{
    public Task RunAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
