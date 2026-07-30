using Replicor.Server.Core.Sessions;

namespace Replicor.Server.Host.Endpoints;

public sealed class WebSocketEndpoint
{
    private readonly ISessionManager _sessionManager;

    public WebSocketEndpoint(ISessionManager sessionManager)
    {
        _sessionManager = sessionManager ?? throw new ArgumentNullException(nameof(sessionManager));
    }

    public async Task HandleAsync(HttpContext context)
    {
        if (!context.WebSockets.IsWebSocketRequest)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }

        using var socket = await context.WebSockets.AcceptWebSocketAsync();

        await _sessionManager.RunAsync(socket, context.RequestAborted);
    }
}
