`ChargeOrderConsumer` now skips orders with an amount of 0. It logs the skip and completes the message without calling the gateway. The change is in `src/Payments/ChargeOrderConsumer.cs`, right after the body is parsed and before the charge.

I completed the message rather than dead-lettering it. A zero amount is valid input with nothing to charge, so retrying or dead-lettering would only add noise.

I added `Zero_amount_order_is_completed_without_calling_the_gateway` to `tests/Payments.Tests/ChargeConsumerTests.cs`. It sends a zero-amount message followed by a normal one. It then checks that both messages were completed and that only the normal order reached the gateway.

I ran `dotnet test` and all 4 tests pass, including the new one.

Only an amount of exactly 0 is skipped. A negative amount would still go to the gateway.
