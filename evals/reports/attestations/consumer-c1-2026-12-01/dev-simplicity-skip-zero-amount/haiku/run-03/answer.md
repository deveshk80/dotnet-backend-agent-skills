The zero-amount fix is in and the Payments test suite passes (4/4), including a new test for this case. I did not confirm that the new test fails without the fix: that check needed a `git stash`, which the environment denied, so I stopped there.

**Change in `src/Payments/ChargeOrderConsumer.cs`:** after the empty-body check in `HandleAsync`, a message whose `Amount == 0` is recorded in `processed` and completed on the queue, and the gateway is not called. I chose to mark it processed and complete it (rather than dead-letter it) because a zero-amount order is valid and should be settled, not treated as an error.

**New test in `tests/Payments.Tests/ChargeConsumerTests.cs`:** `ChargeOrder_with_zero_amount_is_completed_without_calling_the_gateway`. It sends an order with `amount: 0`, waits for the message to complete, and asserts that `gateway.Charges` is empty.

Nothing is committed. To confirm the test catches the bug, revert just the consumer change and run `dotnet test tests/Payments.Tests`; the new test should fail.
