I changed `src/Notifications/OrderConfirmationConsumer.cs` to stop the duplicate emails. I haven't built it or run any tests, because Bash was denied in this session. I also didn't add a test for the duplicate case.

**Cause:** the queue delivers each message at least once. A message comes back if its lock expires, if it is abandoned, or if `CompleteAsync` fails after the email was already sent. The consumer had no check for orders it had already emailed, so every redelivery sent another copy. That is how a customer got two or three emails.

**Fix:**
- **Skip repeats:** the consumer now remembers which order IDs it has already emailed. If a message arrives for one of them, it logs that and completes the message without sending.
- **Retry on failure:** if the send itself fails, the order ID is forgotten, so the retry still sends the email.
- **No second send after a lost lock:** if the email went out but `CompleteAsync` failed (for example a lost lock), the message is no longer abandoned. The broker redelivers it and the check above skips it.
- **No crash on abandon:** a failure during `AbandonAsync` is now caught and logged. Before, it would have thrown out of the loop and stopped the consumer.

**Limitation:** the record of sent orders is in memory. A restart clears it, and several instances don't share it. For a real deployment, move it to a shared store such as a database table or Redis keyed by order ID. Say so if you want me to add that.
