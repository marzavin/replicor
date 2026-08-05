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

var builder = WebApplication.CreateBuilder(args);

// Serialization
builder.Services.AddSingleton<IMessageTypeRegistry, MessageTypeRegistry>();
builder.Services.AddSingleton<IPayloadSerializer, PayloadSerializer>();
builder.Services.AddSingleton<IMessageSerializer, MessageSerializer>();

// Message Processing
builder.Services.AddSingleton<IMessageReader, MessageReader>();
builder.Services.AddSingleton<IMessageWriter, MessageWriter>();
builder.Services.AddSingleton<IMessageProcessor, MessageProcessor>();

builder.Services.AddSingleton<IConnectionFactory, WebSocketConnectionFactory>();
builder.Services.AddSingleton<IAuthenticator, Authenticator>();
builder.Services.AddSingleton<IRouter, Router>();
builder.Services.AddSingleton<IConnectionRegistry, ConnectionRegistry>();
builder.Services.AddSingleton<ISessionHandler, SessionHandler>();
builder.Services.AddSingleton<WebSocketEndpoint>();

builder.Services.AddWebSockets(options => { options.KeepAliveInterval = TimeSpan.FromSeconds(30); });

var app = builder.Build();

app.UseWebSockets();

app.Map("/ws", (HttpContext ctx, WebSocketEndpoint endpoint) => endpoint.HandleAsync(ctx));

await app.RunAsync();
