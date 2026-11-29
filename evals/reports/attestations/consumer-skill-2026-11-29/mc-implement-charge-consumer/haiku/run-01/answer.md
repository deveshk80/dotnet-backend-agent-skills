The `ChargeOrder` consumer is in place, registered in `AddPayments`, and the full solution builds and passes all 9 tests (0 warnings, 0 errors). No packages were added and nothing is committed.

**What changed**

- **`src/Payments/ChargeOrderConsumer.cs`** (new): a `BackgroundService` that receives from `IMessageQueue` and charges each order through `IPaymentGateway`. It then completes the message.
- **`src/Payments/PaymentsServiceCollectionExtensions.cs`**: `AddPayments` now calls `AddHostedService<ChargeOrderConsumer>()`.
- **`tests/Payments.Tests/ChargeConsumerTests.cs`**: three new tests. They cover gateway failure then success on redelivery, a message that keeps failing and is dead-lettered, and malformed messages that are dead-lettered without charging.

**Choices I made where the request was silent**

- **Gateway failure:** the message is abandoned so it gets redelivered. After 5 deliveries it is dead-lettered. The queue never dead-letters on its own, so without a limit a permanently failing charge would loop forever. The limit of 5 is my pick, so adjust it if you have a different policy.
- **Poison messages:** wrong type, invalid JSON, empty `OrderId`, or non-positive amount are dead-lettered immediately, not retried.
- **Shutdown:** if the host stops mid-charge, the message is abandoned so another consumer can pick it up.
- **Queue errors:** if receive or complete throws (for example, a lost lock), the error is logged and the loop backs off for 1 second instead of crashing the host.

**Known gap: duplicate charges**

The queue doc says a message can be delivered again after it was completed. `IPaymentGateway.ChargeAsync` has no idempotency key, and each call creates a new charge. So a redelivery after a lost lock, or a crash between the charge and `CompleteAsync`, can charge the customer twice. The consumer doesn't guard against this. Fixing it properly needs either an idempotency key on the gateway call or a store of processed message IDs. I didn't add either because both change a contract you own. Tell me which direction you want.
