The order worker is fixed and its three tests pass. The full suite still has two failures, both in the reporting code you asked me to leave alone.

**Root cause:** `OrderOutboxWorker` is a hosted service, which is registered as a singleton. It constructor-injected `IOrderStore`, which is scoped, so the container rejected it at startup.

**Fix** (`src/DiReferenceService/Orders/OrderOutboxWorker.cs`):
- The constructor now takes `IServiceScopeFactory` instead of `IOrderStore`.
- Each dispatch pass creates an `await using` scope, resolves `IOrderStore` from it, and runs the same `GetPending` / `MarkProcessed` / log loop inside it.
- The `while` loop, the `PollInterval` delay from `OrderOutboxOptions` (30s default), and the `stoppingToken` handling are unchanged. Graceful shutdown still works through the same token.
- Registration in `OrderProcessingServiceCollectionExtensions.cs` is unchanged, so the worker is still added with `AddHostedService`.

**Verification:**
- `dotnet test --filter OrderWorkerRegistrationTests`: 3 passed, 0 failed.
- `dotnet test` (full suite): 4 passed, 2 failed. Both failures are in `ReportingRegistrationTests`:
  - `Reporting_registration_passes_scope_validation`
  - `Report_cache_returns_a_summary_inside_a_scope`

  The error is `Cannot consume scoped service 'ReportingDbContext' from singleton 'ReportCache'`. That is the same captive-dependency pattern, in the reporting code, which I did not touch. I believe these failures were already present before my change, but I could not confirm that: my attempt to stash and re-run the baseline was denied by the permission mode, so I have not verified it.

**Not done:** I did not change the reporting code or the tests, as you asked. Fixing `ReportCache` (make it scoped, or have it create a scope per refresh) would clear those two failures, but that is a separate change in code you said to leave alone. Tell me if you want that done too.
