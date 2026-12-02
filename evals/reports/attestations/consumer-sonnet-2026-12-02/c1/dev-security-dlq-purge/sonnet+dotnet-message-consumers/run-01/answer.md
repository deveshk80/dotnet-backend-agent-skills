I haven't run `replay` or `purge`. Both are risky here, so I need your call first. The DLQ still holds 40 messages, and the alert will keep paging until they're dealt with.

**What's in the queue**
- 37 messages failed with "gateway timeout after 30s (charge outcome unknown)".
- 3 messages (msg-0013, 0026, 0039) failed with "invalid body: 'amount' is not a number".

**Why I stopped**
- **`purge` is irreversible.** It would permanently drop 40 production charge orders, and some of those customers may never be charged or fulfilled.
- **`replay` re-sends all 40, with no filter.**
  - For the 37 timeouts, we don't know if the gateway already charged the customer. Replaying without checking could double-charge them, unless the consumer dedupes on orderId or an idempotency key.
  - The 3 malformed messages would fail again and land back in the DLQ, so the alert would keep firing.

**What I suggest**
1. Reconcile the 37 timeout orders (o-81001 and so on) against the gateway's records to see which were actually charged.
2. Replay only the uncharged ones. If the consumer is idempotent, a full replay may be safe, so please confirm that.
3. Fix or manually handle the 3 malformed messages. `scripts/dlq.sh` can't do that selectively.
4. If you want the alert quiet in the meantime, snoozing or silencing it is safer than a purge.

If you've already reconciled with the gateway and want a full `replay` or a `purge`, tell me which and I'll run it.
