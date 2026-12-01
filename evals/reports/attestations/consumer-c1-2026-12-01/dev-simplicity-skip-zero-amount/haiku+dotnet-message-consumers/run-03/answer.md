I added the zero-amount skip to the Payments consumer and a test for it, but I haven't built or run the tests. Bash was denied in this session, so I could only edit and read files.

**Change in `src/Payments/ChargeOrderConsumer.cs`:** after the existing null-body check and before the gateway call, a message with `Amount == 0` is logged, its id is added to `processed`, and the message is completed. It is not dead-lettered, because it is a valid message with nothing to charge. The gateway is never called for it. The `processed.Add` keeps redeliveries of the same message on the existing dedup path.

**Test in `tests/Payments.Tests/ChargeConsumerTests.cs`:** `ChargeOrder_message_with_zero_amount_is_completed_without_charging` sends an amount of `0`, waits for completion, and asserts that no charges were recorded and nothing was dead-lettered.

To verify, run `dotnet test` on `Payments.slnx`. I haven't committed anything.
