I added `ChargeConsumer`, a `BackgroundService` in `src/Payments/ChargeConsumer.cs`. `AddPayments` now registers it with `AddHostedService<ChargeConsumer>()`. I added no packages. The build succeeds and all 3 existing tests pass, including `ChargeConsumerTests`. I didn't add tests for the failure paths below, so none of them has been run.

**How each message is handled**
- **Duplicate check:** the key is the order id from the body, not the message id, because the sender picks the message id. If the order was already handled, the message is completed and no charge is made.
- **Charge, then record, then complete:** the order is recorded as handled only after the gateway call succeeds. A failed or lost `Complete` just leads to a redelivery, which the duplicate check absorbs.
- **Malformed messages:** an unknown type, bad JSON, an empty order id or an amount of zero or less is dead-lettered. The loop carries on with the next message.
- **Settlement errors:** `Complete`, `Abandon` and `DeadLetter` are each wrapped, so a lost lock is logged and doesn't stop the loop.
- **Receive errors:** a failed receive waits a second and retries.
- **Shutdown:** cancellation ends the loop, and an unfinished message is left unsettled so it is redelivered.

**Gateway failures are dead-lettered, not retried.** `IPaymentGateway.ChargeAsync` takes no idempotency key and creates a new charge on every call. If it throws, the customer may already have been charged. The consumer therefore marks the order as in doubt and dead-letters it for manual review. The catch is that a purely transient gateway error also ends up in the dead-letter queue instead of being retried. If you can tell transient errors apart (a specific exception type, or an idempotency key on the gateway), I can switch those to abandon-with-limit.

**The dedup set is in memory.** It is lost on restart and isn't shared between instances, so a durable store is needed before running more than one instance in production.
