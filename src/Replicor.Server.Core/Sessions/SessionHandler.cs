using Microsoft.Extensions.Logging;
using Replicor.Server.Core.Authentication;
using Replicor.Server.Core.Connections;
using Replicor.Server.Core.Pipeline;
using System.Net.WebSockets;

namespace Replicor.Server.Core.Sessions;

public class SessionHandler : ISessionHandler
{
    private readonly IConnectionFactory _connectionFactory;

    private readonly IConnectionRegistry _connectionRegistry;

    private readonly IAuthenticator _authenticator;

    private readonly IMessageProcessor _messageProcessor;

    private readonly IMessageReader _messageReader;
    
    private readonly ILogger _logger;

    public SessionHandler(
        IConnectionFactory connectionFactory,
        IConnectionRegistry connectionRegistry,
        IAuthenticator authenticator,
        IMessageProcessor messageProcessor,
        IMessageReader messageReader,
        ILogger<SessionHandler> logger)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        _connectionRegistry = connectionRegistry ?? throw new ArgumentNullException(nameof(connectionRegistry));
        _authenticator = authenticator ?? throw new ArgumentNullException(nameof(authenticator));
        _messageProcessor = messageProcessor ?? throw new ArgumentNullException(nameof(messageProcessor));
        _messageReader = messageReader ?? throw new ArgumentNullException(nameof(messageReader));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task HandleAsync(WebSocket socket, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.CreateAsync(socket);

        Device device = null;

        try
        {
            device = await _authenticator.AuthenticateAsync(connection, cancellationToken);
            if (device is null)
            {
                _logger.LogError("Device is not authenticated. Connection is closed.");

                return;
            }

            _connectionRegistry.Add(device.Id, connection);

            _logger.LogInformation("Device '{deviceId}' connected.", device.Id);

            while (!cancellationToken.IsCancellationRequested)
            {
                var message = await _messageReader.ReadAsync(connection, cancellationToken);
                if (message is null)
                { 
                    break;
                }

                await _messageProcessor.ProcessAsync(connection, message, cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogInformation("Session cancelled.");
        }
        catch (WebSocketException ex)
        {
            _logger.LogError(ex, "Connecion closed.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected session error.");
        }
        finally
        {
            if (device is not null)
            {
                _connectionRegistry.Remove(device.Id);

                _logger.LogInformation("Device '{deviceId}' disconnected.", device.Id);
            }
        }
    }
}
