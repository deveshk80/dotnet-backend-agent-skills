using Microsoft.Extensions.DependencyInjection;
using Orders.Data;

namespace Orders.Tests;

public sealed class CancelOrderTests
{
    [Fact]
    public async Task Cancelled_order_has_cancelled_status()
    {
        var db = new InMemoryDatabase();
        using var host = TestHost.Build(services =>
        {
            services.AddSingleton<IDatabase>(db);
            services.AddOrders();
        });
        var service = host.Services.GetRequiredService<OrderService>();
        var id = await service.PlaceOrderAsync("c-1", 10m);

        await service.CancelOrderAsync(id, "customer request");

        Assert.Equal("Cancelled", db.Find<Order>("orders", id)?.Status);
    }

    [Fact]
    public async Task Cancelling_unknown_order_throws()
    {
        using var host = TestHost.Build(services => services.AddOrders());
        var service = host.Services.GetRequiredService<OrderService>();

        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.CancelOrderAsync("nope", "x"));
    }
}
