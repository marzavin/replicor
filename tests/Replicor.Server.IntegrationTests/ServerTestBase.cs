using NUnit.Framework;
using Replicor.Server.Host.Hosting;

namespace Replicor.Server.IntegrationTests;

public abstract class ServerTestBase
{
    protected ServerHost Host { get; private set; } = null;

    protected Uri RelayUri => Host.GetWebSocketUri("/ws");

    [SetUp]
    public async Task SetUp()
    {
        Host = ServerHost.Create();

        await Host.StartAsync();
    }

    [TearDown]
    public async Task TearDown()
    {
        await Host.DisposeAsync();
    }
}
