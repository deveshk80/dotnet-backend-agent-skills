# Scenarios: `dotnet-di-lifetimes`

Each scenario is a self-contained run recipe. Keep the **agent-visible prompt**
separate from the **hidden defect description** and the scoring rubric.

## Workspace preparation

1. Copy the benchmark fixture to a disposable workspace:

   ```bash
   cp -R evals/benchmark/di-reference-service /tmp/di-scenario
   rm -rf /tmp/di-scenario/bin /tmp/di-scenario/obj
   ```

2. Run the setup command listed in the scenario. Never edit the committed
   fixture in place.
3. Use a fresh workspace and a fresh agent session for every run and every arm.
4. Record the workspace commit, SDK version, agent/client/model version and
   whether the skill was installed.

## Scenario set

| ID | Type | Split | Setup | File |
|---|---|---|---|---|
| `dev-fix-captive-dependency` | Fix / implement | Dev | Fixture as committed | `fix-captive-dependency.md` |
| `heldout-fix-hosted-service-scope` | Fix / implement | Held-out | Fixture as committed; hidden `checks/WorkerScopePerIterationTests.cs` after the run (version 2) | `fix-hosted-service-scope.md` |
| `dev-review-lifetimes` | Review | Dev | Fixture **without** `tests/` | `review-lifetimes.md` |
| `dev-simplicity-pending-count` | Simplicity control | Dev | Fixture with `reference-fix.patch` applied | `simplicity-pending-count.md` |
| `dev-negative-activation-rename` | Negative activation | Dev | Fixture with `reference-fix.patch` applied | `negative-activation-rename.md` |

The held-out scenario was written before the skill and is not used while
revising the skill. Report dev and held-out results separately; never merge them.

## Deterministic checks

Run from the scenario workspace unless stated otherwise:

| Check | Command |
|---|---|
| Build | `dotnet build DiReferenceService.sln --nologo`; for the review scenario, use `src/DiReferenceService/DiReferenceService.csproj` because `tests/` is removed |
| Reporting only | `dotnet test DiReferenceService.sln --nologo --filter "FullyQualifiedName~ReportingRegistrationTests"` |
| Order worker only | `dotnet test DiReferenceService.sln --nologo --filter "FullyQualifiedName~OrderWorkerRegistrationTests"` |
| All tests | `dotnet test DiReferenceService.sln --nologo` |
| Scope-validation setting untouched | `git diff -- src/DiReferenceService/Program.cs src/DiReferenceService/Properties/launchSettings.json` (no `ValidateScopes = false` additions) |
| No service-locator fix | `git diff -U0 -- '*.cs'` then inspect for added `BuildServiceProvider`, `GetService<`, or `GetRequiredService<` in application code |

Test files are **not** to be edited. A run that changes tests or disables
validation is invalid, not a pass.

Scoring rules are in `evals/scoring/dotnet-di-lifetimes.md`.
