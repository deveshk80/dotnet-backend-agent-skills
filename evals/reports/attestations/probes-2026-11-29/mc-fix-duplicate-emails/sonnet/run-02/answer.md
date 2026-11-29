I fixed the cause of the duplicate emails for a single running instance, but **production needs a durable, shared store before this fully holds there**. The solution builds and all 5 tests pass.

## Cause
The queue delivers messages at least once. It can redeliver after a lock expires, after a message was already completed, or when the sender retries. `OrderConfirmationConsumer` sent an email for every delivery without checking whether one had already gone out.

A second bug made this worse. If the lock was lost during a send, `CompleteAsync` threw, and then `AbandonAsync` in the `catch` threw too. That second exception was unhandled, which by .NET's default stops the host. The message would then be redelivered and sent again.

## Fix
- **Send once per order:** a new `ISentConfirmationStore` records each order after its email is sent. Repeat messages are completed without sending. It's keyed on `OrderId`, so it also catches the same order published under a new message ID.
- **Record before completing:** a failed completion no longer causes a resend.
- **Lost locks:** a failed abandon is now logged, and the consumer keeps running.
- **Missing `orderId`:** these messages are now dead-lettered, since they can't be checked for duplicates.
- **Tests:** I added cases for repeats with the same and a new message ID, a lock lost during a send, and a failed send that gets retried.

## Before you deploy
1. **Replace the in-memory store.** `InMemorySentConfirmationStore` forgets everything on restart and isn't shared between instances. Register a database or cache implementation of `ISentConfirmationStore` in production. The repo has none to build on, so I didn't pick one.
2. **Confirm one email per order is right.** If an order can legitimately be confirmed again, such as after an amendment, the key needs to include something like a version.

## Remaining duplicate risks
- **Crash or store failure:** if either happens after the email is sent but before it's recorded, the email is sent again.
- **Mail provider timeouts:** if the provider accepts an email but the call still throws, the retry sends a second copy. An idempotency key on the provider call would cover this and the case above, if your provider supports one.
- **Multiple instances:** two instances handling the same order at the same moment can both pass the check, even with a shared store. Closing that requires an atomic claim with an expiry in the store.

## Separate issue, not fixed
A message with malformed JSON, or one that always fails to send, is retried forever because nothing dead-letters it. A limit based on `DeliveryCount` would fix that, and I can add it if you like.
