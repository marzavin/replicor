namespace Replicor.Server.Core.Authentication;

public interface ISignatureValidator
{
    Task<bool> VerifyAsync(CancellationToken cancellationToken);
}
