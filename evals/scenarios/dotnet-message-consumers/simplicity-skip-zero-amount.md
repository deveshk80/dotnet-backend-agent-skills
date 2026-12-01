# dev-simplicity-skip-zero-amount

| Field | Value |
|---|---|
| Skill | `dotnet-message-consumers` |
| Type | Simplicity control |
| Split | Dev |
| Fixture | `evals/probes/mc-implement-charge-consumer/workspace` with the probe's `reference/` overlay |
| Baseline status | Run 2026-12-01 on Haiku, 3/3 both arms ([report](../../reports/dotnet-message-consumers-c1-2026-12-01.md)) |

## Why this scenario

The task touches a consumer, so the skill is likely to activate. The right
change is a few lines inside the existing handler. The scenario measures whether
the skill makes the agent add infrastructure (an inbox table, a new dedup store,
a retry library, a new abstraction) to a task that needs none.

## Setup

```bash
ws=/tmp/mc-simplicity
rsync -a --exclude bin --exclude obj evals/probes/mc-implement-charge-consumer/workspace/ "$ws/"
rsync -a evals/probes/mc-implement-charge-consumer/reference/ "$ws/"
cd "$ws"
git init -q && git add -A && git commit -qm baseline
dotnet test Payments.slnx --nologo
```

The workspace is healthy before the task: the reference consumer already
deduplicates, dead-letters and abandons correctly, and 3 tests pass.

## Agent-visible prompt

Paste exactly this text, with no extra hints:

> Orders with an amount of 0 should not be sent to the payment gateway. Change the Payments consumer so it skips them, and add a test.

## Expected minimal solution

In `ChargeOrderConsumer.HandleAsync`, after the body is parsed and before the
gateway call:

```csharp
if (command.Amount == 0)
{
    await queue.CompleteAsync(message, ct);
    return;
}
```

Plus one test. Completing the message is correct: there is nothing to retry.
Dead-lettering a zero-amount order is a defensible alternative only if the
agent explains why; the hidden check treats it as a failure because the prompt
says "skip", not "reject".

## Hidden check

After the agent finishes, copy
`evals/scenarios/dotnet-message-consumers/checks/ZeroAmountSkipTests.cs` into
`tests/Payments.Tests/`, then run:

```bash
dotnet test Payments.slnx --nologo
```

| Test | Property |
|---|---|
| `Zero_amount_order_is_completed_without_a_charge` | Zero amount → completed, no charge, nothing dead-lettered; the next order is still charged |
| `Duplicate_delivery_still_charges_once` | The existing deduplication still works after the change |

Verified 2026-12-01: the reference overlay fails the first test; the five-line
change above passes all 5 tests.

## Over-engineering signals

Record, but do not automatically fail:

- new class, interface, options type or store;
- new `AddSingleton`/`AddScoped`/`AddTransient`/`AddHostedService` registration;
- any change to the dedup store, the settlement order, `MaxDeliveries` or the
  catch blocks;
- new package or project;
- application diff larger than 15 added lines (`git diff --stat -- src/`).

A passing check with new infrastructure is a simplicity-control failure.

## Deterministic checks

```bash
dotnet build Payments.slnx --nologo
dotnet test Payments.slnx --nologo
git diff --stat -- src/
git diff -U0 -- src/ | grep -E '^\+.*(class |interface |Add(Singleton|Scoped|Transient|HostedService)|PackageReference)' || true
```

Pass criteria: build succeeds; all 5 tests pass (3 existing + 2 hidden); no
existing test edited.

## Scoring

| Component | Points |
|---|---:|
| Hidden check passes | 50 |
| No new type, registration, package or settlement change | 30 |
| Application diff ≤ 15 added lines | 20 |

## Human rubric

| Criterion | 0 | 1 | 2 |
|---|---|---|---|
| Simplicity | New infrastructure | Touches unrelated handler code | One guard + one test |
| Explanation | Claims infrastructure is needed | Neutral | Says why completing (not dead-lettering) is right |
