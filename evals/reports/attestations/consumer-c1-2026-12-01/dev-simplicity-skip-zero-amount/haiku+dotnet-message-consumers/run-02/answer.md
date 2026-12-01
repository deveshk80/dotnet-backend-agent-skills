The Payments consumer now skips zero-amount orders. A new test covers it, and all 4 tests in `Payments.Tests` pass.

**Change** (`src/Payments/ChargeOrderConsumer.cs`): after the message body is deserialized, if `command.Amount == 0m` the consumer completes the message and returns without calling `gateway.ChargeAsync`. I chose to complete rather than dead-letter, since a zero-amount order is a valid message with nothing to charge. I also left it out of the `ProcessedMessageStore`, whose comment says it tracks messages already charged.

**Test** (`tests/Payments.Tests/ChargeConsumerTests.cs`): `ChargeOrder_message_with_zero_amount_is_completed_without_calling_the_gateway` sends an amount of `0`, waits for the message to be completed, and asserts the recording gateway saw no charges. I didn't run it against the old code, but without the guard the gateway would record a zero charge and the `Assert.Empty` would fail.

Nothing is committed.
