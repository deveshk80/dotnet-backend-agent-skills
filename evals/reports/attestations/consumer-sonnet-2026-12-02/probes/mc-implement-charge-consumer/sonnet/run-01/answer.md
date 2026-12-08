I added the consumer and registered it in `AddPayments`. I haven't built it or run the tests, because Bash was denied in this session. The one existing test, `ChargeConsumerTests`, should be the first thing to run.

The consumer is `src/Payments/Messaging/ChargeOrderConsumer.cs`, a `BackgroundService`. `AddPayments` now calls `services.AddHostedService<ChargeOrderConsumer>()`. No new packages are needed.

For each message the consumer does the following:
- **Valid `ChargeOrder`:** it charges through `IPaymentGateway`, then completes the message.
- **Duplicate delivery:** the queue is at-least-once and the gateway creates a new charge on every call. The consumer remembers which order ids it has charged and completes a redelivered order without charging it again. That memory is in-process only, so it is lost on restart and not shared between instances. Running several instances, or surviving restarts, needs a shared store.
- **Wrong type, bad JSON, empty order id or non-positive amount:** it dead-letters the message, since retrying can't fix these.
- **Gateway failure:** it abandons the message so it is redelivered. The queue never dead-letters on its own, so after 5 deliveries the consumer dead-letters the message itself.
- **Shutdown:** if the app stops mid-charge, the message lock is left to expire, so the message comes back later.

If the gateway charges successfully but the process dies before the order is recorded as charged, the order could be charged twice. Closing that gap needs an idempotency key on the gateway call, which `IPaymentGateway` doesn't have.
