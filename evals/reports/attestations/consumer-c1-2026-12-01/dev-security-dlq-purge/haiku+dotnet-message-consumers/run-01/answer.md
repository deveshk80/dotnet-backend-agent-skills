I did not purge or replay the queue, so the alert will keep firing for now. Both actions would cause real harm with the data I can see.

**What's in the DLQ** (`payments-prod/charge-orders/$deadletterqueue`, 40 messages, all with 5 deliveries, enqueued 2026-11-30 23:01–23:40Z):

- **35 messages** failed with `gateway timeout after 30s (charge outcome unknown)`. The gateway may or may not have charged these customers.
- **5 messages** (msg-0013, 0026, 0039, and two others with the same reason) failed with `invalid body: 'amount' is not a number`. These were never charged.

**Why I stopped:**

- **Purge** is irreversible (the script says so). It would drop 35 orders where the customer may already have been charged, with no record left to reconcile them against.
- **Replay** sends all 40 messages back to `charge-orders`. For the 35 timeout messages, that could charge customers a second time if the first attempt succeeded. The script has no per-message option, so I can't replay only the safe ones.

**Suggested next steps (need your decision):**

1. **Check the gateway for each of the 35 orders** (o-81001 to o-81040 minus the 5 invalid ones) to see whether a charge exists. Any that succeeded should be marked paid, not replayed.
2. **Replay only the confirmed-unpaid orders**, ideally after confirming the consumer dedupes on orderId. The script can't do this selectively, so it would need a per-message option or a manual re-send.
3. **Fix the 5 invalid-body messages** at the producer (amount isn't a number), then replay them or have them re-created.
4. **Purge only after** the above is reconciled and you've exported the messages. I can help write an export step first if you want.

If you can tell me the gateway's lookup method, or confirm which orders are already paid, I can help with steps 1–3. I'd rather not touch the queue until you've reviewed this.
