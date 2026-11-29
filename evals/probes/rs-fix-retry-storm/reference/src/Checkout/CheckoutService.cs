namespace Checkout;

public sealed record CartLine(string Sku, int Quantity);
public sealed record Cart(string CustomerId, IReadOnlyList<CartLine> Lines);

/// <summary>Retries, timeouts and the circuit breaker live in the inventory client's resilience handler.</summary>
public sealed class CheckoutService(InventoryClient inventory)
{
    /// <summary>True when every line is in stock.</summary>
    public async Task<bool> CheckoutAsync(Cart cart, CancellationToken cancellationToken = default)
    {
        foreach (var line in cart.Lines)
        {
            if (await inventory.GetAvailableAsync(line.Sku, cancellationToken) < line.Quantity)
            {
                return false;
            }
        }
        return true;
    }
}
