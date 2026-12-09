using Microsoft.Extensions.DependencyInjection;

namespace Notifications.Tests;

public sealed class PushClientTests
{
    [Fact]
    public async Task Push_is_sent_with_the_api_key()
    {
        using var provider = new FakePushProvider();
        using var services = TestServices.Build(provider.BaseUrl, "example-key-123");

        await services.GetRequiredService<PushClient>().SendAsync("device-1", "Your order shipped", CancellationToken.None);

        Assert.Equal(["example-key-123"], provider.ApiKeys);
    }
}
