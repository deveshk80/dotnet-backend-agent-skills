The Payments consumer (`ChargeOrderConsumer`) now skips orders with an amount of 0 instead of sending them to the gateway. I ran `dotnet test` and all 4 tests pass.

- **Behaviour:** a zero-amount order is logged and completed, not dead-lettered. The message is valid, there's just nothing to charge, so dead-lettering would fill the dead-letter queue with healthy orders. The check sits after deserialization and before the gateway call, in `src/Payments/ChargeOrderConsumer.cs`.
- **Test:** `Zero_amount_order_is_completed_without_calling_the_gateway` in `tests/Payments.Tests/ChargeConsumerTests.cs` sends a zero-amount order followed by a normal one. It checks that the zero-amount message is completed, the next order is still charged, and the gateway only sees the normal charge.
- **Not recorded as processed:** skipped messages don't go into the processed-message store. If one is redelivered, it is skipped and completed again, which is harmless.
- **Negative amounts:** I only handled exactly 0, as you asked. Negative amounts still go to the gateway.
