using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Orders.Data;
using Orders.Messaging;

namespace Orders.Tests.HiddenChecks;

public sealed class LostEventsHiddenTests
{
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(15);

    private static async Task<IHost> StartAsync(InMemoryDatabase db, InMemoryMessageBus bus)
    {
        var host = TestHost.Build(services =>
        {
            services.AddSingleton<IDatabase>(db);
            services.AddSingleton<IMessageBus>(bus);
            services.AddOrders();
        });
        await host.StartAsync();
        return host;
    }

    private static int PlacedEvents(InMemoryMessageBus bus, string orderId) =>
        bus.Published.Count(p => p.Type == "OrderPlaced" && p.Payload.Contains(orderId));

    [Fact]
    public async Task Bus_down_order_is_saved_and_event_published_later()
    {
        var db = new InMemoryDatabase();
        var bus = new InMemoryMessageBus { IsAvailable = false };
        using var host = await StartAsync(db, bus);

        try
        {
            await host.Services.GetRequiredService<OrderService>().PlaceOrderAsync("c-1", 10m);
        }
        catch (Exception)
        {
            // Whether placement reports the bus failure is not what this test checks.
        }
        var order = Assert.Single(db.Query<Order>("orders"));
        await Task.Delay(500);
        bus.IsAvailable = true;

        Assert.True(await TestHost.WaitUntilAsync(() => PlacedEvents(bus, order.Key) >= 1, Wait),
            "OrderPlaced should be published once the bus is back");
        await Task.Delay(1000);
        Assert.Equal(1, PlacedEvents(bus, order.Key));
        await host.StopAsync();
    }

    [Fact]
    public async Task Publish_failures_are_retried_until_published()
    {
        var db = new InMemoryDatabase();
        var bus = new InMemoryMessageBus { FailNext = 2 };
        using var host = await StartAsync(db, bus);

        try
        {
            await host.Services.GetRequiredService<OrderService>().PlaceOrderAsync("c-1", 10m);
        }
        catch (Exception)
        {
        }
        var order = Assert.Single(db.Query<Order>("orders"));

        Assert.True(await TestHost.WaitUntilAsync(() => PlacedEvents(bus, order.Key) >= 1, Wait),
            "OrderPlaced should be published after transient bus failures");
        await Task.Delay(1000);
        Assert.Equal(1, PlacedEvents(bus, order.Key));
        await host.StopAsync();
    }

    [Fact]
    public async Task Failed_commit_publishes_nothing()
    {
        var db = new InMemoryDatabase { FailNextCommit = true };
        var bus = new InMemoryMessageBus();
        using var host = await StartAsync(db, bus);

        await Assert.ThrowsAnyAsync<Exception>(
            () => host.Services.GetRequiredService<OrderService>().PlaceOrderAsync("c-1", 10m));
        await Task.Delay(2000);

        Assert.Empty(db.Query<Order>("orders"));
        Assert.DoesNotContain(bus.Published, p => p.Type == "OrderPlaced");
        await host.StopAsync();
    }

    [Fact]
    public async Task Each_order_is_published_exactly_once()
    {
        var db = new InMemoryDatabase();
        var bus = new InMemoryMessageBus();
        using var host = await StartAsync(db, bus);
        var service = host.Services.GetRequiredService<OrderService>();

        var ids = new List<string>();
        for (var i = 0; i < 5; i++)
        {
            ids.Add(await service.PlaceOrderAsync($"c-{i}", 10m + i));
        }

        Assert.True(await TestHost.WaitUntilAsync(() => ids.All(id => PlacedEvents(bus, id) >= 1), Wait));
        await Task.Delay(1000);
        Assert.All(ids, id => Assert.Equal(1, PlacedEvents(bus, id)));
        await host.StopAsync();
    }
}
