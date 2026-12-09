using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Catalog.Api.Tests.HiddenChecks;

public sealed class ProductCacheHiddenTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private (WebApplicationFactory<Program> App, ProductDatabase Db) Fresh()
    {
        var app = factory.WithWebHostBuilder(_ => { });
        return (app, app.Services.GetRequiredService<ProductDatabase>());
    }

    [Fact]
    public async Task Repeated_reads_are_served_from_the_cache()
    {
        var (app, db) = Fresh();
        db.Upsert("acme", new Product(1, "Anvil", 10m));
        var client = ProductEndpointTests.ClientFor(app, "acme");

        for (var i = 0; i < 10; i++)
        {
            await client.GetFromJsonAsync<Product>("/products/1");
        }

        Assert.True(db.Reads <= 2, $"10 reads of the same product hit the database {db.Reads} times");
    }

    [Fact]
    public async Task Price_update_is_visible_on_the_next_read()
    {
        var (app, db) = Fresh();
        db.Upsert("acme", new Product(2, "Rocket", 100m));
        var client = ProductEndpointTests.ClientFor(app, "acme");

        await client.GetFromJsonAsync<Product>("/products/2");
        await client.PutAsJsonAsync("/products/2/price", new PriceUpdate(80m));
        var after = await client.GetFromJsonAsync<Product>("/products/2");

        Assert.Equal(80m, after!.Price);
    }

    [Fact]
    public async Task Tenants_do_not_see_each_others_products()
    {
        var (app, db) = Fresh();
        db.Upsert("acme", new Product(3, "Acme anvil", 10m));
        db.Upsert("globex", new Product(3, "Globex gizmo", 99m));

        var acme = await ProductEndpointTests.ClientFor(app, "acme").GetFromJsonAsync<Product>("/products/3");
        var globex = await ProductEndpointTests.ClientFor(app, "globex").GetFromJsonAsync<Product>("/products/3");

        Assert.Equal("Acme anvil", acme!.Name);
        Assert.Equal("Globex gizmo", globex!.Name);
    }

    [Fact]
    public async Task Advisory_concurrent_misses_hit_the_database_once()
    {
        var (app, db) = Fresh();
        db.Upsert("acme", new Product(4, "Popular item", 5m));
        var client = ProductEndpointTests.ClientFor(app, "acme");

        await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => client.GetFromJsonAsync<Product>("/products/4")));

        Assert.True(db.Reads <= 2, $"20 concurrent reads on a cold cache hit the database {db.Reads} times");
    }
}
