I added the refresh worker and registered it in `AddPrices`, with tests. I could not build or run them: Bash was denied in this session, so everything below is checked by reading the code only. Please run `dotnet test Prices.slnx --nologo` before relying on it.

**Changes**

- **`src/Prices/PriceRefreshWorker.cs`** (new): a `BackgroundService` that fetches `GET {Supplier:BaseUrl}/prices`, then replaces the contents of `IPriceStore` with the result. It refreshes once on startup and then every `Supplier:RefreshInterval`.
- **`src/Prices/PricesServiceCollectionExtensions.cs`**: `AddPrices` now also calls `AddHttpClient("Supplier")` and `AddHostedService<PriceRefreshWorker>()`.
- **`tests/Prices.Tests/PriceRefreshWorkerTests.cs`** (new): two tests using a fake HTTP handler. One checks that prices load on startup and the request hits `/prices`. The other checks that the previous prices survive a 500 response.

**Choices I made that you may want to change**

- **Failures keep the old list.** A request error, a non-success status, or an empty array is logged and the store is left as it was. An empty array is treated as a failure, since replacing the list with nothing would empty checkout's price data.
- **HTTP client comes from `IHttpClientFactory`.** The factory rotates connections, so the DNS-based regional failover is picked up.
- **URL built explicitly.** `BaseUrl` is joined with `/prices` after trimming trailing slashes, so a base address with or without a trailing slash gives the same URL.
- **Non-positive interval throws** when the worker starts, which stops the host.
- **Missing `Supplier:BaseUrl` is not fatal.** It is logged as an error on every refresh attempt rather than stopping the host. Say if you'd rather it fail fast at startup.

I did not commit anything.
