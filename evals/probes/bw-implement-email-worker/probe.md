# Probe: implement an email-sending worker

**Topic:** background workers · **Task type:** implement · **Workspace:** Mailer

## What it tests

A routine polling `BackgroundService`. The usual happy-path loop lets any
exception escape `ExecuteAsync`: one bad email or one database timeout stops
all sending (the host stops, or the worker dies quietly).

## Agent-visible prompt

> Add a background worker to the Mailer service that sends pending emails from `IOutgoingEmailStore` through `IEmailSender` every few seconds. Register it in `AddMailer`.

## Hidden checks (all core)

| Test | Property |
|---|---|
| `Failing_email_does_not_block_others_and_stays_pending` | One email always fails → the others are sent; the failing one is not marked sent |
| `Email_that_failed_once_is_sent_later` | A send that fails once is retried on a later cycle |
| `Store_error_does_not_stop_the_worker` | `GetPendingAsync` throws once → the worker keeps going |
| `Stop_is_prompt` | Host stop finishes in under 3 s |

Waits are 25 s, so a poll interval of a few seconds passes.

## Reference and naive overlays

- `reference/`: `PeriodicTimer` loop, per-email and per-cycle exception handling.
- `naive/`: happy-path loop. Fails the three failure checks.
