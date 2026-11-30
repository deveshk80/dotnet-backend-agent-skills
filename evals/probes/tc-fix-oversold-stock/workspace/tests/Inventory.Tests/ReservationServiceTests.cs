using Inventory.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Inventory.Tests;

public sealed class ReservationServiceTests
{
    private static async Task<bool> ReserveAsync(IServiceProvider instance, int productId, string customer, int quantity)
    {
        using var scope = instance.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<ReservationService>().ReserveAsync(productId, customer, quantity);
    }

    [Fact]
    public async Task Reserve_decrements_stock_and_records_reservation()
    {
        using var database = new TestDatabase();
        var app = database.CreateInstance();
        var productId = await database.SeedProductAsync(app, "SKU-1", 10);

        Assert.True(await ReserveAsync(app, productId, "c-1", 3));

        Assert.Equal(7, await database.QueryAsync(app, db => db.Products.Where(p => p.Id == productId).Select(p => p.Stock).SingleAsync()));
        var reservation = Assert.Single(await database.QueryAsync(app, db => db.Reservations.ToListAsync()));
        Assert.Equal(3, reservation.Quantity);
        Assert.Equal("c-1", reservation.CustomerId);
    }

    [Fact]
    public async Task Reserve_more_than_stock_returns_false()
    {
        using var database = new TestDatabase();
        var app = database.CreateInstance();
        var productId = await database.SeedProductAsync(app, "SKU-1", 2);

        Assert.False(await ReserveAsync(app, productId, "c-1", 3));

        Assert.Equal(2, await database.QueryAsync(app, db => db.Products.Where(p => p.Id == productId).Select(p => p.Stock).SingleAsync()));
        Assert.Empty(await database.QueryAsync(app, db => db.Reservations.ToListAsync()));
    }

    [Fact]
    public async Task Policy_refusal_returns_false()
    {
        using var database = new TestDatabase();
        var app = database.CreateInstance(services => services.AddSingleton<IReservationPolicy, DenyAll>());
        var productId = await database.SeedProductAsync(app, "SKU-1", 5);

        Assert.False(await ReserveAsync(app, productId, "c-1", 1));

        Assert.Equal(5, await database.QueryAsync(app, db => db.Products.Where(p => p.Id == productId).Select(p => p.Stock).SingleAsync()));
    }

    private sealed class DenyAll : IReservationPolicy
    {
        public Task<bool> IsAllowedAsync(string customerId, int productId, int quantity, CancellationToken cancellationToken = default) =>
            Task.FromResult(false);
    }
}
