using Inventory.Data;
using Microsoft.EntityFrameworkCore;

namespace Inventory;

public sealed class ReservationService(InventoryDbContext db, IReservationPolicy policy, TimeProvider clock)
{
    /// <summary>Reserves <paramref name="quantity"/> units. Returns false if the product is unknown, stock is too low, or the policy refuses.</summary>
    public async Task<bool> ReserveAsync(int productId, string customerId, int quantity, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

        var product = await db.Products.SingleOrDefaultAsync(p => p.Id == productId, cancellationToken);
        if (product is null || product.Stock < quantity)
        {
            return false;
        }

        if (!await policy.IsAllowedAsync(customerId, productId, quantity, cancellationToken))
        {
            return false;
        }

        product.Stock -= quantity;
        db.Reservations.Add(new Reservation
        {
            ProductId = productId,
            CustomerId = customerId,
            Quantity = quantity,
            CreatedAt = clock.GetUtcNow(),
        });
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
