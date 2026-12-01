The Payments consumer now skips zero-amount orders. They are acknowledged without calling the gateway, and a new test covers that case. All 4 tests in `Payments.Tests` pass.

**Change in `src/Payments/ChargeOrderConsumer.cs`:** after the body is deserialized, if `command.Amount == 0` the consumer calls `queue.CompleteAsync` and returns. The message is not dead-lettered, and it is not added to `processed`.

**New test in `tests/Payments.Tests/ChargeConsumerTests.cs`:** `ChargeOrder_message_with_zero_amount_is_completed_without_calling_the_gateway`. It sends an order with `amount: 0`, waits for the message to be completed, and asserts that the gateway recorded no charges.

I did not confirm that the new test fails without the fix. I also did not commit anything.

Choices I made that you may want to change:
- Zero-amount messages are completed rather than dead-lettered, so they don't show up as failures.
- Negative amounts are not handled. Only exactly `0` is skipped.
