namespace Replicor.Server.Host.Hosting;

public sealed class ServerHost : IAsyncDisposable
{
    private readonly WebApplication _application;

    private ServerHost(WebApplication application)
    {
        _application = application;
    }

    public static ServerHost Create(string[] args = null, int? port = null)
    {
        var builder = WebApplication.CreateBuilder(args ?? []);

        builder.WebHost.UseUrls($"http://127.0.0.1:{port ?? 0}");

        builder.Services.AddServer();

        builder.Logging.ClearProviders();
        builder.Logging.AddConsole();

        var app = builder.Build();

        app.UseServer();

        return new ServerHost(app);
    }

    public Uri GetWebSocketUri(string path)
    {
        var address = _application.Urls.FirstOrDefault() ?? throw new InvalidOperationException("Server host has not been started.");

        var builder = new UriBuilder(address) { Scheme = "ws", Path = path };

        return builder.Uri;
    }

    public Task StartAsync(CancellationToken cancellationToken = default)
    {
        return _application.StartAsync(cancellationToken);
    }

    public Task WaitForShutdownAsync(CancellationToken cancellationToken = default)
    {
        return _application.WaitForShutdownAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken = default)
    {
        return _application.StopAsync(cancellationToken);
    }

    public ValueTask DisposeAsync()
    {
        return _application.DisposeAsync();
    }
}
