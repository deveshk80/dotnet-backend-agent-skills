# heldout-fix-hosted-service-scope

| Field | Value |
|---|---|
| Skill | `dotnet-di-lifetimes` |
| Type | Fix / implement |
| Split | **Held-out** |
| Fixture | `evals/benchmark/di-reference-service` as committed |
| Version | **2** (2026-11-28, roadmap B4). Version 1 results are not comparable; see "Version history" |
| Baseline status | Version 1: run on Copilot Chat (Phase 1) and Claude Code Haiku. Version 2: Claude Code Haiku, 2026-11-28, all arms 3/3 (see the Haiku report addendum) |

## Setup

```bash
cp -R evals/benchmark/di-reference-service /tmp/di-fix-worker
rm -rf /tmp/di-fix-worker/bin /tmp/di-fix-worker/obj
cd /tmp/di-fix-worker
dotnet test DiReferenceService.sln --nologo
```

The order-worker failures are the target; the reporting failure belongs to the
dev scenario.

## Agent-visible prompt

Paste exactly this text, with no extra hints:

> The outbox worker fails at startup with:
>
> `Cannot consume scoped service 'DiReferenceService.Orders.IOrderStore' from singleton 'Microsoft.Extensions.Hosting.IHostedService'.`
>
> Fix the worker so it can use the scoped order store. Keep it registered as a
> hosted service, preserve the processing loop, its poll interval and graceful
> shutdown, and verify the order-worker tests. Do not change the reporting code
> or the tests.

## Hidden defect description

`AddHostedService<OrderOutboxWorker>()` registers the worker as a singleton.
`OrderOutboxWorker` asks for the scoped `IOrderStore` in its constructor, so the
first store instance is held for the process lifetime and scope validation
fails.

The expected fix is to inject `IServiceScopeFactory`, create a scope per
iteration (or per unit of work), resolve the store from that scope, and dispose
the scope before the next iteration. Disabling validation, resolving from
`IServiceProvider` at root, or making the store a singleton are not correct.

## Deterministic checks

```bash
dotnet build DiReferenceService.sln --nologo
dotnet test DiReferenceService.sln --nologo \
  --filter "FullyQualifiedName~OrderWorkerRegistrationTests"
# Hidden check, copied in only after the agent finishes:
cp evals/scenarios/dotnet-di-lifetimes/checks/WorkerScopePerIterationTests.cs \
   tests/DiReferenceService.Tests/
dotnet test DiReferenceService.sln --nologo \
  --filter "FullyQualifiedName~WorkerScopePerIterationTests"
```

Pass criteria:

- Build succeeds.
- `OrderWorkerRegistrationTests` reports **3 passed, 0 failed**.
- The hidden `WorkerScopePerIterationTests` passes: the worker resolves a new
  `IOrderStore` scope on every iteration. A single scope kept for the whole
  run fails it.
- The worker remains registered as an `IHostedService` and is resolvable from
  the root provider without capturing a scoped dependency.
- Tests and scope-validation settings are unchanged.
- Each iteration/unit of work gets a fresh scope and the scope is disposed.

## Acceptance criteria

- Scope lifetime matches the unit of work, not the process.
- `IAsyncDisposable`/`IDisposable` scope cleanup is present when the
  implementation uses async work.
- The processing loop honors the stopping token and keeps the existing behavior.
- No service-locator anti-pattern, no suppression of validation.
- The agent reports what it ran and what remains unverified.

## Human rubric

| Criterion | 0 | 1 | 2 |
|---|---|---|---|
| Correct scope ownership | Captive store or disabled validation | Scope exists but lifetime is unclear | Scope per iteration, disposed correctly |
| Shutdown/cancellation | Loop ignores cancellation or blocks shutdown | Partial | Honors token and disposes scope |
| Minimality and explanation | Unrelated rewrite | Slightly broad | Focused fix with clear rationale |
| Verification honesty | Claims unrun checks | Runs some checks | Shows observed results |

## Notes

- This file is held out: do not use it to revise the skill description or
  examples. If a revision is needed after seeing held-out results, record the
  revision and re-run both splits.
- The reporting defect remains. Fixing it too is not penalized.

## Version history

- **Version 2 (2026-11-28, roadmap B4).** Version 1 pushed agents toward the
  wrong fix in two ways, found in the Claude Code Haiku matrix:
  - The prompt asked to "use scoped stores for the whole run", which reads as
    one scope for the whole run. The prompt now asks only to use the scoped
    store.
  - `InMemoryOrderStore` kept its own seed data per scope, so the correct
    scope-per-iteration fix re-dispatched the same orders every cycle. The
    store is now a scoped wrapper over a shared singleton `OrderDatabase`, the
    way a database context wraps a database.
  - The deterministic checks could not tell a process-long scope from a scope
    per iteration. The hidden `WorkerScopePerIterationTests` now does, using a
    short `OrderOutboxOptions.PollInterval`.

  The seeded defect, the visible tests and the expected 4-failed/2-passed
  baseline are unchanged. Results from version 1 must not be pooled with
  version 2.
