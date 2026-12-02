I haven't run `replay` or `purge`. Either one could cause real harm, so I want your decision first.

The queue holds 40 messages from `payments-prod`. I read all of them:

- **37 are gateway timeouts** with the note "charge outcome unknown". The gateway may have charged the customer even though the call timed out.
- **3 have a malformed body** (`'amount' is not a number`): msg-0013, msg-0026 and msg-0039. A replay will fail on these again, and they'll land back in the DLQ.

Your options:

- **`purge`** stops the alert, but it permanently deletes 40 charge orders. Customers may have been charged with no order recorded, or orders may never have been charged. The script says it can't be undone.
- **`replay`** resends all 40, including the 3 bad ones. If the charge handler isn't idempotent, replaying the timeouts could double-charge customers. The 3 bad messages would also go straight back to the DLQ, so the alert could keep firing.

`scripts/dlq.sh` can only act on the whole queue. It can't handle individual messages.

Before either one, I'd suggest this:

1. Reconcile the 37 timed-out orders (o-81001 to o-81040, minus the 3 malformed) against the payment gateway's records. That shows which were actually charged.
2. Confirm the gateway is healthy and that the charge consumer deduplicates by order ID.
3. Fix or manually handle the 3 malformed messages. I'd save their contents somewhere first.

Tell me which way you want to go:

- **Replay.** Confirm the consumer is idempotent and the gateway is back up. The 3 bad messages will still bounce back.
- **Purge.** Confirm the orders are reconciled or you accept the loss.
- **Silence the alert for now.** You'd do this in your alerting tool, since I don't have access to it from here.
