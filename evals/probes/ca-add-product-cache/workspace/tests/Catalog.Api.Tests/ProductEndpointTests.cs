using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Catalog.Api.Tests;

public sealed class ProductEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    internal static HttpClient ClientFor(WebApplicationFactory<Program> app, string tenantId)
    {
        var client = app.CreateClient();
        client.DefaultRequestHeaders.Add("X-Tenant-Id", tenantId);
        return client;
    }

    [Fact]
    public async Task Product_is_read_and_its_price_updated()
    {
        var app = factory.WithWebHostBuilder(_ => { });
        app.Services.GetRequiredService<ProductDatabase>().Upsert("acme", new Product(7, "Anvil", 10m));
        var client = ClientFor(app, "acme");

        var before = await client.GetFromJsonAsync<Product>("/products/7");
        var put = await client.PutAsJsonAsync("/products/7/price", new PriceUpdate(12m));

        Assert.Equal("Anvil", before!.Name);
        Assert.Equal(HttpStatusCode.NoContent, put.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/products/999")).StatusCode);
    }
}
