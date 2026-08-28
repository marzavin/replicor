using Replicor.Server.Host.Endpoints;

namespace Replicor.Server.Host.Hosting;

public static class ServerApplicationBuilderExtensions
{
    public static WebApplication UseServer(this WebApplication application)
    {
        application.UseWebSockets();

        application.Map("/ws", (HttpContext ctx, WebSocketEndpoint endpoint) => endpoint.HandleAsync(ctx));

        return application;
    }
}
