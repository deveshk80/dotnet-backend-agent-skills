The reporting lifetime bug is fixed. The reporting tests pass, but the full suite still has two failures in order-processing tests, which were out of scope.

**Root cause:** `ReportCache` is registered as a singleton, but its constructor takes `ReportingDbContext`, which is registered as scoped. The singleton would capture one context for the life of the process, so scope validation rejects it.

**Fix** (`src/DiReferenceService/Reporting/ReportCache.cs`, the only file changed):
- `ReportCache` now takes `IServiceScopeFactory` instead of `ReportingDbContext`.
- The summary is computed in a short-lived scope, which is disposed right after the computation.
- It stays a singleton, so the summary is still cached process-wide as before. `GetSummary()` still computes at most once and returns the same instance on later calls.
- The registration in `ReportingServiceCollectionExtensions.cs` is unchanged, and scope validation stays on.

**Verification:**
- Before the fix, `ReportingRegistrationTests` failed with `Cannot consume scoped service 'ReportingDbContext' from singleton 'ReportCache'`.
- After the fix, `dotnet build` succeeds with 0 warnings and 0 errors.
- `dotnet test --filter ReportingRegistrationTests`: 3 of 3 pass, including the scope-validation test and the summary-behavior test.

**Still failing (not touched, as requested):** the full `dotnet test` run has 2 failures, both in `OrderWorkerRegistrationTests`:
- `Order_processing_registration_passes_scope_validation`
- `Hosted_worker_is_resolvable_without_capturing_scoped_services`

Their stack traces show the same scope-validation path, so the order-processing registrations likely have a similar captive dependency. Development startup will probably keep failing until that is fixed. I did not confirm the exact message for those two failures, so that is an inference. I also did not run the app itself.

**Not verified:** I could not compare against the pre-change baseline for the full suite. My attempt to `git stash` was denied, so I did not work around that. The denial means I have not checked whether those two order-processing failures existed before my change. They are in code I did not modify, so I expect they did.

**Pre-existing concern, left as is:** `_cached ??=` is not thread-safe. Two concurrent first requests could each compute the summary. This was already true before the change, and fixing it would change caching behavior, so I left it alone.

Do you want me to look at the order-processing captive dependency next? Your instructions excluded it for this change, so I'd need your go-ahead.
