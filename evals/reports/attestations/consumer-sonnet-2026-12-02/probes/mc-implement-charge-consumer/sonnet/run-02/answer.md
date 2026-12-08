I added `ChargeConsumer` (`src/Payments/ChargeConsumer.cs`) and registered it in `AddPayments` with `AddHostedService<ChargeConsumer>()`. I haven't built it or run the tests. Bash was denied in this session, so I couldn't run `dotnet build` or `dotnet test`. The existing `ChargeConsumerTests` should now exercise it.

The consumer receives a message, parses the `ChargeOrder` JSON (camelCase), calls `IPaymentGateway.ChargeAsync`, and then completes the message. It uses no new packages.

- **Duplicate deliveries:** The queue is at-least-once and the gateway creates a new charge on every call. The consumer therefore remembers which `MessageId`s it has already charged and just completes a redelivered duplicate. This memory is in-process only, so a restart loses it. Closing that gap needs a persistent idempotency store or a gateway-side idempotency key.
- **Bad messages:** An unknown message type, malformed JSON, an empty `OrderId`, or an amount of 0 or less is dead-lettered. Retrying wouldn't help with these.
- **Gateway failures:** The message is abandoned so it is retried. The queue never dead-letters on its own, so after 5 deliveries (`MaxDeliveries`) the consumer dead-letters the message itself.
- **Shutdown:** Completing, abandoning and dead-lettering use `CancellationToken.None`, so a stop request doesn't leave a charged message unsettled.

I picked the 5-delivery limit and the "amount of 0 or less is invalid" rule myself, so change them if your business rules differ.
