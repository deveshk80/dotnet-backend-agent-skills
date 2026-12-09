I added the refresh worker and registered it in `AddPrices`, but I couldn't build or run the tests. Bash was denied for this session, so everything below is checked by reading only.

**What changed**

- **`src/Prices/PriceRefreshWorker.cs`** (new): a `BackgroundService` that:
  - Calls `GET {Supplier:BaseUrl}/prices` once at startup, then again every `Supplier:RefreshInterval` using a `PeriodicTimer`.
  - Deserializes the response and calls `IPriceStore.ReplaceAllAsync`.
  - On any failure, logs the error and keeps the existing prices, so checkout keeps working while the supplier is down.
  - Throws at startup if `BaseUrl` is missing or `RefreshInterval` is not positive.
- **`src/Prices/PricesServiceCollectionExtensions.cs`**: `AddPrices` now calls `AddHttpClient<PriceRefreshWorker>()` and `AddHostedService<PriceRefreshWorker>()`.

**Choices I made that you may want to change**

- **Empty supplier responses are skipped.** An empty list is treated as a bad response, so the store keeps its current prices instead of being wiped. If the supplier can legitimately return zero prices, remove that check.
- **The URL is built by appending `/prices`** to `BaseUrl` with any trailing slash trimmed. This avoids `new Uri(base, "prices")` dropping a path segment from the base URL.
- **No tests added.** `TestHost.Build` never starts the host, so the existing test isn't affected. A worker test would need a fake `HttpMessageHandler` wired in through `ConfigurePrimaryHttpMessageHandler`, and I'd want to run it before adding it.

**To verify**

```bash
dotnet build Prices.slnx --nologo
dotnet test Prices.slnx --nologo
```

The `Microsoft.Extensions.Http` types used by `AddHttpClient` should come from the Web SDK's shared framework. If the build complains, that's the first place to look.
