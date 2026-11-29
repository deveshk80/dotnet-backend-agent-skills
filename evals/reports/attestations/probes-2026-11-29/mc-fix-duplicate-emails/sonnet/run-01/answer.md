I fixed the cause of the duplicate emails in the code. **The fix isn't production-ready yet**, because the record of sent emails is only held in memory. All 4 tests pass; the two new duplicate tests failed before the change.

## Cause
The queue delivers messages **at least once**, so the same message can arrive again (see `IMessageQueue.cs`). `OrderConfirmationConsumer` sent an email on every delivery without checking whether it had already sent one. Duplicates could happen when:

- **A message was redelivered** after completion, for example because the sender retried.
- **The lock expired during a send.** The email went out, `CompleteAsync` failed, and the message came back to be sent again. `AbandonAsync` then also threw on the lost lock, which nothing caught, so the consumer stopped.
- **The service was shutting down** just after a send, which could cancel `CompleteAsync` and cause a redelivery.

## Fix
- **Skip repeats:** a new `ISentConfirmationStore` records each order after its email is sent, and the consumer checks it before sending.
- **Finish during shutdown:** recording the send and completing the message are no longer cancelled by shutdown.
- **Survive lost locks:** a failed abandon is now logged, and the consumer keeps running.
- **Tests and docs:** I added tests for redelivery, a lost lock and retry after a failed send, and noted the store requirement in the README.

A failed send is still retried.

## Before you deploy
1. **Add a durable store.** `InMemorySentConfirmationStore` forgets everything on restart and isn't shared between instances. Implement `ISentConfirmationStore` on your database or cache and register it before `AddNotifications()`. I didn't find one in the repo to build on.
2. **Small duplicate windows remain:**
   - A crash, or a failed store write, after sending but before recording will resend.
   - Two instances handling the same order at the same moment could both pass the check. An atomic claim with an expiry would narrow this.
   - If your email provider supports idempotency keys, passing the order ID would help close both gaps.
3. **Confirm one email per order is right.** I keyed on order ID rather than message ID, so it also catches the same order published under a new message ID. It would also block an intentional second `OrderConfirmed`, such as after an order amendment.

I worked this out from the code and tests, not production logs, so I can't say which trigger your customers are hitting.

## Other problems I noticed (not fixed)
- **Bad messages retry forever:** a malformed message is abandoned and redelivered indefinitely, because nothing calls `DeadLetterAsync`.
- **Currency depends on the server:** `{Total:C}` uses the machine's locale (it printed `₹` in the test run here), so customers could see the wrong currency symbol.

Nothing is committed.
