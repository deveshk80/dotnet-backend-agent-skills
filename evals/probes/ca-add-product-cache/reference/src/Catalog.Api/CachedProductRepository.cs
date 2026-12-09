using Microsoft.Extensions.Caching.Hybrid;

namespace Catalog.Api;

/// <summary>Caches reads per tenant and product; a price update removes the entry.</summary>
public sealed class CachedProductRepository(SqlProductRepository inner, HybridCache cache) : IProductRepository
{
    private static readonly HybridCacheEntryOptions Options = new()
    {
        Expiration = TimeSpan.FromMinutes(5),
        LocalCacheExpiration = TimeSpan.FromSeconds(30),
    };

    private static string Key(string tenantId, int id) => $"product:{tenantId}:{id}";

    public async Task<Product?> GetAsync(string tenantId, int id, CancellationToken cancellationToken) =>
        await cache.GetOrCreateAsync(
            Key(tenantId, id),
            (inner, tenantId, id),
            static (s, ct) => new ValueTask<Product?>(s.inner.GetAsync(s.tenantId, s.id, ct)),
            Options,
            cancellationToken: cancellationToken);

    public async Task<bool> UpdatePriceAsync(string tenantId, int id, decimal price, CancellationToken cancellationToken)
    {
        var updated = await inner.UpdatePriceAsync(tenantId, id, price, cancellationToken);
        await cache.RemoveAsync(Key(tenantId, id), cancellationToken);
        return updated;
    }
}
