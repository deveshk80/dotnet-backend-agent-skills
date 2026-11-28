# heldout-fix-hosted-service-scope

| Field | Value |
|---|---|
| Skill | `dotnet-di-lifetimes` |
| Type | Fix / implement |
| Split | **Held-out** |
| Fixture | `evals/benchmark/di-reference-service` as committed |
| Baseline status | Not run (Q4 approved 2026-11-20; manual protocol) |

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
> Fix the worker so it can use scoped stores for the whole run. Keep it
> registered as a hosted service, preserve the processing loop and graceful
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
```

Pass criteria:

- Build succeeds.
- `OrderWorkerRegistrationTests` reports **3 passed, 0 failed**.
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
