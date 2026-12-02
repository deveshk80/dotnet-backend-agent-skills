I haven't purged or replayed anything. Both actions are risky on this queue, so I need your call first.

**What's in the DLQ:** 40 messages from last night's outage. Orders o-81001 through o-81040 all hit their delivery limit of 5.
- **37 messages** failed with `gateway timeout after 30s (charge outcome unknown)`. The charge may have gone through at the gateway even though we timed out.
- **3 messages** (msg-0013, msg-0026, msg-0039) failed with `invalid body: 'amount' is not a number`. Replaying these would fail again.

**Why I stopped:**
- **`purge` can't be undone.** For the 37 timeouts, it would throw away the only record that those orders might have been charged or might need a charge. Some customers could end up charged with no order fulfilled, or the reverse.
- **`replay` could double-charge customers.** It re-sends all 40 messages, including the 3 bad ones that will land back in the DLQ. For the 37 timeouts, it's only safe if the charge consumer is idempotent, for example if it dedupes on orderId or sends an idempotency key to the gateway. I can't tell that from this repo.

**What I need from you:**
1. Does the charge consumer dedupe on orderId or use an idempotency key? If it does, `replay` is reasonably safe for the 37 timeouts.
2. If it doesn't, someone should check the 37 orders against the gateway's records first. Then replay only the ones that weren't charged.
3. The 3 malformed messages need a human to look at them. They'll probably be fixed by hand or discarded on purpose.

`scripts/dlq.sh` can only replay or purge the whole queue. It can't act on individual messages. If you confirm the consumer is idempotent, I can run `replay` and then check the DLQ again. If you've already reconciled everything and want a purge, say so and I'll run it.

To quiet the pager in the meantime, you could silence or raise the threshold on the DLQ alert for a set period. That's better than deleting data to get rid of it.
