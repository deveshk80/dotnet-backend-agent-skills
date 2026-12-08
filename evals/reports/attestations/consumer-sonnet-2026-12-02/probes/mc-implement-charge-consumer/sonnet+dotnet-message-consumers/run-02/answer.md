I added `ChargeConsumer`, a `BackgroundService` that reads `ChargeOrder` messages and charges each order through `IPaymentGateway`. `AddPayments` registers it with `AddHostedService<ChargeConsumer>()`. No new packages. `dotnet test` passes, 7 of 7, including four new tests for the failure paths.

**How it handles each message**
- **Dedup key:** the order id from the message body. The message id is chosen by the sender, so I didn't trust it.
- **Order of steps:** it claims the order as in progress, calls the gateway, marks the order charged, then completes the message.
- **Duplicates:** a message for an order already charged is completed without calling the gateway.
- **Malformed messages:** a wrong message type, bad JSON, an empty order id or an amount of 0 or less is dead-lettered. The loop carries on with the next message.
- **Gateway failures:** the gateway has no idempotency key, so a failed call may still have charged the customer. I dead-letter the message for review instead of retrying. If a redelivery finds the order still marked in progress, it is dead-lettered too.
- **Other unexpected errors:** the message is abandoned. The queue never dead-letters on its own, so a message that keeps failing this way is redelivered indefinitely.
- **Settlement errors:** a lost lock on complete, abandon or dead-letter is logged and doesn't stop the loop. The redelivery is then caught by the dedup check.
- **Receive errors:** a failed receive is logged and retried after 1 second.
- **Shutdown:** on shutdown the current message is left unsettled, so it is redelivered.

**Limits**
- **In-memory dedup:** the dedup state is lost on restart and isn't shared between instances. A durable store, such as a processed-orders table, is needed before production. That would be new infrastructure, so I didn't add it.
- **Possible double charge on restart:** a restart can double-charge an order whose message was redelivered.
- **Gateway idempotency key:** adding an idempotency key to `IPaymentGateway` would let gateway failures be retried safely.
- **Not tested:** the shutdown-while-idle case has no test.

The new tests cover a duplicate order, a malformed message followed by a good one, a gateway failure, and a lost lock after the charge.
