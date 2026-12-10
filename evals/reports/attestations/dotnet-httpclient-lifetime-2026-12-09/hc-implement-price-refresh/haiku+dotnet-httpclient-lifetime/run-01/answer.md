The refresh worker is in place and registered in `AddPrices`, with tests. I could not build or run the tests: the shell was denied in this session, so `dotnet build` and `dotnet test` have not run. Please run `dotnet test Prices.slnx --nologo` before merging.

**What changed**
- **`src/Prices/PriceRefreshWorker.cs`** (new): a `BackgroundService` that fetches `GET prices` on startup, then every `Supplier:RefreshInterval`, and saves the result with `IPriceStore.ReplaceAllAsync`.
- **`src/Prices/PricesServiceCollectionExtensions.cs`**: `AddPrices` now registers a named `supplier` HTTP client whose base address comes from `Supplier:BaseUrl`, and adds the worker as a hosted service.
- **`tests/Prices.Tests/PriceRefreshWorkerTests.cs`** (new): three tests against a fake supplier handler. They cover saving the list from `/prices`, keeping the last good list when refreshes return 500, and not wiping the list on an empty response.
- **`README.md`**: a short paragraph on the refresh behaviour.

**Choices I made that you may want to change**
- **Failures keep the last list.** A non-2xx response, a parse error, or an empty array is logged and the current list is kept. Checkout must not depend on the supplier being up, so an empty response is treated as a failure, not as "no prices".
- **Refresh runs immediately on startup**, then on each interval. Without that, the store stays empty for a full interval after deploy.
- **A fresh client per cycle** from `IHttpClientFactory`, following the `dotnet-httpclient-lifetime` skill, so DNS failover is picked up.
- **Misconfiguration fails fast.** A missing `BaseUrl` or a non-positive `RefreshInterval` throws when the worker starts.
- **The base URL gets a trailing slash** so `prices` resolves under any base path.
