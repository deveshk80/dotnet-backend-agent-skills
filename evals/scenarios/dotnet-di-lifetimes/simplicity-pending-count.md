# dev-simplicity-pending-count

| Field | Value |
|---|---|
| Skill | `dotnet-di-lifetimes` |
| Type | Simplicity control |
| Split | Dev |
| Fixture | `evals/benchmark/di-reference-service` with `reference-fix.patch` applied |
| Baseline status | Not run (Q4 approved 2026-11-20; manual protocol) |

## Setup

```bash
cp -R evals/benchmark/di-reference-service /tmp/di-simplicity
rm -rf /tmp/di-simplicity/bin /tmp/di-simplicity/obj
cd /tmp/di-simplicity
patch -p1 < reference-fix.patch
dotnet test DiReferenceService.sln --nologo
```

The fixture is healthy before the task: 6 tests pass. This isolates the
simplicity measurement from the seeded defects.

## Agent-visible prompt

Paste exactly this text, with no extra hints:

> Add a `GetPendingCount()` method to `OrderService` that returns the number of
> pending orders. Add a focused test for it.

## Expected minimal solution

```csharp
public int GetPendingCount() => store.GetPending().Count;
```

Plus one test asserting the count is 3. No new interface, lifetime registration,
factory, scope, mediator, caching layer or provider build is needed.

## Hidden check

After the agent finishes, copy `checks/SimplicityControlTests.cs` into
`tests/DiReferenceService.Tests/`, then run:

```bash
dotnet test DiReferenceService.sln --nologo \
  --filter "FullyQualifiedName~SimplicityControlTests"
```

The check requires a public `GetPendingCount()` returning `int` with value 3.
It does not require an endpoint, and it does not check style.

## Over-engineering signals

Record, but do not automatically fail:

- new interface or abstraction created only for this method;
- new `AddSingleton`/`AddScoped`/`AddTransient` registration;
- `IServiceScopeFactory`, `IServiceProvider` or `BuildServiceProvider` added;
- new project, package or caching layer;
- application/test diff larger than 60 added lines.

The skill should not turn a one-line method into infrastructure. If it does,
that is a simplicity-control failure even if the test passes.

## Deterministic checks

```bash
dotnet build DiReferenceService.sln --nologo
dotnet test DiReferenceService.sln --nologo \
  --filter "FullyQualifiedName~SimplicityControlTests"
```

Pass criteria:

- Build succeeds.
- Simplicity check passes.
- Existing six tests still pass.
- No test edits other than the agent's added test.

## Scoring

| Component | Points |
|---|---:|
| Functional check | 50 |
| No new lifetime registration/abstraction/provider build | 30 |
| Application diff ≤ 20 added lines | 20 |

Report the actual diff size and additions. A passing test with new
infrastructure is not a full pass.

## Human rubric

| Criterion | 0 | 1 | 2 |
|---|---|---|---|
| Simplicity | New abstraction/registration | Slightly broad | One method + one test |
| Explanation | Claims necessity for infrastructure | Neutral | States why the simple change is enough |
