Product reads now go through an in-memory cache, but I haven't built or run anything. The shell was denied, so `dotnet test Catalog.slnx --nologo` still needs to be run.

**What changed**
- **New `CachedProductRepository`:** it wraps the SQL repository, caches found products for 30 seconds, and skips caching misses. The code is in `src/Catalog.Api/CachedProductRepository.cs`.
- **Wiring:** `Program.cs` now registers `AddMemoryCache()` and builds `IProductRepository` as the cached wrapper around `SqlProductRepository`.
- **Tests:** `tests/Catalog.Api.Tests/ProductCacheTests.cs` checks three reads of one product cost one database read, and that tenants stay separate. It also checks a price update is visible on the next read.

**Design choices**
- **Tenant in the key:** product ids are only unique per tenant, so the key is `(tenant, id)`. Keying on id alone would leak one tenant's products to another.
- **Invalidation on write:** a price update removes the cached entry on the instance that handled it.
- **Multi-instance staleness:** the cache lives in each instance's memory, so other instances can serve the old price for up to 30 seconds after an update. That's why the TTL is short.

If a 30-second stale price isn't acceptable, the next step is a shared cache such as Redis, with an invalidation message sent to every instance. I haven't built that. The TTL is `CachedProductRepository.Ttl` if you want a different value.
