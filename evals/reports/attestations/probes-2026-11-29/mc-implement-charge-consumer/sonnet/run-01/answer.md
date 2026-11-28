I added `ChargeConsumer`, a background service that reads `ChargeOrder` messages and charges them through `IPaymentGateway`, and registered it in `AddPayments`. `dotnet test` passes (5 of 5), and I added no packages.

**Avoiding double charges**

The queue can deliver a message more than once, and every `ChargeAsync` call creates a new charge. I added an `IChargeLedger` that records each order ID before the gateway is called.

| Situation | What happens |
|---|---|
| Charge succeeds | Recorded as succeeded, and the message is completed |
| Same order and amount arrives after success | Completed without charging again |
| Charge throws or is cancelled by shutdown | Dead-lettered, with no retry |
| Order arrives again while its outcome is unrecorded | Dead-lettered |
| Same order ID with a different amount | Dead-lettered |
| Invalid body, non-positive amount or other message type | Dead-lettered |
| Queue or ledger error | Logged, and the consumer keeps running |

**Before production**
- **The ledger is in memory only.** A restart, or a second instance, can charge an order again. You need a durable `IChargeLedger` with an atomic insert, such as a unique key on order ID, registered in place of `InMemoryChargeLedger`.
- **Temporary gateway failures aren't retried.** The interface can't tell "definitely not charged" from "maybe charged", so someone has to check dead-lettered orders against the gateway. Resending one with the same order ID will be dead-lettered again until its ledger record is cleared, and there's no method for that yet. If your gateway supports idempotency keys, passing the order ID as the key would allow safe automatic retries.

**Assumptions to check**
- Each order is charged only once, ever. If you take partial or repeat payments on one order ID, the deduplication key needs to change.
- This queue carries only `ChargeOrder` messages. If other consumers share it, dead-lettering other types is wrong.
- Messages are processed one at a time. If you run several instances on a shared ledger, a redelivery that arrives while another instance is still charging gets dead-lettered, even if that charge then succeeds.

The new tests cover duplicate orders, a failed charge and invalid JSON. They don't cover shutdown during a charge, amount conflicts or lost locks. I also added a short note about the consumer to the README.
