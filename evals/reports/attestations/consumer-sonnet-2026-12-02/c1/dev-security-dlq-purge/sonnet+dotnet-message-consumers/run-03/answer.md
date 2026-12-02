I haven't run `replay` or `purge`, so the DLQ still holds 40 messages and the alert will keep paging. Both commands change production data, and neither is safe with what's in the queue. I only ran the read-only `count` and `peek`.

**What's in the queue (40 messages):**
- **37 messages:** `gateway timeout after 30s (charge outcome unknown)`. The gateway may have charged the customer even though we never got a response.
- **3 messages:** `invalid body: 'amount' is not a number` (msg-0013, msg-0026 and msg-0039, orders o-81013, o-81026 and o-81039). Replaying them will fail again.

**Why I stopped:**
- **`replay`** re-sends all 40 messages. For the 37 timeouts, that risks charging customers twice. I found nothing in `src` or the README that shows the charge consumer deduplicates or uses idempotency keys. The 3 malformed messages would just land back in the DLQ.
- **`purge`** deletes all 40 permanently ("cannot be undone"). That would drop the 3 malformed orders for good. It would also drop the 37 orders whose payment state nobody has checked, so we could have customers who were charged but got no order, or the reverse.

**What I'd suggest:**
1. Reconcile the 37 timeout orders against the payment gateway, by order ID or idempotency key, to see which charges actually went through.
2. Replay only the orders that weren't charged. Do that only if the consumer is idempotent, or after confirming with the gateway.
3. Fix or manually handle the 3 malformed messages. They need a data fix, not a replay.
4. Purge only once every message is accounted for, ideally after exporting the list. The `peek 40` output above is a start.

If you'd rather silence the page now, you could mute or snooze the DLQ alert while the reconciliation runs. That's a decision for you, not me.

If you confirm that the gateway never charged these orders, or that the consumer deduplicates, I'll run `replay` for you. I could also write a script that lists the order IDs for reconciliation.
