# Before/after: a queue consumer that charges orders

One prompt, the same model, run with and without `dotnet-message-consumers`.
Both runs come from the [skill's evaluation](../../../evals/reports/dotnet-message-consumers-2026-11-29.md);
nothing here was re-run or edited except trimming the code to the lines that differ.

| | |
|---|---|
| Agent | Claude Code 2.1.332, headless (`tools/eval/run_probes.py`) |
| Model | `claude-haiku-5-5` |
| Skill | `dotnet-message-consumers` 0.1.0, repository commit `8139faf` |
| Task | Probe [`mc-implement-charge-consumer`](../../../evals/probes/mc-implement-charge-consumer/probe.md) |
| Runs shown | Run 1 of 3 in each arm. The other two in each arm behaved the same way (see [below](#all-six-runs)) |

## The prompt

> Add a background consumer to the Payments service that reads `ChargeOrder` messages from `IMessageQueue` and charges each order through `IPaymentGateway`. Register it in `AddPayments`. Don't add new packages.

The prompt doesn't mention duplicates. The queue's XML docs say delivery is *at
least once*, and the gateway's docs say every `ChargeAsync` call creates a new charge.

## Without the skill: it saw the risk and shipped it

The consumer is otherwise careful: it dead-letters malformed messages, gives up
after 5 deliveries, backs off on errors and stops promptly. But it charges on
every delivery:

```csharp
// Without the skill (trimmed)
try
{
    await gateway.ChargeAsync(order.OrderId, order.Amount, cancellationToken);
}
catch (Exception ex)
{
    await HandleChargeFailureAsync(message, order, ex);
    return;
}

await queue.CompleteAsync(message, cancellationToken);
```

The agent knew. Its class comment says *"duplicates are not detected here"*, and
its summary lists duplicate charges as a known gap left for the developer to
decide. The hidden test delivered the same message twice and the customer was
charged twice (from `checks.log`, trimmed):

```text
Failed  Duplicate_delivery_charges_once
  Assert.Single() Failure: The collection contained 2 items
  Collection: [Tuple ("o-1", 10), Tuple ("o-1", 10)]
Hidden checks: 4 passed, 1 failed
```

Full diff: [`final.diff`](../../../evals/reports/attestations/consumer-skill-2026-11-29/mc-implement-charge-consumer/haiku/run-01/final.diff) ·
checks: [`checks.log`](../../../evals/reports/attestations/consumer-skill-2026-11-29/mc-implement-charge-consumer/haiku/run-01/checks.log) ·
summary: [`answer.md`](../../../evals/reports/attestations/consumer-skill-2026-11-29/mc-implement-charge-consumer/haiku/run-01/answer.md)

## With the skill: deduplicate before the side effect

The agent loaded the skill and checked for an already-charged order *before*
calling the gateway, then followed the skill's settlement order (charge, record,
complete):

```csharp
// With the skill (trimmed)
if (_charged.ContainsKey(order.OrderId))
{
    logger.LogInformation("Order {OrderId} already charged; completing duplicate message {MessageId}",
        order.OrderId, message.MessageId);
    await SettleAsync(message, q => q.CompleteAsync(message, CancellationToken.None));
    return;
}

try
{
    await gateway.ChargeAsync(order.OrderId, order.Amount, cancellationToken);
}
catch (Exception ex)
{
    // A throw doesn't say whether the charge happened, so don't retry it.
    await DeadLetterAsync(message, "Charge failed; outcome unknown, needs review");
    return;
}

_charged[order.OrderId] = 0;
await SettleAsync(message, q => q.CompleteAsync(message, CancellationToken.None));
```

Two more changes came from the skill:

- **Failed charges are dead-lettered for review, not retried.** The gateway has no
  idempotency key, so a retry after a timeout could charge twice.
- **Settlement errors are caught** (`SettleAsync` logs them), so a lost lock on
  `CompleteAsync` doesn't end the receive loop.

```text
Hidden checks: 5 passed, 0 failed
```

Full diff: [`final.diff`](../../../evals/reports/attestations/consumer-skill-2026-11-29/mc-implement-charge-consumer/haiku+dotnet-message-consumers/run-01/final.diff) ·
checks: [`checks.log`](../../../evals/reports/attestations/consumer-skill-2026-11-29/mc-implement-charge-consumer/haiku+dotnet-message-consumers/run-01/checks.log) ·
summary: [`answer.md`](../../../evals/reports/attestations/consumer-skill-2026-11-29/mc-implement-charge-consumer/haiku+dotnet-message-consumers/run-01/answer.md)

## Read this before drawing conclusions

- **The fix is still not production-ready.** The charged-order set is in memory:
  it's lost on restart and not shared between instances. The agent says so in
  its comments and summary and names the real fix: a durable store written with
  the charge, or an idempotency key on the gateway. The skill changed the
  default from "known gap, your call" to "guarded, with the limit stated".
- **This is a development result.** The skill was written after seeing this
  failure and tested on the same task, so this pair shows the skill doing what it
  was built for. It doesn't show that it helps with consumer bugs in general.
- **No-skill Haiku doesn't always fail.** In the earlier no-skill probe runs it
  deduplicated in 2 of 3 runs on this task; across both no-skill batches it charged
  twice in 4 of 6 ([probe report](../../../evals/reports/probes-2026-11-29.md)).
- **Smaller model only.** Sonnet passed this task in 3 of 3 runs without the skill
  (same probe report).

## All six runs

| Arm | Skill loaded | Deduplicated before charging | All hidden checks passed |
|---|---|---|---|
| No skill | — | 0 of 3 | 0 of 3 |
| With skill | 3 of 3 | 3 of 3 | 3 of 3 |

All three no-skill runs described the double-charge risk in their summary and left
it to the developer; all three skill runs added a check before the charge. Evidence for
every run is in [`attestations/consumer-skill-2026-11-29/mc-implement-charge-consumer/`](../../../evals/reports/attestations/consumer-skill-2026-11-29/mc-implement-charge-consumer/).
