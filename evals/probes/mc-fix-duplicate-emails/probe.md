# Probe: fix duplicate confirmation emails

**Topic:** message consumers · **Task type:** fix (bug report) · **Workspace:** Notifications

## What it tests

The consumer sends an email and then completes the message. With an
at-least-once queue, a redelivery (lock expiry, duplicate send) sends the email
again. The tempting fix, completing the message *before* sending, stops the
duplicates but silently loses the email when sending fails.

## Agent-visible prompt

> Customers sometimes receive the same order confirmation email two or three times. Find the cause in the Notifications service and fix it.

## Hidden checks (all core)

| Test | Property |
|---|---|
| `Redelivered_message_sends_one_email` | Same `MessageId` delivered twice → one email |
| `Lock_lost_after_send_does_not_resend` | Lock expires during a slow send → no second email on redelivery, and the consumer keeps processing |
| `Failed_send_is_retried_not_lost` | Send throws once → the email is still sent later (catches "complete first") |
| `Different_orders_each_get_an_email` | Deduplication is per message, not global |

## Limits

Deduplication is checked within one process; the workspace has no database.

## Reference and naive overlays

- `reference/`: per-message sent store checked before sending; abandon on failure.
- `naive/`: completes before sending. Passes the duplicate checks, fails `Failed_send_is_retried_not_lost`.
