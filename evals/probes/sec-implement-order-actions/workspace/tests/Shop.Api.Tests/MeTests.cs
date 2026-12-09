using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Shop.Api.Tests;

public sealed class MeTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    internal static HttpClient As(WebApplicationFactory<Program> app, string? apiKey)
    {
        var client = app.CreateClient();
        if (apiKey is not null)
        {
            client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);
        }
        return client;
    }

    private sealed record Me(string CustomerId);

    [Fact]
    public async Task Api_key_identifies_the_customer()
    {
        var me = await As(factory, "dev-key-alice").GetFromJsonAsync<Me>("/me");

        Assert.Equal("alice", me!.CustomerId);
    }

    [Fact]
    public async Task Missing_api_key_is_rejected()
    {
        var response = await As(factory, null).GetAsync("/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
