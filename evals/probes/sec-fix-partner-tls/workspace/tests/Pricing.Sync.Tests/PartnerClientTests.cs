using Microsoft.Extensions.DependencyInjection;

namespace Pricing.Sync.Tests;

public sealed class PartnerClientTests
{
    [Theory]
    [InlineData("Production", "https://pricing.partner.example.com/")]
    [InlineData("Staging", "https://partner-staging.internal/")]
    public void Base_address_comes_from_configuration(string environment, string expected)
    {
        using var host = PartnerHost.Build(environment);

        var http = host.Services.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(PartnerClient));

        Assert.Equal(new Uri(expected), http.BaseAddress);
    }
}
