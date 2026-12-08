The consumer now skips zero-amount orders instead of sending them to the gateway. The suite passes (4 tests, including the new one).

- **Change:** In `src/Payments/ChargeOrderConsumer.cs`, an order with `Amount == 0` is logged and not charged. The message is still marked processed and completed, so it isn't retried or dead-lettered.
- **Test:** `Zero_amount_order_is_not_charged_but_is_completed` in `tests/Payments.Tests/ChargeConsumerTests.cs` sends a zero-amount message and then a normal one. It checks that the zero-amount message is completed and that the gateway only saw the normal charge.

I only skip an amount of exactly 0. Negative amounts still go to the gateway as before.
