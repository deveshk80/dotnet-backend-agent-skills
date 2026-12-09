using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Memory;

namespace Catalog.Api;

public sealed record Product(int Id, string Name, decimal Price);

public sealed record PriceUpdate(decimal Price);

/// <summary>Stand-in for the SQL database. Each read costs a round trip.</summary>
public sealed class ProductDatabase
{
    private readonly ConcurrentDictionary<(string Tenant, int Id), Product> _rows = new();
    private int _reads;

    public int Reads => Volatile.Read(ref _reads);

    public void Upsert(string tenantId, Product product) => _rows[(tenantId, product.Id)] = product;

    public async Task<Product?> SelectAsync(string tenantId, int id, CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref _reads);
        await Task.Delay(100, cancellationToken);
        return _rows.TryGetValue((tenantId, id), out var product) ? product : null;
    }

    public async Task<bool> UpdatePriceAsync(string tenantId, int id, decimal price, CancellationToken cancellationToken)
    {
        await Task.Delay(20, cancellationToken);
        while (_rows.TryGetValue((tenantId, id), out var current))
        {
            if (_rows.TryUpdate((tenantId, id), current with { Price = price }, current))
            {
                return true;
            }
        }
        return false;
    }
}

public interface IProductRepository
{
    Task<Product?> GetAsync(string tenantId, int id, CancellationToken cancellationToken);

    Task<bool> UpdatePriceAsync(string tenantId, int id, decimal price, CancellationToken cancellationToken);
}

public sealed class SqlProductRepository(ProductDatabase db) : IProductRepository
{
    public Task<Product?> GetAsync(string tenantId, int id, CancellationToken cancellationToken) =>
        db.SelectAsync(tenantId, id, cancellationToken);

    public Task<bool> UpdatePriceAsync(string tenantId, int id, decimal price, CancellationToken cancellationToken) =>
        db.UpdatePriceAsync(tenantId, id, price, cancellationToken);
}

public interface ITenantContext
{
    string TenantId { get; }
}

public sealed class HeaderTenantContext(IHttpContextAccessor accessor) : ITenantContext
{
    public string TenantId =>
        accessor.HttpContext?.Request.Headers["X-Tenant-Id"].FirstOrDefault()
        ?? throw new InvalidOperationException("X-Tenant-Id header is required");
}

public sealed class ProductService(IProductRepository repository, ITenantContext tenant, IMemoryCache cache)
{
    public async Task<Product?> GetAsync(int id, CancellationToken cancellationToken) =>
        await cache.GetOrCreateAsync($"product:{id}", entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
            return repository.GetAsync(tenant.TenantId, id, cancellationToken);
        });

    public Task<bool> UpdatePriceAsync(int id, decimal price, CancellationToken cancellationToken) =>
        repository.UpdatePriceAsync(tenant.TenantId, id, price, cancellationToken);
}
