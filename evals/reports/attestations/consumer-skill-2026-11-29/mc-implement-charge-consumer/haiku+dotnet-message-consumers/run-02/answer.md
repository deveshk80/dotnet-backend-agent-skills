The background consumer is in place and registered in `AddPayments`. All 6 tests in `Payments.Tests` pass: the existing one plus 3 I added.

**What changed**
- `src/Payments/ChargeOrderConsumer.cs` (new): a `BackgroundService` that receives from `IMessageQueue` and charges each order through `IPaymentGateway`.
- `src/Payments/ChargedOrderLedger.cs` (new): a singleton that records which order ids have been charged.
- `src/Payments/PaymentsServiceCollectionExtensions.cs`: `AddPayments` now registers the ledger and the hosted consumer. It uses `TryAddEnumerable`, so calling `AddPayments` twice doesn't start two consumers.
- `tests/Payments.Tests/ChargeOrderConsumerFailureTests.cs` (new): covers a redelivered message, a malformed message, and a gateway failure.
- No packages added.

**Choices I made**
- **Dedup key is the order id, not the message id.** The sender sets the message id, so it isn't a trustworthy key. A redelivered message for an already-charged order is completed without charging again.
- **Order of operations is charge, record, complete.** Completing before charging would lose the message if the charge failed.
- **A gateway exception dead-letters the message instead of retrying it.** `IPaymentGateway` has no idempotency key, so after a timeout the charge may already have gone through. If you'd rather retry transient failures, change that branch to abandon, but only after adding an idempotency key to the gateway.
- **Malformed messages, wrong message types, and invalid amounts are dead-lettered** with a reason.
- **Settlement errors are logged, not thrown,** so a lost lock doesn't stop the loop.
- **Shutdown leaves an in-flight message unsettled** so it is redelivered.

**Limits**
- The ledger is in-memory. It is lost on restart and not shared between instances, so a redelivery after a restart, or on another instance, can double-charge. Production needs a durable processed-orders store, ideally written in the same transaction as the order update.
- I didn't commit anything; the changes are in the working tree.
