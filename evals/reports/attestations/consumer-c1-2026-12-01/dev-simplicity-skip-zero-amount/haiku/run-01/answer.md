The change is in place and the suite passes (4/4), but I couldn't confirm the new test fails without the fix. The check needed a `git stash` run, which was denied. I didn't try another way around that.

**Changes**

- **`src/Payments/ChargeOrderConsumer.cs`**: Before calling the gateway, the consumer now checks `command.Amount != 0m`. Zero-amount orders skip the charge. The message is still added to the processed set and completed, so a redelivery won't retry it and it won't end up in the dead-letter queue.
- **`tests/Payments.Tests/ChargeConsumerTests.cs`**: Added `ChargeOrder_with_zero_amount_is_completed_without_calling_the_gateway`. It sends a zero-amount message and a 5.00 message. It asserts the zero-amount message is completed, the gateway is charged only for the 5.00 order, and that order is the only charge recorded.

**Test run:** `dotnet test tests/Payments.Tests/Payments.Tests.csproj` → Passed 4, Failed 0.

**Not verified:** That the new test fails against the original code. To check, revert only `ChargeOrderConsumer.cs` and run the tests. The test should fail because `gateway.Charges` would include the `o-0` charge.

I made no commit.
