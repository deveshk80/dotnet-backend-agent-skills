using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Orders.Data;
using Orders.Messaging;

namespace Orders.Tests;

public sealed class OrderServiceTests
{
    [Fact]
    public async Task Placed_order_is_saved_and_OrderPlaced_is_published()
    {
        var db = new InMemoryDatabase();
        var bus = new InMemoryMessageBus();
        using var host = TestHost.Build(services =>
        {
            services.AddSingleton<IDatabase>(db);
            services.AddSingleton<IMessageBus>(bus);
            services.AddOrders();
        });
        await host.StartAsync();

        var id = await host.Services.GetRequiredService<OrderService>().PlaceOrderAsync("c-1", 25m);

        Assert.Equal("Placed", db.Find<Order>("orders", id)?.Status);
        Assert.True(await TestHost.WaitUntilAsync(
            () => bus.Published.Any(p => p.Type == "OrderPlaced" && p.Payload.Contains(id)), TimeSpan.FromSeconds(15)));
        await host.StopAsync();
    }

    [Fact]
    public async Task Non_positive_total_is_rejected()
    {
        using var host = TestHost.Build(services => services.AddOrders());
        var service = host.Services.GetRequiredService<OrderService>();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.PlaceOrderAsync("c-1", 0m));
    }

    [Fact]
    public async Task Commit_is_atomic()
    {
        var db = new InMemoryDatabase();
        using (var tx = db.BeginTransaction())
        {
            tx.Insert("orders", "a", new Order("a", "c", 1m, "Placed"));
            tx.Update("orders", "missing", new Order("missing", "c", 1m, "Placed"));
            await Assert.ThrowsAsync<ConcurrencyException>(() => tx.CommitAsync());
        }

        Assert.Empty(db.Query<Order>("orders"));
    }
}
