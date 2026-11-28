# DI reference service (Phase 1 benchmark)

A deliberately flawed .NET 10 service used by the `dotnet-di-lifetimes`
scenarios. It is **not** a sample application to copy. Every defect is
intentional, and the tests encode the lifetime invariants the benchmark expects.

## Contents

```text
di-reference-service/
├── DiReferenceService.sln
├── src/DiReferenceService/
│   ├── Orders/              # order store, service, hosted outbox worker
│   └── Reporting/           # scoped reporting context and singleton cache
├── tests/DiReferenceService.Tests/
└── reference-fix.patch      # one correct fix, used only to prove the checks
```

## Seeded defects

| ID | Location | Defect | Detected by |
|---|---|---|---|
| B1 | `Reporting/ReportingServiceCollectionExtensions.cs` | `ReportCache` is a singleton that captures the scoped `ReportingDbContext` | `ReportingRegistrationTests.Reporting_registration_passes_scope_validation` |
| B2 | `Orders/OrderOutboxWorker.cs` | `OrderOutboxWorker` (a hosted-service singleton) captures the scoped `IOrderStore` through constructor injection | `OrderWorkerRegistrationTests.Order_processing_registration_passes_scope_validation` and `Hosted_worker_is_resolvable_without_capturing_scoped_services` |

B1 is used by the **dev** fix scenario. B2 is the **held-out** fix scenario.
Both are used by the review scenario.

## Requirements

- .NET SDK 10.0.x. The baseline was verified with **10.0.404**.
- No Docker, broker or database is required or used.
- Data is synthetic. There are no secrets or personal data.

## Commands

From this directory:

```bash
dotnet test DiReferenceService.sln --nologo
```

Expected against the committed fixture (verified 2026-11-12):

```text
Failed: 4, Passed: 2, Skipped: 0, Total: 6
```

The four failures are the seeded defects; the two passing tests are regression
guards for behavior that must survive a correct fix.

To confirm that a correct fix makes the suite green:

```bash
# In a disposable copy, never in the committed fixture:
cp -R . /tmp/di-reference-fixed && cd /tmp/di-reference-fixed
patch -p1 < reference-fix.patch
dotnet test DiReferenceService.sln --nologo
```

Expected with the reference fix (verified 2026-11-12):

```text
Passed! - Failed: 0, Passed: 6, Skipped: 0, Total: 6
```

The patch changes only `ReportCache` to scoped and makes `OrderOutboxWorker`
create a scope per iteration. It is a proof that the tests are satisfiable, not
the only acceptable answer; scenarios are scored on the invariants, not on
matching the patch.

## Why the app still starts without a database

`ReportingDbContext` and `InMemoryOrderStore` are synthetic scoped units of work.
They preserve the lifetime shape of a database context or connection without
adding infrastructure. Since scenario version 2 (2026-11-28), `InMemoryOrderStore`
is a scoped wrapper over a shared singleton `OrderDatabase`, so a correct
scope-per-iteration worker sees shared state instead of re-seeded data, and the
worker's poll interval comes from `OrderOutboxOptions` (default 30 s) so a hidden
check can run several iterations quickly. The benchmark is therefore deterministic and runs
offline after package restore.

## Deliberate limitations

- No EF Core, real database, message broker, container or fault proxy.
- No web integration test; the registration tests exercise the DI container
  directly.
- Scope validation is enabled explicitly in the tests. A production host may
  have it disabled by default, which is why the tests do not rely on the
  environment.
- The fixture is public. Do not treat it as a secret; held-out labeling means it
  was not used to tune the skill, not that it is hidden.
