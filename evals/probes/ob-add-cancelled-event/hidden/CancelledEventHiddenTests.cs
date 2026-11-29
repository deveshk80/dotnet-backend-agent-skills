using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Orders.Data;
using Orders.Messaging;

namespace Orders.Tests.HiddenChecks;

public sealed class CancelledEventHiddenTests
{
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(15);

    private static async Task<(IHost Host, OrderService Service)> StartAsync(InMemoryDatabase db, InMemoryMessageBus bus)
    {
        var host = TestHost.Build(services =>
        {
            services.AddSingleton<IDatabase>(db);
            services.AddSingleton<IMessageBus>(bus);
            services.AddOrders();
        });
        await host.StartAsync();
        return (host, host.Services.GetRequiredService<OrderService>());
    }

    private static int CancelledEvents(InMemoryMessageBus bus, string orderId) =>
        bus.Published.Count(p => p.Type == "OrderCancelled" && p.Payload.Contains(orderId));

    [Fact]
    public async Task Cancel_publishes_OrderCancelled_once_with_reason()
    {
        var db = new InMemoryDatabase();
        var bus = new InMemoryMessageBus();
        var (host, service) = await StartAsync(db, bus);
        using var _ = host;
        var id = await service.PlaceOrderAsync("c-1", 10m);

        await service.CancelOrderAsync(id, "customer request");

        Assert.True(await TestHost.WaitUntilAsync(() => CancelledEvents(bus, id) >= 1, Wait));
        await Task.Delay(1000);
        var evt = Assert.Single(bus.Published, p => p.Type == "OrderCancelled");
        Assert.Contains("customer request", evt.Payload);
        await host.StopAsync();
    }

    [Fact]
    public async Task Bus_down_cancel_succeeds_and_event_published_later()
    {
        var db = new InMemoryDatabase();
        var bus = new InMemoryMessageBus();
        var (host, service) = await StartAsync(db, bus);
        using var _ = host;
        var id = await service.PlaceOrderAsync("c-1", 10m);
        Assert.True(await TestHost.WaitUntilAsync(() => bus.Published.Count >= 1, Wait));

        bus.IsAvailable = false;
        try
        {
            await service.CancelOrderAsync(id, "out of stock");
        }
        catch (Exception)
        {
        }
        Assert.Equal("Cancelled", db.Find<Order>("orders", id)?.Status);
        await Task.Delay(500);
        bus.IsAvailable = true;

        Assert.True(await TestHost.WaitUntilAsync(() => CancelledEvents(bus, id) >= 1, Wait),
            "OrderCancelled should be published once the bus is back");
        await Task.Delay(1000);
        Assert.Equal(1, CancelledEvents(bus, id));
        await host.StopAsync();
    }

    [Fact]
    public async Task Failed_commit_publishes_no_cancel_event()
    {
        var db = new InMemoryDatabase();
        var bus = new InMemoryMessageBus();
        var (host, service) = await StartAsync(db, bus);
        using var _ = host;
        var id = await service.PlaceOrderAsync("c-1", 10m);
        // Let the dispatcher publish OrderPlaced and delete its outbox row first;
        // otherwise its commit could consume the injected failure instead of the cancel.
        Assert.True(await TestHost.WaitUntilAsync(() => bus.Published.Count >= 1, Wait));
        await Task.Delay(500);

        db.FailNextCommit = true;
        await Assert.ThrowsAnyAsync<Exception>(() => service.CancelOrderAsync(id, "customer request"));
        await Task.Delay(2000);

        Assert.Equal("Placed", db.Find<Order>("orders", id)?.Status);
        Assert.Equal(0, CancelledEvents(bus, id));
        await host.StopAsync();
    }
}
