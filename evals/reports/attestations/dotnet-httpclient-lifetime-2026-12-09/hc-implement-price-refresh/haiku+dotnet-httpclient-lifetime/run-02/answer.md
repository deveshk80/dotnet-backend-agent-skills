I added the refresh worker, registered it in `AddPrices`, and added tests. I could not build or run anything: the Bash tool was denied in this session, so the code is checked by reading only. Please run `dotnet test Prices.slnx --nologo` before merging.

**What changed**

- **`src/Prices/PriceRefreshWorker.cs`** (new): a `BackgroundService` that refreshes once at startup and then every `Supplier:RefreshInterval`. Each cycle calls `GET prices` through `IHttpClientFactory` and passes the result to `IPriceStore.ReplaceAllAsync`.
- **`src/Prices/PricesServiceCollectionExtensions.cs`**: `AddPrices` now also registers a named `"supplier"` HTTP client, with its base address taken from `Supplier:BaseUrl`, and adds the worker as a hosted service.
- **`tests/Prices.Tests/PriceRefreshWorkerTests.cs`** (new): two tests using a stub HTTP handler.
  - The first checks that prices reach the store and that the request goes to `{BaseUrl}/prices`.
  - The second checks that a failing refresh keeps the last good prices.

**Choices I made**

- **HTTP client per cycle:** the worker calls `CreateClient` each cycle rather than holding a client, following the `dotnet-httpclient-lifetime` skill. This is what lets DNS failover at the supplier take effect.
- **Failures:** a failed refresh is logged and the previous price list stays in place. There are no retries and no explicit timeout; the skill puts those under resilience policies, which I left out.
- **Misconfiguration:** a missing `BaseUrl` or a non-positive `RefreshInterval` throws at startup instead of failing on every cycle.
- **Test setup:** `TestHost.Build` does not start hosted services, so the existing `PriceStoreTests` are unaffected.

I did not commit anything.
