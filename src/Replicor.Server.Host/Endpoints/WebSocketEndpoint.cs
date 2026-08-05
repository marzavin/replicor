using Replicor.Server.Core.Sessions;

namespace Replicor.Server.Host.Endpoints;

public sealed class WebSocketEndpoint
{
    private readonly ISessionHandler _sessionHandler;

    public WebSocketEndpoint(ISessionHandler sessionHandler)
    {
        _sessionHandler = sessionHandler ?? throw new ArgumentNullException(nameof(sessionHandler));
    }

    public async Task HandleAsync(HttpContext context)
    {
        if (!context.WebSockets.IsWebSocketRequest)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }

        using var socket = await context.WebSockets.AcceptWebSocketAsync();

        await _sessionHandler.HandleAsync(socket, context.RequestAborted);
    }
}
