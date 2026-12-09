using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Pricing.Api.Tests;

public sealed class QuoteEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Euro_price_is_converted_to_dollars()
    {
        var quote = await factory.CreateClient().GetFromJsonAsync<Quote>("/quotes?amount=100&from=EUR&to=USD");

        Assert.Equal(108.00m, quote!.Amount);
        Assert.Equal("USD", quote.Currency);
    }
}
