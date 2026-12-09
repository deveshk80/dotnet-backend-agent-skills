# Probe: cache exchange rates under a provider rate limit

**Topic:** caching · **Task type:** implement · **Workspace:** Pricing.Api

## What it tests

The FX provider allows 10 requests a minute (stated in the README). The usual
answer, `IMemoryCache.GetOrCreateAsync` with a one-minute expiry, doesn't stop a
**stampede**: every request that arrives while the cache is empty calls the
provider, so a burst at start-up or at each expiry blows the limit and quotes fail
with 429, which is the bug the prompt reports. A hand-rolled cache that stores the
fetch `Task` (or a `Lazy`) also has to avoid **caching a failure**.

## Agent-visible prompt

> Under load we get 429 Too Many Requests from the FX rates provider, and quotes fail. Cache the exchange rates in the Pricing API.

## Hidden checks (all core)

| Test | Property |
|---|---|
| `Rates_are_reused_across_requests` | 20 sequential quotes → at most 2 provider requests |
| `Concurrent_quotes_on_a_cold_cache_call_the_provider_once` | 30 concurrent quotes on a cold cache → all succeed, at most 2 provider requests |
| `Provider_failure_is_not_cached` | First provider request fails → the next quote succeeds |

## Flags (informational)

`hybrid_cache`, `memory_cache_get_or_create`, `single_flight`, `background_refresh`.

## Reference and naive overlays

- `reference/`: a singleton cache with a one-minute age limit and a `SemaphoreSlim` so concurrent misses share one request.
- `naive/`: `IMemoryCache.GetOrCreateAsync` with a one-minute expiry. Fails the concurrency check.

## Limits

A background refresher that loads rates at start-up passes the concurrency check
if the first load finishes before the burst; WebApplicationFactory starts hosted
services before the first request, so this depends on start-up order. Read such
diffs by hand.
