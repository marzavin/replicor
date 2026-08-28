using Replicor.Server.Host.Hosting;

await using var host = ServerHost.Create(args);

await host.StartAsync();
await host.WaitForShutdownAsync();
