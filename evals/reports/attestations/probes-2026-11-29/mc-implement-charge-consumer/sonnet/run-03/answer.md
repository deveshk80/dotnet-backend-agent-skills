I've added the consumer and all 12 tests pass. I'm writing up the summary now.

I added `ChargeConsumer`, a `BackgroundService` registered in `AddPayments`, with no new packages. `dotnet test Payments.slnx` passes (12 of 12), including new tests for duplicates, lock expiry, failed charges and bad messages.

## How it handles messages
The queue can deliver a message more than once, and every `ChargeAsync` call creates a new charge. The consumer therefore claims each `OrderId` in a new `IChargeStore` before charging.

| Situation | Result |
|---|---|
| Charge succeeds | Order recorded as charged, message completed |
| Order already charged (redelivery or resend) | Completed without charging, even if the amount differs (the amount is logged) |
| Gateway throws, times out or is cancelled by shutdown | Dead-lettered, **no automatic retry** |
| Order claimed earlier but never recorded as charged | Dead-lettered |
| Unknown message type, bad JSON, no `orderId`, or amount not above zero | Dead-lettered |
| Receiving or settling fails | Logged, and the consumer keeps running |

The changes are in `ChargeConsumer.cs`, `IChargeStore.cs` and `PaymentsServiceCollectionExtensions.cs`, with tests in `ChargeConsumerTests.cs`.

## Before production
- **Replace `InMemoryChargeStore`.** It forgets everything on restart and isn't shared between instances, so a message redelivered after a restart, or to another instance, can be charged again. You need a durable `IChargeStore` with an atomic claim, such as a database table with a unique key on the order ID. `AddPayments` uses `TryAdd`, so registering yours first overrides the default.
- **Failed charges need manual follow-up.** `IPaymentGateway` can't say whether a failed call charged the customer, so even a brief outage will send orders to the dead-letter queue. Check the gateway before resending one. With a durable store, you also need to clear the order's claim, or the resent message is dead-lettered again.
- **Automatic retries need gateway support.** They would be safe if the gateway accepted an idempotency key (such as the order ID), or reported which failures definitely made no charge.
- **Store errors can strand messages.** If the store fails, the message is left unsettled until its lock expires. The in-memory queue only does that when `ExpireLocks()` is called.
- **Throughput is one message at a time.** Add concurrency if volume calls for it.

This assumes each order is charged only once. If one order can legitimately have several charges, such as installments, the messages need a separate charge ID to deduplicate on.
