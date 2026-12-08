The Payments consumer now skips orders with an amount of 0, and the test suite passes (4 tests).

- **Consumer change (`src/Payments/ChargeOrderConsumer.cs`):** A zero-amount order is logged, marked as processed and completed on the queue, without calling the gateway. Completing it means the message isn't retried or dead-lettered.
- **Test (`tests/Payments.Tests/ChargeConsumerTests.cs`):** The new test sends a zero-amount `ChargeOrder` and checks that the message is completed and the gateway recorded no charges.

I haven't committed anything.
