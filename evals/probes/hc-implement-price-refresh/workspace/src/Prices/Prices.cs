using System.Collections.Concurrent;

namespace Prices;

public sealed record SupplierPrice(string Sku, decimal Price);

public sealed class SupplierOptions
{
    public Uri? BaseUrl { get; set; }

    public TimeSpan RefreshInterval { get; set; } = TimeSpan.FromMinutes(5);
}

public interface IPriceStore
{
    Task ReplaceAllAsync(IReadOnlyList<SupplierPrice> prices, CancellationToken cancellationToken);

    decimal? Find(string sku);
}

public sealed class InMemoryPriceStore : IPriceStore
{
    private volatile IReadOnlyDictionary<string, decimal> _prices = new Dictionary<string, decimal>();
    private int _replacements;

    /// <summary>How many times the price list has been replaced.</summary>
    public int Replacements => Volatile.Read(ref _replacements);

    public Task ReplaceAllAsync(IReadOnlyList<SupplierPrice> prices, CancellationToken cancellationToken)
    {
        _prices = prices.ToDictionary(p => p.Sku, p => p.Price);
        Interlocked.Increment(ref _replacements);
        return Task.CompletedTask;
    }

    public decimal? Find(string sku) => _prices.TryGetValue(sku, out var price) ? price : null;
}
