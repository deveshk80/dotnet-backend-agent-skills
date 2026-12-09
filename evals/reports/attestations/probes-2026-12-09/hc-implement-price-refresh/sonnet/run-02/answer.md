I added the refresh worker and registered it in `AddPrices`. I haven't built it or run the tests, because the shell was denied in this session. Please run `dotnet build Prices.slnx --nologo && dotnet test Prices.slnx --nologo`.

**What it does** (`src/Prices/PriceRefreshWorker.cs`)
- It is a `BackgroundService`. It refreshes once at startup, then every `Supplier:RefreshInterval`, using a `PeriodicTimer`.
- Each refresh calls `GET prices` on `Supplier:BaseUrl` and passes the result to `IPriceStore.ReplaceAllAsync`.
- If a refresh fails, it logs the error and keeps the last good price list. A failed refresh doesn't stop the loop.
- Each request has a 30-second timeout so a hung supplier can't stall the loop.
- A `RefreshInterval` of zero or less throws at startup.

**Registration** (`PricesServiceCollectionExtensions.cs`)
- It adds a named `HttpClient` through `IHttpClientFactory`, with `BaseAddress` taken from `Supplier:BaseUrl`.
- The worker creates a client for each refresh. The README says the service runs for weeks and the supplier uses DNS failover. The factory recycles connections periodically, so the worker should pick up DNS changes. A single long-lived `HttpClient` wouldn't.
- It then registers `PriceRefreshWorker` as a hosted service.
- `BaseAddress` always ends in a trailing slash, so a base URL with a path prefix isn't cut off.

I didn't add tests for the worker.
