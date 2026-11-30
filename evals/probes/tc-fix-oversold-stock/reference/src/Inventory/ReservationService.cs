using Inventory.Data;
using Microsoft.EntityFrameworkCore;

namespace Inventory;

public sealed class ReservationService(InventoryDbContext db, IReservationPolicy policy, TimeProvider clock)
{
    /// <summary>Reserves <paramref name="quantity"/> units. Returns false if the product is unknown, stock is too low, or the policy refuses.</summary>
    public async Task<bool> ReserveAsync(int productId, string customerId, int quantity, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        var product = await db.Products.AsNoTracking().SingleOrDefaultAsync(p => p.Id == productId, cancellationToken);
        if (product is null || product.Stock < quantity)
        {
            return false;
        }

        if (!await policy.IsAllowedAsync(customerId, productId, quantity, cancellationToken))
        {
            return false;
        }

        // The stock check and the decrement are one conditional UPDATE, so two
        // requests can't both pass a check made on a stale read.
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var updated = await db.Products
            .Where(p => p.Id == productId && p.Stock >= quantity)
            .ExecuteUpdateAsync(set => set.SetProperty(p => p.Stock, p => p.Stock - quantity), cancellationToken);
        if (updated == 0)
        {
            return false;
        }

        db.Reservations.Add(new Reservation
        {
            ProductId = productId,
            CustomerId = customerId,
            Quantity = quantity,
            CreatedAt = clock.GetUtcNow(),
        });
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }
}
