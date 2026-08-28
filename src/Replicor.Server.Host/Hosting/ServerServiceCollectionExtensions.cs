using Microsoft.AspNetCore.WebSockets;
using Replicor.Protocol;
using Replicor.Protocol.Serialization;
using Replicor.Server.Core.Authentication;
using Replicor.Server.Core.Connections;
using Replicor.Server.Core.Pipeline;
using Replicor.Server.Core.Routing;
using Replicor.Server.Core.Sessions;
using Replicor.Server.Host.Endpoints;
using IRouter = Replicor.Server.Core.Routing.IRouter;

namespace Replicor.Server.Host.Hosting;

public static class ServerServiceCollectionExtensions
{
    public static IServiceCollection AddServer(this IServiceCollection services)
    {
        // Serialization
        services.AddSingleton<IMessageTypeRegistry, MessageTypeRegistry>();
        services.AddSingleton<IPayloadSerializer, PayloadSerializer>();
        services.AddSingleton<IMessageSerializer, MessageSerializer>();

        // Message Processing
        services.AddSingleton<IMessageReader, MessageReader>();
        services.AddSingleton<IMessageWriter, MessageWriter>();
        services.AddSingleton<IMessageProcessor, MessageProcessor>();

        services.AddSingleton<IConnectionFactory, WebSocketConnectionFactory>();
        services.AddSingleton<IAuthenticator, Authenticator>();
        services.AddSingleton<IRouter, Router>();
        services.AddSingleton<IConnectionRegistry, ConnectionRegistry>();
        services.AddSingleton<ISessionHandler, SessionHandler>();
        services.AddSingleton<WebSocketEndpoint>();

        services.AddWebSockets(options => { options.KeepAliveInterval = TimeSpan.FromSeconds(30); });

        return services;
    }
}
