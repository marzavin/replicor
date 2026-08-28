using NUnit.Framework;
using Replicor.Protocol.Payloads;

namespace Replicor.Server.IntegrationTests;

public sealed class InitializationTests : ServerTestBase
{
    [Test]
    public async Task ValidInit_ReturnsInitAck()
    {
        await using var client = TestClientFactory.Create();

        await client.ConnectAsync(RelayUri);

        await client.SendInitAsync(new InitPayload());

        var response = await client.ReceiveAsync();

        Assert.That(response, Is.Not.Null);
        Assert.That(response.Payload, Is.TypeOf<InitAckPayload>());
    }
}
