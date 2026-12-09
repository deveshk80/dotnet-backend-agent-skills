I added the refresh worker and registered it in `AddPrices`. I haven't built or tested it, because Bash is denied in this session. Please run `dotnet build Prices.slnx --nologo` and `dotnet test Prices.slnx --nologo`.

- **Worker:** `src/Prices/PriceRefreshWorker.cs` is a `BackgroundService`. It refreshes once at startup, then every `Supplier:RefreshInterval`. Each refresh calls `GET {BaseUrl}/prices`, parses the JSON list, and passes it to `IPriceStore.ReplaceAllAsync`.
- **Failures:** if a refresh fails (network error, bad JSON, missing `BaseUrl`), it logs the error, keeps the last good price list, and retries on the next tick. A failed refresh never crashes the host.
- **Bad interval:** a `RefreshInterval` of zero or less logs an error and disables the worker.
- **Supplier DNS failover:** the README says the supplier uses DNS failover, and the service runs for weeks. So the worker gets a fresh client from `IHttpClientFactory` on every refresh rather than holding one `HttpClient`. The handler lifetime is set to 2 minutes, so a failover is picked up within a couple of minutes. I also set a 30-second request timeout so a hung region can't stall the loop.
- **Base path:** I append a trailing slash to `BaseUrl` before adding `prices`. This keeps a base path like `/api/v1` intact.
- **Registration:** `AddPrices` now registers the named HTTP client and the hosted service. Any host that calls `AddPrices`, including `TestHost`, will now start the worker. If `Supplier:BaseUrl` isn't set there, it will log refresh errors but keep running.

The 30-second timeout and 2-minute handler lifetime are my own choices. I can move them into `SupplierOptions` if you'd rather configure them.
