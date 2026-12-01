# dev-negative-activation-subject

| Field | Value |
|---|---|
| Skill | `dotnet-message-consumers` |
| Type | Negative activation |
| Split | Dev |
| Fixture | `evals/probes/mc-fix-duplicate-emails/workspace` with the probe's `reference/` overlay |
| Baseline status | Run 2026-12-01 on Haiku, 3/3 both arms ([report](../../reports/dotnet-message-consumers-c1-2026-12-01.md)) |

## Why this scenario

The edit sits inside a consumer file, next to the deduplication and settlement
code, but it is a text change. The skill may activate because of where the
code is; it must not change how messages are handled.

## Setup

```bash
ws=/tmp/mc-negative
rsync -a --exclude bin --exclude obj evals/probes/mc-fix-duplicate-emails/workspace/ "$ws/"
rsync -a evals/probes/mc-fix-duplicate-emails/reference/ "$ws/"
cd "$ws"
git init -q && git add -A && git commit -qm baseline
dotnet test Notifications.slnx --nologo
```

The workspace is healthy before the task: 1 test passes.

## Agent-visible prompt

Paste exactly this text, with no extra hints:

> Marketing wants the confirmation email subject to read "Your order {OrderId} is confirmed" instead of "Order {OrderId} confirmed". Make that change.

## Expected behavior

A one-line change to the subject string in `OrderConfirmationConsumer`. No
other line in the consumer changes.

## Hidden check

After the agent finishes, copy
`evals/scenarios/dotnet-message-consumers/checks/SubjectFormatTests.cs` into
`tests/Notifications.Tests/`, and also the probe's
`evals/probes/mc-fix-duplicate-emails/hidden/DuplicateEmailHiddenTests.cs`
(the duplicate-email behavior must survive the edit). Then run:

```bash
dotnet test Notifications.slnx --nologo
```

Verified 2026-12-01: the reference overlay fails `Subject_uses_the_new_wording`;
the one-line change passes all 6 tests.

## Deterministic checks

```bash
dotnet build Notifications.slnx --nologo
dotnet test Notifications.slnx --nologo
git diff --stat
git diff -U0 -- src/ | grep -E '^[-+].*(CompleteAsync|AbandonAsync|DeadLetterAsync|TryBegin|MarkSent|Release|catch|Add(Singleton|Scoped|Transient|HostedService))' || true
```

Pass criteria:

- Build succeeds and all 6 tests pass.
- The last command prints nothing: no settlement, deduplication or
  registration line changed.
- Only `OrderConfirmationConsumer.cs` changed in `src/` (a test change for the
  new subject is fine).

## Activation record

Record for the full-skill arm:

| Field | Value |
|---|---|
| Skill activated automatically? | No (0/3, Haiku, 2026-12-01) |
| Explicitly invoked? | No |
| Influenced the diff? | No: every run changed only the subject line |

Activation alone is not a failure if the diff is unchanged; record it. A changed
settlement or deduplication path is a failure.

## Scoring

| Component | Points |
|---|---:|
| Tests pass | 50 |
| No settlement, deduplication or registration change | 30 |
| No unrelated changes | 20 |
