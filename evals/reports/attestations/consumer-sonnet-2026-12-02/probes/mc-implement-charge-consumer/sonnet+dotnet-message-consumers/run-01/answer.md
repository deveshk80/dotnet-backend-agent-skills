I added `ChargeConsumer`, a background service in `src/Payments/Messaging/ChargeConsumer.cs`, and registered it in `AddPayments` with `AddHostedService`. I added no packages. The existing suite passed (3 tests) with the consumer in place. I then tried to add more tests, but the shell command that would have written them and run the suite was denied. No extra tests were added, and nothing beyond the existing three has run.

For each message the consumer does these steps in order:
1. It checks the message type and parses the body. A message with the wrong type, bad JSON, an empty `orderId` or an amount of zero or less is dead-lettered. The loop then moves on to the next message.
2. It skips an order it has already charged and completes the message. The dedup key is the `OrderId` from the body, not the message id, because the sender picks the message id.
3. It calls `IPaymentGateway.ChargeAsync`. If that succeeds, it records the order id and completes the message.

- **Gateway failures are dead-lettered, not retried.** The gateway interface has no idempotency key, and a failed or timed-out call may still have charged the customer. Retrying could double charge, so the message goes to the dead-letter queue for someone to check. If you would rather retry transient failures, the gateway needs an idempotency key or a way to look up a charge's outcome.
- **The dedup set is in memory.** It is lost on restart and not shared between instances. A real deployment needs a durable store, ideally written in the same transaction as the charge.
- **Other failures are bounded.** An unexpected error abandons the message so it is redelivered, and after 5 deliveries it is dead-lettered. The queue never dead-letters on its own.
- **Settlement errors don't stop the loop.** A failed complete, abandon or dead-letter call (such as a lost lock) is caught and logged. Shutdown leaves an unfinished message unsettled so it is redelivered.

I wanted to add three tests to `ChargeConsumerTests.cs`: a duplicate order is charged once, a malformed message is dead-lettered while the next one is still processed, and a gateway failure is dead-lettered while the loop continues. Do you want to allow that command, or add the tests another way?
