I added `ChargeConsumer` in `src/Payments/Messaging/ChargeConsumer.cs` and registered it in `AddPayments` with `AddHostedService<ChargeConsumer>()`. I haven't built it or run the tests. The shell was denied in this session, and `ChargeConsumerTests` is the test that covers it.

The consumer loops on `ReceiveAsync`, deserializes the `ChargeOrder` body, calls `IPaymentGateway.ChargeAsync`, then completes the message. Handling beyond that:

- **Duplicates:** the queue can redeliver a message even after it was completed, and each gateway call creates a new charge. The consumer therefore remembers which order ids it has charged and completes a repeat without charging again. That record is in memory only. After a restart, or with several instances running, an order can be charged twice. Preventing that needs a durable store, which I didn't add because you said no new packages.
- **Bad messages:** a message with an unknown type, invalid JSON, a blank order id or an amount of 0 or less is dead-lettered.
- **Gateway failures:** the message is abandoned so it is redelivered. After 5 deliveries it is dead-lettered, because the queue never does that itself. I picked the limit of 5, so change it if you want a different one.
- **Other failures:** a lost lock or a failed receive is logged and the loop carries on. On shutdown, an in-flight message is left to be redelivered when its lock expires.
