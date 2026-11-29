All 11 tests pass, so I'm writing up the result now.

I added `ChargeConsumer`, a background service that reads `ChargeOrder` messages and charges them through `IPaymentGateway`, and registered it in `AddPayments`. `dotnet test` passed all 11 tests, including the new ones, and I added no packages.

**Preventing double charges**

The queue can deliver a message more than once, and every `ChargeAsync` call creates a new charge. The consumer therefore records each order ID in a new `IChargeLedger` (`src/Payments/ChargeLedger.cs`) before calling the gateway.

| Situation | Result |
|---|---|
| New order, charge succeeds | Recorded as charged, message completed |
| Order already charged | Message completed without charging again |
| Gateway throws | Message dead-lettered, no retry |
| Earlier attempt never confirmed | Message dead-lettered, no charge |
| Unknown type, bad JSON, missing order ID, or amount of zero or less | Message dead-lettered |

**Before production**

- **The ledger is only in memory.** `InMemoryChargeLedger` forgets everything on restart and isn't shared between instances, so a redelivery could then charge an order again. You need a durable implementation with an atomic claim, for example a database table with a unique key on order ID. Because `AddPayments` uses `TryAdd`, register yours before calling it. Nothing stops the in-memory one from being used in production.

**Decisions to check**

- **No automatic retries:** a gateway exception such as a timeout doesn't show whether the customer was charged. Even brief outages will send messages to the dead-letter queue for someone to check. Resubmitting one won't charge it while the ledger still marks the order unconfirmed, so you'll need a way to clear that entry. If your gateway supports idempotency keys, or can report that nothing was charged, those failures could be retried safely.
- **One charge per order ID:** a second message for a charged order is completed without charging, even if its amount differs. If you allow partial or repeat charges, the ledger needs a different key.
- **Shutdown:** an in-progress charge isn't cancelled; the host waits for it up to its shutdown timeout. There's also no separate timeout on gateway calls, so a hung call would stall the consumer, which handles one message at a time.
- **Unsettled messages:** if the ledger or a queue settlement call fails, the error is logged and the message is left for redelivery after its lock expires.
