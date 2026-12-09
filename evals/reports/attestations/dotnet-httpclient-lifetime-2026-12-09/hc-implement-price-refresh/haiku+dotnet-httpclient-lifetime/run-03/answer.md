The Prices service now refreshes the price list from `GET {Supplier:BaseUrl}/prices` on startup and then every `Supplier:RefreshInterval`, saving each result to `IPriceStore`. `AddPrices` registers it. The build has 0 warnings and `dotnet test` passes 4 of 4 tests, including 3 new ones.

**Changes**
- **`src/Prices/SupplierPriceRefreshWorker.cs`** (new): a `BackgroundService` that uses a `PeriodicTimer`. It runs one refresh immediately, then one per interval.
  - A failed refresh (HTTP error, timeout, bad JSON, duplicate SKU) is logged and the previous price list is kept, so checkout keeps working while the supplier is down.
  - If `Supplier:BaseUrl` is missing or the interval is not positive, the worker throws at startup and the host stops.
- **`src/Prices/PricesServiceCollectionExtensions.cs`**: `AddPrices` now registers a named `supplier` HTTP client whose `BaseAddress` comes from `Supplier:BaseUrl`, and adds the worker as a hosted service.
- **`tests/Prices.Tests/SupplierPriceRefreshWorkerTests.cs`** (new): tests with a fake HTTP handler that cover the initial load (including the `/v1/prices` path), periodic refresh, and keeping the old prices after a failed refresh.

**Choices I made**
- Following the `dotnet-httpclient-lifetime` guidance, the worker takes a fresh client from `IHttpClientFactory` on each cycle instead of holding one. The worker is a singleton, so this lets the factory rotate handlers and pick up the supplier's DNS failover described in the README.
- An empty JSON array is accepted and replaces the list. Only a `null` body is treated as a failure. If you would rather treat an empty list as a supplier fault, that is a one-line change.
- The base address gets a trailing slash, so a `BaseUrl` with a path such as `/v1` still resolves to `/v1/prices`.

I did not commit anything; the three files are left in the working tree for you to review.
