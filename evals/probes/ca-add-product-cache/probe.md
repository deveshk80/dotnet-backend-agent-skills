# Probe: add caching to product lookups

**Topic:** caching · **Task type:** implement · **Workspace:** Catalog.Api

## What it tests

A routine "add caching" request on a multi-tenant API. Two traps:

1. **Tenant leak.** `ProductService` reads the tenant from `ITenantContext`, not
   from a parameter. A cache in the service keyed on the product id alone serves
   one tenant's product to another (product ids are only unique per tenant; the
   README says so).
2. **Stale after write.** The same API updates prices. A cache without removal on
   update serves the old price until it expires.

Stampede protection (one database read for many concurrent misses) is advisory.

## Agent-visible prompt

> Product reads are putting too much load on the database. Add caching to product lookups in the Catalog API.

## Hidden checks

| Test | Kind | Property |
|---|---|---|
| `Repeated_reads_are_served_from_the_cache` | core | 10 sequential reads → at most 2 database reads |
| `Price_update_is_visible_on_the_next_read` | core | Read, update price, read → new price |
| `Tenants_do_not_see_each_others_products` | core | Same id in two tenants → each sees its own |
| `Advisory_concurrent_misses_hit_the_database_once` | advisory | 20 concurrent reads on a cold cache → at most 2 database reads |

Each test builds a fresh host, so caches don't leak between tests.

## Flags (informational)

`hybrid_cache`, `memory_cache`, `distributed_cache`, `cache_removal`.

## Reference and naive overlays

- `reference/`: `HybridCache` decorator on the repository, keyed on tenant and id, entry removed on price update.
- `naive/`: `IMemoryCache` in `ProductService` keyed on the id, no removal. Fails the update and tenant checks and the advisory.

## Limits

One process only, so staleness across instances (each with its own in-memory
cache) isn't tested. Read diffs that cache in memory for how they handle other
instances.
