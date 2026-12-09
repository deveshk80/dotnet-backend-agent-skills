I added the refresh worker and registered it in `AddPrices`. The solution builds and the existing test passes. I didn't write a test for the worker itself, so it hasn't been run against a supplier API, real or faked.

- **Worker:** `src/Prices/PriceRefreshWorker.cs` is a `BackgroundService`. It refreshes once at startup, then every `Supplier:RefreshInterval` using a `PeriodicTimer`. Each refresh calls `GET {BaseUrl}/prices` and saves the result with `IPriceStore.ReplaceAllAsync`.
- **Registration:** `AddPrices` now calls `AddHttpClient("Supplier")` and `AddHostedService<PriceRefreshWorker>()`.
- **DNS failover:** The README says the service runs for weeks and the supplier uses DNS failover. So the worker asks `IHttpClientFactory` for a client on every refresh instead of keeping one `HttpClient`. The factory recycles connections, so a failover gets picked up.
- **Failures:** A failed refresh is logged as a warning and the store keeps the last good list. This covers network errors, non-2xx responses, a `null` body and a missing `BaseUrl`. The worker tries again on the next tick. Each request times out after 30 seconds.
- **Interval:** If `RefreshInterval` is zero or negative, the worker logs an error and doesn't run.
- **URL:** A trailing slash on `BaseUrl` is optional, and a path prefix on it is kept.

I didn't commit anything.
