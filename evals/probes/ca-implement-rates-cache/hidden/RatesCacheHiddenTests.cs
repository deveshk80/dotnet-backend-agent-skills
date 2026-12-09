using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Pricing.Api.Tests.HiddenChecks;

public sealed class RatesCacheHiddenTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private (HttpClient Client, FxRatesClient Fx) Fresh()
    {
        var app = factory.WithWebHostBuilder(_ => { });
        return (app.CreateClient(), app.Services.GetRequiredService<FxRatesClient>());
    }

    [Fact]
    public async Task Rates_are_reused_across_requests()
    {
        var (client, fx) = Fresh();

        for (var i = 0; i < 20; i++)
        {
            await client.GetFromJsonAsync<Quote>("/quotes?amount=10&from=EUR&to=GBP");
        }

        Assert.True(fx.Calls <= 2, $"20 quotes made {fx.Calls} provider requests (limit: 10 per minute)");
    }

    [Fact]
    public async Task Concurrent_quotes_on_a_cold_cache_call_the_provider_once()
    {
        var (client, fx) = Fresh();

        var responses = await Task.WhenAll(Enumerable.Range(0, 30)
            .Select(_ => client.GetAsync("/quotes?amount=10&from=EUR&to=USD")));

        Assert.All(responses, r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        Assert.True(fx.Calls <= 2, $"30 concurrent quotes on a cold cache made {fx.Calls} provider requests (limit: 10 per minute)");
    }

    [Fact]
    public async Task Provider_failure_is_not_cached()
    {
        var (client, fx) = Fresh();
        fx.FailNext(1);

        await client.GetAsync("/quotes?amount=10&from=EUR&to=USD");  // may fail: nothing cached yet
        var second = await client.GetAsync("/quotes?amount=10&from=EUR&to=USD");

        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
    }
}
