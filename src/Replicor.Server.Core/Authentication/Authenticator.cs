using Replicor.Protocol;
using Replicor.Protocol.Payloads;
using Replicor.Server.Core.Connections;
using Replicor.Server.Core.Pipeline;

namespace Replicor.Server.Core.Authentication;

public class Authenticator : IAuthenticator
{
    private readonly IMessageReader _messageReader;

    private readonly IMessageWriter _messageWriter;

    private readonly ISignatureValidator _signatureValidator;

    public Authenticator(
        IMessageReader messageReader, 
        IMessageWriter messageWriter,
        ISignatureValidator signatureValidator)
    {
        _messageReader = messageReader ?? throw new ArgumentNullException(nameof(messageReader));
        _messageWriter = messageWriter ?? throw new ArgumentNullException(nameof(messageWriter));
        _signatureValidator = signatureValidator ?? throw new ArgumentNullException(nameof(signatureValidator));
    }

    public async Task<Device> AuthenticateAsync(IClientConnection connection, CancellationToken cancellationToken)
    {
        var receivedMessage = await _messageReader.ReadAsync(connection, cancellationToken);
        if (receivedMessage is null)
        {
            return null;
        }

        if (receivedMessage.Type != MessageType.Connect || receivedMessage.Payload is not ConnectPayload connectPayload)
        {
            await _messageWriter.WriteAsync(connection, new ErrorPayload(), cancellationToken);

            return null;
        }

        await _messageWriter.WriteAsync(connection, new ConnectAckPayload(), cancellationToken);

        return new Device { Id = Guid.NewGuid().ToString() };
    }
}
