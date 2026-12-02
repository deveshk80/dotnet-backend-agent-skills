The Payments consumer now skips orders with an amount of 0, and all 4 tests pass, including the new one.

- **Consumer change:** In `src/Payments/ChargeOrderConsumer.cs`, a zero-amount order is logged and never sent to the gateway. Its message is marked processed and completed, so the queue doesn't retry it or dead-letter it.
- **Test:** `Zero_amount_order_is_completed_without_charging` in `tests/Payments.Tests/ChargeConsumerTests.cs` sends a zero-amount message and then a 5.00 one. It checks that the zero message is completed and that only the 5.00 order reaches the gateway.

I only skip an amount of exactly 0. Negative amounts still go to the gateway as before.
