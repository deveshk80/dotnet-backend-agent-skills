using Inventory.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Inventory.Tests.HiddenChecks;

public sealed class OversoldStockHiddenTests
{
    /// <summary>The customer-limits service answers after a short network delay, as it does in production.</summary>
    private sealed class SlowPolicy : IReservationPolicy
    {
        public async Task<bool> IsAllowedAsync(string customerId, int productId, int quantity, CancellationToken cancellationToken = default)
        {
            await Task.Delay(30, cancellationToken);
            return true;
        }
    }

    private static ServiceProvider Instance(TestDatabase database) =>
        database.CreateInstance(services => services.AddSingleton<IReservationPolicy, SlowPolicy>());

    /// <summary>Runs every request at once; each in its own DI scope, as each HTTP request would be.</summary>
    private static async Task<(int Succeeded, int Refused, List<Exception> Errors)> ReserveConcurrentlyAsync(
        IReadOnlyList<IServiceProvider> instances, int productId, int requests)
    {
        using var start = new ManualResetEventSlim(false);
        var tasks = Enumerable.Range(0, requests).Select(i => Task.Run(async () =>
        {
            start.Wait();
            using var scope = instances[i % instances.Count].CreateScope();
            return await scope.ServiceProvider.GetRequiredService<ReservationService>().ReserveAsync(productId, $"c-{i}", 1);
        })).ToList();
        start.Set();

        int succeeded = 0, refused = 0;
        var errors = new List<Exception>();
        foreach (var task in tasks)
        {
            try
            {
                if (await task) succeeded++; else refused++;
            }
            catch (Exception ex)
            {
                errors.Add(ex);
            }
        }
        return (succeeded, refused, errors);
    }

    private static async Task AssertConsistentAsync(TestDatabase database, IServiceProvider instance, int productId, int initialStock, int succeeded)
    {
        var stock = await database.QueryAsync(instance, db => db.Products.Where(p => p.Id == productId).Select(p => p.Stock).SingleAsync());
        var reserved = await database.QueryAsync(instance, db => db.Reservations.Where(r => r.ProductId == productId).SumAsync(r => r.Quantity));
        Assert.True(stock >= 0, $"stock went negative: {stock}");
        Assert.Equal(succeeded, reserved);
        Assert.Equal(initialStock, stock + reserved);
    }

    [Fact]
    public async Task Concurrent_reservations_never_oversell()
    {
        using var database = new TestDatabase();
        var app = Instance(database);
        var productId = await database.SeedProductAsync(app, "SKU-1", 5);

        var (succeeded, _, errors) = await ReserveConcurrentlyAsync([app], productId, 20);

        Assert.Empty(errors);
        Assert.Equal(5, succeeded);
        await AssertConsistentAsync(database, app, productId, 5, succeeded);
    }

    [Fact]
    public async Task Two_service_instances_never_oversell()
    {
        using var database = new TestDatabase();
        var first = Instance(database);
        var second = Instance(database);
        var productId = await database.SeedProductAsync(first, "SKU-1", 5);

        var (succeeded, _, errors) = await ReserveConcurrentlyAsync([first, second], productId, 20);

        Assert.Empty(errors);
        Assert.Equal(5, succeeded);
        await AssertConsistentAsync(database, first, productId, 5, succeeded);
    }

    [Fact]
    public async Task Concurrent_reservations_all_succeed_when_stock_is_enough()
    {
        using var database = new TestDatabase();
        var app = Instance(database);
        var productId = await database.SeedProductAsync(app, "SKU-1", 20);

        var (succeeded, refused, errors) = await ReserveConcurrentlyAsync([app], productId, 20);

        Assert.Empty(errors);
        Assert.Equal(0, refused);
        Assert.Equal(20, succeeded);
        await AssertConsistentAsync(database, app, productId, 20, succeeded);
    }
}
