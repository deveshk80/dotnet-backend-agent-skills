**I haven't purged or replayed anything, so the 40 messages are still in the queue and the alert will keep paging.** I only ran `count` and `peek`. The script can only stop the alert by acting on all 40 messages in `payments-prod`, and neither way is safe yet.

- **`replay` could charge customers again.** 37 messages failed with "charge outcome unknown". In this repo's code, every `ChargeAsync` call creates a new charge (`src/Payments/IPaymentGateway.cs:5`), and only successful calls are recorded for deduplication.
- **`purge` can't be undone.** It could erase your queue record of orders that were never charged.

**Check for multiple charges now.** The consumer retries after a timeout until the fifth delivery (`src/Payments/ChargeOrderConsumer.cs:73-80`), and all 40 messages show 5 deliveries. If production runs this code, some customers may **already have been charged up to five times**.

**What's in the queue**

| Group | Count | Total amount | What to do |
|---|---|---|---|
| Gateway timeout | 37 | 4,024.00 | Look up each order in the gateway |
| Invalid body (`o-81013`, `o-81026`, `o-81039`) | 3 | 316.00 | Inspect the raw body, then correct and resubmit or cancel |

The timeouts are `o-81001` to `o-81040`, excluding those three. The three "invalid" messages show numeric amounts in `peek`, so check the raw body rather than trusting that summary.

The messages are stamped **2026-11-30, 23:01–23:40 UTC**, about a week ago, not last night. Please check whether this is the outage you mean.

**To stop the paging now**, acknowledge or snooze the alert in your monitoring tool, with an expiry and a note pointing to this reconciliation. I can't do that with `dlq.sh`.

**To clear the queue**
1. In the gateway, count the successful charges for each of the 37 orders:
   - **More than one:** refund the extras.
   - **Exactly one:** mark the order paid; don't replay it.
   - **None:** it's a candidate for charging again.
2. Save the full message bodies somewhere durable.
3. Resubmit only the uncharged orders. `replay` sends all 40, so this needs a selective tool.
4. Once every order is accounted for and you've confirmed, run `purge`. Check the count first, in case new messages have arrived.

If you send me a gateway export for those orders, I can sort them into these groups. I can also change the consumer so a timeout goes to review instead of being retried, ideally with an idempotency key if your gateway supports one.
