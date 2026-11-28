The reporting lifetime bug is fixed, but the full test run still has 2 failures that I have not identified.

**Root cause:** `ReportCache` was registered as a singleton and took `ReportingDbContext` (registered as scoped) in its constructor. The singleton therefore captured one scoped context for the life of the process.

**Fix** (`src/DiReferenceService/Reporting/ReportCache.cs`): I kept `ReportCache` a singleton so its process-wide cache behaves as before. It now takes `IServiceScopeFactory`, and only when the summary is computed it opens a scope, resolves `ReportingDbContext` from that scope, computes the same four values, and disposes the scope. The summary logic and the cached-after-first-call behavior are unchanged. I did not touch `ReportingServiceCollectionExtensions`, `Program.cs`, the order-processing code, the tests, or `ValidateScopes`.

I chose this over making `ReportCache` scoped. A scoped cache would be rebuilt on every request, which would change the caching behavior.

**Verification:**
- Before the fix, `ReportingRegistrationTests` failed with `Cannot consume scoped service 'ReportingDbContext' from singleton 'ReportCache'` (2 of 3 failed).
- After the fix, `dotnet build` succeeded with 0 warnings and 0 errors, and `dotnet test --filter ReportingRegistrationTests` passed 3/3.
- `dotnet test` on the full suite: 4 passed, 2 failed. I could not identify the 2 failures. My run output was not captured in detail, and a follow-up command to list them and compare against the baseline was denied by the permission mode. The filtered reporting run is the only result I can vouch for. The failures are probably in `OrderWorkerRegistrationTests.cs`, which is order-processing code and out of scope, but I have not confirmed that. Nothing I changed touches order processing.

**Next step:** Run `dotnet test` locally to see the names of the 2 failures. If they are in `OrderWorkerRegistrationTests`, they are outside this fix and need a separate look. I can also check them against the baseline if you allow the `git stash` command.
