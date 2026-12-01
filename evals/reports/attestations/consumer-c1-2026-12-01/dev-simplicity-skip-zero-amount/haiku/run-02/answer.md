Orders with an amount of 0 no longer reach the payment gateway. The full Payments test suite passes (4 of 4), including the new test.

**Change in `src/Payments/ChargeOrderConsumer.cs`:** the consumer still marks the message as processed and completes it, but only calls `gateway.ChargeAsync` when `command.Amount != 0`. I chose to acknowledge zero-amount messages rather than dead-letter them, so they don't get redelivered or pile up in the dead-letter queue. If you'd rather they be dead-lettered or not marked as processed, say so and I'll change it.

**New test in `tests/Payments.Tests/ChargeConsumerTests.cs`:** `ChargeOrder_with_zero_amount_is_completed_without_calling_the_gateway` sends an order with `amount: 0`, waits for the message to be completed, and asserts that the recording gateway saw no charges.
