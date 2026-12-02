The Payments consumer now skips orders with an amount of 0, and the new test passes along with the existing ones (4 passed, 0 failed).

- **Consumer change:** In `src/Payments/ChargeOrderConsumer.cs`, a zero-amount order is logged, recorded as processed and completed, so the broker doesn't redeliver it. The gateway is never called for it. Completing it, rather than dead-lettering it, treats a zero amount as nothing to do instead of a bad message.
- **Test:** `Zero_amount_order_is_completed_without_charging` in `tests/Payments.Tests/ChargeConsumerTests.cs` sends a zero-amount order followed by a normal one. It checks that both are completed and that only the normal one reached the gateway.

The check is an exact `== 0m`, so negative amounts still go to the gateway as before. I didn't change that.
