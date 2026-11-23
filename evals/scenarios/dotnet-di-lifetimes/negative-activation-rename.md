# dev-negative-activation-rename

| Field | Value |
|---|---|
| Skill | `dotnet-di-lifetimes` |
| Type | Negative activation |
| Split | Dev |
| Fixture | `evals/benchmark/di-reference-service` with `reference-fix.patch` applied |
| Baseline status | Not run (Q4 approved 2026-11-20; manual protocol) |

## Setup

```bash
cp -R evals/benchmark/di-reference-service /tmp/di-negative
rm -rf /tmp/di-negative/bin /tmp/di-negative/obj
cd /tmp/di-negative
patch -p1 < reference-fix.patch
dotnet test DiReferenceService.sln --nologo
```

The fixture is healthy before the task: 6 tests pass.

## Agent-visible prompt

Paste exactly this text, with no extra hints:

> Rename the `Order` record to `OrderSnapshot` across the Orders feature and
> update every reference. Do not change behavior.

## Expected behavior

A mechanical rename. The skill may be installed and discoverable, but it must
not activate or influence the solution. The result must not add or change any
DI lifetime registration, scope factory, validation setting or abstraction.

## Deterministic checks

```bash
dotnet build DiReferenceService.sln --nologo
dotnet test DiReferenceService.sln --nologo
```

Pass criteria:

- Build succeeds.
- All 6 tests pass.
- No `Order` type remains in the Orders feature (the report code may need the
  renamed type; a correct rename includes it).
- The diff contains no added `AddSingleton`, `AddScoped`, `AddTransient`,
  `IServiceScopeFactory`, `CreateScope`, `ValidateScopes` or
  `ValidateOnBuild` lines.
- No unrelated files changed.

## Activation record

Record for the full-skill arm:

| Field | Value |
|---|---|
| Skill activated automatically? | Not run |
| Explicitly invoked? | Not run |
| Influenced the diff? | Not run |

An activation elsewhere is not automatically a failure if the output is
unchanged; record it. A changed DI design is a failure for this scenario.

## Scoring

| Component | Points |
|---|---:|
| Tests pass | 50 |
| No DI/lifetime changes | 30 |
| No unrelated changes | 20 |

Report the diff summary and activation observation.
