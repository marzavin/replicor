using Microsoft.AspNetCore.WebSockets;
using Replicor.Server.Core.Authentication;
using Replicor.Server.Core.Connections;
using Replicor.Server.Core.Pipeline;
using Replicor.Server.Core.Routing;
using Replicor.Server.Core.Serialization;
using Replicor.Server.Core.Sessions;
using Replicor.Server.Host.Endpoints;
using IRouter = Replicor.Server.Core.Routing.IRouter;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IMessageSerializer, MessagePackSerializer>();
builder.Services.AddSingleton<IConnectionFactory, WebSocketConnectionFactory>();
builder.Services.AddSingleton<IReceiveLoopFactory, ReceiveLoopFactory>();
builder.Services.AddSingleton<IAuthenticator, Authenticator>();
builder.Services.AddSingleton<IRouter, Router>();
builder.Services.AddSingleton<IConnectionRegistry, ConnectionRegistry>();
builder.Services.AddSingleton<ISessionManager, SessionManager>();
builder.Services.AddSingleton<WebSocketEndpoint>();

builder.Services.AddWebSockets(options => { options.KeepAliveInterval = TimeSpan.FromSeconds(30); });

var app = builder.Build();

app.UseWebSockets();

app.Map("/ws", (HttpContext ctx, WebSocketEndpoint endpoint) => endpoint.HandleAsync(ctx));

await app.RunAsync();
