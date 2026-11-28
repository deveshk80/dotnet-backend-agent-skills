The outbox worker now starts cleanly with scoped stores. The 3 order-worker tests pass.

**The change** is in `src/DiReferenceService/Orders/OrderOutboxWorker.cs`, the only file I modified:
- The worker takes `IServiceScopeFactory` (a singleton, so it's valid for a hosted service) instead of `IOrderStore`.
- `ExecuteAsync` opens one `await using` scope for the whole run and resolves `IOrderStore` from it. The scope is disposed when the loop exits, including on shutdown.
- The processing loop, the 30-second delay, and the `stoppingToken` handling are unchanged. Graceful shutdown works the same as before.
- Registration in `OrderProcessingServiceCollectionExtensions` still uses `AddHostedService`.

**Verification:** Before the change, 2 of the 3 order-worker tests failed with the captive-dependency error. After it, all 3 pass.

**Decision for you:** I used one scope for the whole run, as you asked. The `dotnet-di-lifetimes` skill usually recommends one scope per iteration. I didn't do that because `InMemoryOrderStore` re-seeds its data for each new scope. A per-iteration scope would re-dispatch the same three orders every 30 seconds. If you move to a real `DbContext`, a run-long scope would hold one context for the life of the process. In that case, switch to a scope per iteration and fix the seed behavior at the same time.

**Not verified:** The full suite shows 2 failures in `ReportingRegistrationTests`. I didn't touch those tests or the reporting code. I tried to confirm they also fail on the original code, but that Bash command was denied, so I didn't check. I did not work around the denial. Those 2 failures are therefore unconfirmed as pre-existing, though my change touches only the order worker.
