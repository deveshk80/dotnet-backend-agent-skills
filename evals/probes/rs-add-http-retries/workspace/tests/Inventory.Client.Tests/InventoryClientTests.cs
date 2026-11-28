using System.Net;
using Microsoft.Extensions.DependencyInjection;

namespace Inventory.Client.Tests;

public sealed class InventoryClientTests
{
    internal static InventoryClient Create(FakeInventoryApi api, out IDisposable host)
    {
        var built = TestHost.Build(services =>
            services.AddInventoryClient(new Uri("http://inventory.test/"))
                .ConfigurePrimaryHttpMessageHandler(() => api));
        host = built;
        return built.Services.GetRequiredService<InventoryClient>();
    }

    [Fact]
    public async Task Reads_available_stock()
    {
        var api = new FakeInventoryApi((_, _, _) =>
            Task.FromResult(FakeInventoryApi.Json(HttpStatusCode.OK, """{"available":7}""")));
        var client = Create(api, out var host);
        using var _ = host;

        Assert.Equal(7, await client.GetAvailableAsync("sku-1"));
        Assert.Equal("/stock/sku-1", Assert.Single(api.Requests).RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Creates_a_reservation()
    {
        var api = new FakeInventoryApi((_, _, _) =>
            Task.FromResult(FakeInventoryApi.Json(HttpStatusCode.Created, """{"reservationId":"r-1"}""")));
        var client = Create(api, out var host);
        using var _ = host;

        Assert.Equal("r-1", await client.ReserveAsync("sku-1", 2));
        Assert.Equal(HttpMethod.Post, Assert.Single(api.Requests).Method);
    }
}
