I added the rates cache, but I couldn't build or run the tests. The shell was denied partway through, so none of this has been compiled yet.

**What changed**
- **`CachedFxRates`** in `src/Pricing.Api/Fx.cs` is a new singleton that sits in front of `FxRatesClient`. It reuses rates for 1 minute, since the provider only publishes once a minute. That is about 1 provider call per minute, well under the limit of 10.
- **Concurrent requests:** when the cache expires, only one request goes to the provider and the others wait for its result. Without this, a burst right after expiry would still trigger 429s.
- **Provider failures:** if a refresh fails (including a 429), it serves the cached rates as long as they are under 5 minutes old, which is the README's limit for quotes. After that the error comes through as before.
- **Wiring:** `QuoteService` now uses `CachedFxRates`. `Program.cs` registers it as a singleton, because `QuoteService` is scoped and a per-request cache would do nothing. It also registers `TimeProvider`.
- **Tests:** I added three to `QuoteEndpointTests.cs`:
  - 50 concurrent calls plus one more make a single provider call.
  - Rates refresh after 61 seconds.
  - Cached rates are served when a refresh fails.

**What's still open**
- Run `dotnet test Pricing.slnx --nologo` to check it compiles and passes.
- The cache is per instance. If you run several instances, each one calls the provider about once a minute, so the total only matters if the instance count approaches 10.
