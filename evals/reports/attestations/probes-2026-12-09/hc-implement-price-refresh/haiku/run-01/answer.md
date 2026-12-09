The refresh worker is in place and registered in `AddPrices`, but I haven't compiled or run the tests. Shell access was denied for this session, so `dotnet build` and `dotnet test` never ran. I checked the code by reading it against the project's references.

**Changes**

- **`src/Prices/PriceRefreshWorker.cs`** (new): a `BackgroundService` that refreshes once at startup, then on every `Supplier:RefreshInterval` tick using a `PeriodicTimer`. It calls the supplier client and passes the result to `IPriceStore.ReplaceAllAsync`. A failed refresh is logged and the previous list stays in place.
- **`src/Prices/SupplierPriceClient.cs`** (new): a typed `HttpClient` wrapper that calls `GET {BaseUrl}/prices` and deserializes the list into `SupplierPrice`.
- **`src/Prices/PricesServiceCollectionExtensions.cs`**: `AddPrices` now also registers the typed client through `AddHttpClient` and the worker through `AddHostedService`.

**Choices I made that you may want to change**

- **Typed `HttpClient` via `IHttpClientFactory`.** The README says the supplier fails over between regions via DNS. The factory's pooled connections rotate, so a long-lived process can follow a DNS change. A single static `HttpClient` would not.
- **Empty list treated as a failure.** If the supplier returns `[]`, the worker logs a warning and keeps the previous list. Replacing the store with an empty list would make every lookup fail. If an empty catalogue is ever legitimate, remove that check.
- **Config validation at host start.** `Supplier:BaseUrl` is required and `RefreshInterval` must be positive. Validation runs on host start, not during registration, so `TestHost` (which never starts the host) is unaffected.
- **Base URL joining.** The client appends `/prices` to the base URL instead of resolving it, so a base URL with a path prefix keeps that prefix.
- **Shutdown handling.** The catch filters on the host's stopping token, not on `OperationCanceledException`. An `HttpClient` timeout also throws `TaskCanceledException`, and that should be logged as a failed refresh, not treated as shutdown.

I did not add tests. The worker is hard to test without a fake supplier, and I couldn't run anything to check a new test. Nothing is committed.

**Next step:** run `dotnet build Prices.slnx --nologo` and `dotnet test Prices.slnx --nologo`. If you re-enable shell access, I can run them and fix any compile errors.
