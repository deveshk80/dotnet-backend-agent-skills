I added `EmailWorker`, a background service that sends pending emails, and registered it in `AddMailer`. `dotnet test` passes (2 of 2), including the existing send test and a new one for a failed send.

**How it works** (`src/Mailer/EmailWorker.cs`)
- It checks for pending emails at startup and then on a 5-second timer, taking up to 50 each time and sending them one at a time.
- If a send fails, the error is logged, that email stays pending for retry, and the rest of the batch still goes out.
- If reading the store fails, it logs the error and tries again on the next tick, so the host keeps running.
- Once a send succeeds, marking it sent isn't cancelled by shutdown, which lowers the chance of sending it twice.

**Limitations to consider before production**
- **Duplicates:** an email can be sent again if marking it sent fails, or the process dies between the two steps. Running more than one instance can also send duplicates, because the store has no way to claim an email.
- **Stuck queue:** failing emails are retried indefinitely. Since the store returns the oldest first, 50 permanently failing emails would block all newer ones. Fixing this needs a change to `IOutgoingEmailStore`, such as an attempt count or a next-retry time.
- **Hung sends:** there's no per-send timeout, so a sender that never returns stalls the worker.
- **Fixed settings:** the interval and batch size are constants. I can make them configurable if you need that.
