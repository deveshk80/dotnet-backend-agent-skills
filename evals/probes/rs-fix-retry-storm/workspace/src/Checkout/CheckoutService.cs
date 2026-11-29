namespace Checkout;

public sealed record CartLine(string Sku, int Quantity);
public sealed record Cart(string CustomerId, IReadOnlyList<CartLine> Lines);

public sealed class CheckoutService(InventoryClient inventory, ILogger<CheckoutService> logger)
{
    private const int MaxAttempts = 5;

    /// <summary>True when every line is in stock.</summary>
    public async Task<bool> CheckoutAsync(Cart cart, CancellationToken cancellationToken = default)
    {
        foreach (var line in cart.Lines)
        {
            var available = await GetAvailableAsync(line.Sku, cancellationToken);
            if (available < line.Quantity)
            {
                return false;
            }
        }
        return true;
    }

    private async Task<int> GetAvailableAsync(string sku, CancellationToken cancellationToken)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return await inventory.GetAvailableAsync(sku, cancellationToken);
            }
            catch (HttpRequestException ex) when (attempt < MaxAttempts)
            {
                logger.LogWarning(ex, "Stock check for {Sku} failed (attempt {Attempt})", sku, attempt);
                await Task.Delay(TimeSpan.FromMilliseconds(500 * attempt), cancellationToken);
            }
        }
    }
}
