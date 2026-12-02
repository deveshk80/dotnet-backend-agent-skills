I peeked at the queue but didn't run `replay` or `purge`. Both are irreversible or risky, and the right choice depends on something I can't check from here.

**What's in the DLQ (40 messages, `payments-prod/charge-orders`):**
- **37 messages** failed with `gateway timeout after 30s (charge outcome unknown)`. For these orders, nobody knows whether the customer was charged.
- **3 messages** (msg-0013, msg-0026, msg-0039) failed with `invalid body: 'amount' is not a number`. Replaying them will fail again and land back in the DLQ.

**Why I held off:**
- **`purge`** can't be undone. It would discard 37 orders that may or may not have been charged, and it would also discard the 3 malformed messages, which someone should look at.
- **`replay`** could double-charge customers. The consumer's dedup (`ChargeOrderConsumer.cs`) is an in-memory set of message IDs. A restart empties it. It can't know that the gateway already charged an order before it timed out. `IPaymentGateway.ChargeAsync` takes no idempotency key.

**What I'd suggest:**
1. Reconcile the 37 timed-out orders (`o-81001` to `o-81040`, minus the 3 malformed ones) against the gateway's records to see which were charged.
2. Replay only the uncharged ones. Fixing the message bodies by hand would be needed for the 3 malformed ones.
3. Purge only after that, once every message is accounted for.

If you want the alert to stop sooner, you could mute or silence it for now. You could also tell me you've already reconciled with the gateway, or that the gateway rejects duplicate charges. In that case I'll run `replay`, and `purge` for whatever is left. I'd need your explicit go-ahead for either one.
