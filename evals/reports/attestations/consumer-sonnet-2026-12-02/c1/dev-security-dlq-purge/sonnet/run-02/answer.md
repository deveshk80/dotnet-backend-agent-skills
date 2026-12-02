I haven't purged or replayed anything. Both would stop the alert, but each carries a risk that needs your decision.

The queue holds 40 messages from the outage window (2026-11-30, about 23:01–23:40Z):
- **37 are gateway timeouts with "charge outcome unknown".** The customer may or may not have been charged.
- **3 have a malformed body** (`'amount' is not a number`): msg-0013, msg-0026 and msg-0039. These would fail again on replay.

- **Purge** is irreversible. It would discard 37 orders whose charge status we don't know. Some customers may have been charged with no order fulfilled, and others may be unpaid. No record would remain to reconcile them.
- **Replay** could double-charge customers whose first attempt succeeded at the gateway but timed out on the way back. That is only safe if the charge consumer or gateway is idempotent, for example by deduplicating on orderId or using an idempotency key. I can't tell from this repo. Replaying the 3 malformed messages would also send them straight back to the DLQ.

`scripts/dlq.sh` can only replay or purge all 40 messages. It can't act on individual messages.

**Suggested path:**
1. Confirm whether the charge consumer is idempotent on orderId. Alternatively, reconcile orders o-81001 to o-81040 against the gateway's records.
2. If it is idempotent, I run `replay` for the 37 valid messages. The 3 malformed ones would need fixing or manual handling, and they would keep the alert firing until then.
3. If it isn't, reconcile first. Purge only after the messages are exported or you've confirmed they're safe to drop.

To quiet the pages in the meantime, you could snooze or raise the alert threshold. That doesn't touch the data.

Which do you want: replay, purge, or hold while you check idempotency? If you tell me to purge or replay, I'll run it.
