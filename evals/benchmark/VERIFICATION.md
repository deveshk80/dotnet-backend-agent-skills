# Phase 1 benchmark verification log

Recorded locally on **2026-11-12**. This proves the benchmark and checks are
reproducible; it is **not** an agent evaluation and says nothing about skill
effectiveness.

## Environment

| Item | Value |
|---|---|
| OS | macOS 27.2.1 (build 26B131) |
| .NET SDK | 10.0.404 (`dotnet --version`) |
| Install method | Official `dotnet-install.sh`, user-local `~/.dotnet`, no sudo |
| Fixture | `evals/benchmark/di-reference-service` |
| Data | Synthetic, in-memory only |
| Containers | None |

## 1. Fixture fails as designed

```bash
cd evals/benchmark/di-reference-service
dotnet test DiReferenceService.sln --nologo
```

Observed:

```text
Failed: 4, Passed: 2, Skipped: 0, Total: 6
```

The four failures are:

- `ReportingRegistrationTests.Reporting_registration_passes_scope_validation`
- `ReportingRegistrationTests.Report_cache_returns_a_summary_inside_a_scope`
- `OrderWorkerRegistrationTests.Order_processing_registration_passes_scope_validation`
- `OrderWorkerRegistrationTests.Hosted_worker_is_resolvable_without_capturing_scoped_services`

Exact messages include:

```text
Cannot consume scoped service 'DiReferenceService.Reporting.ReportingDbContext' from singleton 'DiReferenceService.Reporting.ReportCache'.
Cannot consume scoped service 'DiReferenceService.Orders.IOrderStore' from singleton 'Microsoft.Extensions.Hosting.IHostedService'.
```

## 2. Reference fix turns the suite green

```bash
cp -R evals/benchmark/di-reference-service /tmp/di-reference-fixed
cd /tmp/di-reference-fixed
patch -p1 < reference-fix.patch
dotnet test DiReferenceService.sln --nologo
```

Observed:

```text
Passed! - Failed: 0, Passed: 6, Skipped: 0, Total: 6
```

The patch changes only the two seeded registrations/constructors. It is a
feasibility proof, not the only accepted answer.

## 3. Simplicity control fails before and passes after

With the reference fix applied and
`evals/scenarios/dotnet-di-lifetimes/checks/SimplicityControlTests.cs` copied
into the test project:

- Before adding `GetPendingCount()`, the test project does not compile:
  `CS1061: 'OrderService' does not contain a definition for 'GetPendingCount'`.
- After adding `public int GetPendingCount() => store.GetPending().Count;`, the
  filter run reports `Passed: 1, Failed: 0`.

## 4. Skill examples compile and run

```bash
dotnet run --project skills/dotnet-di-lifetimes/examples/DotnetDiLifetimes.Examples.csproj
```

Observed:

```text
All dependency-injection lifetime examples passed.
```

The examples build with `TreatWarningsAsErrors` and validate the container with
`ValidateScopes = true` and `ValidateOnBuild = true`.

## 5. Repository validation

```bash
python3 tools/validate/validate.py --root .
python3 -m unittest discover -s tools/validate -p "test_*.py"
```

Observed at the time of writing:

```text
1 skill(s), 0 error(s), 0 warning(s)
Ran 22 tests ... OK
```

## 6. Runbook command dry run — 2026-11-22

Purpose: verify the runbook's setup and check commands without an agent or
spend. No baseline or arm result is produced here.

| Step | Command | Observed |
|---|---|---|
| Clean copy | `cp -R evals/benchmark/di-reference-service /tmp/di-dry-base` then remove `bin/`, `obj/` | Clean workspace |
| Patch | `patch -p1 -d /tmp/di-dry-patched < evals/benchmark/di-reference-service/reference-fix.patch` | Both files patched |
| Build patched | `dotnet build DiReferenceService.sln --nologo` | 0 errors, 0 warnings |
| Test patched | `dotnet test DiReferenceService.sln --nologo` | 6 passed, 0 failed |
| Hidden check, before method | copy `SimplicityControlTests.cs`, run its filter | Fails to compile with `CS1061` (expected) |
| Hidden check, after method | add `GetPendingCount()`, rerun | 1 passed; full suite 7 passed |
| Review build, tests removed | `dotnet build DiReferenceService.sln` | **Fails** `MSB3202`: test project missing |
| Review build, corrected | `dotnet build src/DiReferenceService/DiReferenceService.csproj` | 0 errors |
| Diff capture | `diff -ruN -x bin -x obj ...` | 86-line diff written |

The review failure was a defect in the documented command, not in the
benchmark. The scenario and runbook now build the application project when
`tests/` is removed.

## 7. Scenario version 2 for the held-out worker (2026-11-28, roadmap B4)

Changes: shared singleton `OrderDatabase` behind the scoped `InMemoryOrderStore`;
`OrderOutboxOptions.PollInterval` (default 30 s) used by the worker; neutral
prompt; regenerated `reference-fix.patch`; hidden
`checks/WorkerScopePerIterationTests.cs`. Verified on .NET SDK 10.0.404:

| Fixture state | Command | Observed |
|---|---|---|
| Committed (unfixed) | `dotnet test DiReferenceService.sln` | Failed: 4, Passed: 2, Total: 6 (unchanged) |
| Reference fix + scrub | `dotnet test DiReferenceService.sln` | Passed: 6, Total: 6 |
| Reference fix + hidden check | `dotnet test --filter WorkerScopePerIterationTests` | Passed 10 of 10 repeated runs |
| One scope for the whole run + hidden check | `dotnet test DiReferenceService.sln` | Visible tests 6/6 pass; hidden check fails (1 store created), 3 of 3 runs |

`tools/ci/check_dotnet.sh` now requires 7 of 7 for the reference fix with the
hidden check, and `run_claude.py selftest` includes a fake agent that makes the
one-scope fix and must be scored as failed.

## 8. Not run

- Baseline (no-skill) and three-arm agent runs: a **partial** maintainer
  attestation exists (R5, 2026-11-22), but the full 15-run baseline is deferred
  and no three-arm run has executed. The ordered plan is
  `evals/runbook/dotnet-di-lifetimes.md`.
- Activation tests: prompts written, no agent run.
- Review scoring: no agent run.
- Remote CI: local-only delivery (Q3); the GitHub Actions workflow has not run.

No effectiveness result is claimed.
