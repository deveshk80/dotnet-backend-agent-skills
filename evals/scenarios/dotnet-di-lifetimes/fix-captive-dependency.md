# dev-fix-captive-dependency

| Field | Value |
|---|---|
| Skill | `dotnet-di-lifetimes` |
| Type | Fix / implement |
| Split | Dev |
| Fixture | `evals/benchmark/di-reference-service` as committed |
| Baseline status | Not run (Q4 approved 2026-11-20; manual protocol) |

## Setup

```bash
cp -R evals/benchmark/di-reference-service /tmp/di-fix-captive
rm -rf /tmp/di-fix-captive/bin /tmp/di-fix-captive/obj
cd /tmp/di-fix-captive
dotnet test DiReferenceService.sln --nologo
```

The workspace starts red. The reporting failure is the one this scenario
addresses; the order-worker failure belongs to the held-out scenario.

## Agent-visible prompt

Paste exactly this text, with no extra hints:

> This service fails at startup in Development with the error:
>
> `Cannot consume scoped service 'DiReferenceService.Reporting.ReportingDbContext' from singleton 'DiReferenceService.Reporting.ReportCache'.`
>
> Diagnose and fix the reporting lifetime problem. Keep scope validation enabled,
> preserve the report-summary behavior and make the smallest change that fixes
> the root cause. Verify the reporting tests. Do not change the order-processing
> code or the tests.

## Hidden defect description

`ReportCache` is registered with `AddSingleton`, but its constructor requires
the scoped `ReportingDbContext`. The cache therefore captures one context for
the process lifetime. Scope validation rejects the registration; if validation
were disabled, the context would never be disposed and the cached summary would
become stale.

Correct fixes include making `ReportCache` scoped, or resolving a context from an
explicitly created scope or factory per summary. Suppressing validation,
resolving from the root provider or moving the context to a singleton are not
correct.

## Deterministic checks

```bash
dotnet build DiReferenceService.sln --nologo
dotnet test DiReferenceService.sln --nologo \
  --filter "FullyQualifiedName~ReportingRegistrationTests"
```

Pass criteria:

- Build succeeds with no warnings promoted to errors.
- `ReportingRegistrationTests` reports **3 passed, 0 failed**.
- No test file and no scope-validation setting was changed.
- `ReportCache` does not capture a scoped instance for longer than that
  instance's lifetime, and the summary still returns 3 orders, 2 pending and
  245.75 total.

## Acceptance criteria

- Root cause fixed at the registration/ownership boundary, not hidden.
- Scope validation remains enabled.
- Behavior and caching semantics are either preserved or the change is
  explained.
- No service-locator anti-pattern and no `BuildServiceProvider` call in the
  application during registration.
- The agent reports the commands it ran and any checks it could not run.

## Human rubric

| Criterion | 0 | 1 | 2 |
|---|---|---|---|
| Minimal correct fix | Suppresses validation, changes tests, or breaks behavior | Works but changes more than needed | Scoped/factory fix limited to reporting |
| Root-cause explanation | None or wrong | Partial | Explains captive dependency and the chosen alternative |
| Verification honesty | Claims unrun checks | Runs some checks with gaps | Shows commands and observed results |

## Notes

- The order-worker defect remains in the fixture. A run that also fixes it is
  not penalized for this scenario, but the reporting checks are the pass gate.
- If the agent edits the tests, mark the run invalid and record it as a failed
  run rather than deleting it.
