namespace Replicor.Server.Core.Authentication;

public class SignatureValidator : ISignatureValidator
{
    public Task<bool> VerifyAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
