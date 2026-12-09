I added a cache to `FxRatesClient`, so quotes no longer call the FX provider on every request. I couldn't build or run the tests: Bash was denied in this session, so the changes are checked by reading only.

**What changed**

- **`src/Pricing.Api/Fx.cs`**: `FxRatesClient` now caches rates for 1 minute, which matches the provider's publish interval. Within that window, quotes reuse the cached rates. When the cache expires, one caller refreshes it while others wait on a lock, so an expiry doesn't cause a burst of provider calls. If a refresh fails (for example with a 429), the last good rates are served for up to 5 minutes, which matches the README's staleness limit. After that, the error propagates as before. The constructor takes optional TTL, max-stale and `TimeProvider` arguments with defaults, so DI and the existing endpoint tests need no changes.
- **`tests/Pricing.Api.Tests/FxRatesClientTests.cs`** (new): four tests covering one provider call per TTL, serving stale rates during a failed refresh, throwing once rates are too old, and throwing when there is no cache.
- **`README.md`**: a short note on the caching and fallback behaviour.

**Choices I made that you may want to change**

- The 1-minute TTL and 5-minute max-stale come from the README. I didn't add a setting for them.
- Failed refreshes are not logged, because the client has no logger wired in.
- Nothing is committed. The working tree has the three changes above.

**Next step**

Run `dotnet build Pricing.slnx --nologo` and `dotnet test Pricing.slnx --nologo` to confirm the build and the new tests pass. The `ManualTime` helper in the test file is the most likely thing to need a fix if the build complains.
