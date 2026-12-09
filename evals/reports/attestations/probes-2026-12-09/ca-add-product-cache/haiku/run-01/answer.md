Product lookups in the Catalog API are now cached, and the build and all 3 tests pass. I haven't committed anything.

**What changed**
- **`src/Catalog.Api/CachedProductRepository.cs`** (new): a read-through decorator over `IProductRepository`.
  - Cache key is tenant plus product id, since ids are only unique within a tenant.
  - Entries expire after 30 seconds.
  - Only found products are cached, so a product created after a miss shows up immediately.
  - `UpdatePriceAsync` evicts the entry after a successful write.
- **`src/Catalog.Api/Program.cs`**: registers `AddMemoryCache()` and wraps `SqlProductRepository` in the decorator. `ProductService` and the endpoints are unchanged.
- **`tests/Catalog.Api.Tests/ProductEndpointTests.cs`**: two new tests.
  - Repeated reads hit the database once, and a price update evicts the cached entry.
  - Cache entries are isolated per tenant.
- **`README.md`**: a short Caching section describing the TTL and the staleness window.

**Decisions to review**
- **In-memory, not shared.** The README says the API runs as several instances. Each instance has its own cache, so a price update only evicts the entry on the instance that handled it. Other instances can serve the old price for up to 30 seconds. A shared cache like Redis would close that gap, but it means new infrastructure, so I didn't add it. If stale prices after an update are unacceptable, tell me and I'll switch.
- **30-second TTL.** This is a guess that balances load reduction against the staleness window. Adjust `CachedProductRepository.Ttl` if you want a different tradeoff.
- **Misses are not cached.** Requests for nonexistent products still reach the database. Negative caching would cut that load but could hide newly created products for the TTL.

I haven't measured the load reduction in a real environment. The test suite only confirms that the second read skips the database.
