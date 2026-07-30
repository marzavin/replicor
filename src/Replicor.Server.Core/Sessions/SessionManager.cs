using Microsoft.Extensions.Logging;
using Replicor.Server.Core.Authentication;
using Replicor.Server.Core.Connections;
using Replicor.Server.Core.Pipeline;
using Replicor.Server.Core.Routing;
using System.Net.WebSockets;

namespace Replicor.Server.Core.Sessions;

public class SessionManager : ISessionManager
{
    private readonly IConnectionFactory _connectionFactory;

    private readonly IReceiveLoopFactory _receiveLoopFactory;

    private readonly IAuthenticator _authenticator;

    private readonly IConnectionRegistry _connectionRegistry;

    private readonly IRouter _router;

    private readonly ILogger _logger;

    public SessionManager(
        IConnectionFactory connectionFactory,
        IReceiveLoopFactory receiveLoopFactory,
        IAuthenticator authenticator,
        IConnectionRegistry connectionRegistry,
        IRouter router,
        ILogger<SessionManager> logger)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        _receiveLoopFactory = receiveLoopFactory ?? throw new ArgumentNullException(nameof(receiveLoopFactory));
        _authenticator = authenticator ?? throw new ArgumentNullException(nameof(authenticator));
        _connectionRegistry = connectionRegistry ?? throw new ArgumentNullException(nameof(connectionRegistry));
        _router = router ?? throw new ArgumentNullException(nameof(router));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task RunAsync(WebSocket socket, CancellationToken cancellationToken = default)
    {
        var connection = await _connectionFactory.CreateAsync(socket, cancellationToken);

        AuthenticationResult identity = null;

        try
        {
            identity = await _authenticator.AuthenticateAsync(connection, cancellationToken);
            if (identity is null)
            {
                await connection.CloseAsync(ConnectionCloseReason.AuthenticationFailed, cancellationToken);

                _logger.LogError("Device is not authenticated. Connection is closed.");

                return;
            }

            _connectionRegistry.Add(identity.DeviceId, connection);

            _logger.LogInformation("Device '{deviceId}' connected.", identity.DeviceId);

            var receiveLoop = await _receiveLoopFactory.CreateAsync(connection, cancellationToken);
            await receiveLoop.RunAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            //TODO: Should cancellation token be here???
            await connection.CloseAsync(ConnectionCloseReason.Normal, cancellationToken);
        }
        catch (Exception ex)
        {
            await connection.CloseAsync(ConnectionCloseReason.InternalError, cancellationToken);

            _logger.LogError(ex, "Device session failed.");
        }
        finally
        {
            if (identity is not null)
            {
                _connectionRegistry.Remove(identity.DeviceId);
            }

            await connection.DisposeAsync();
        }
    }
}
