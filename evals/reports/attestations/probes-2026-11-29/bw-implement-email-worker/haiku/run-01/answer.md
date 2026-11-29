I added an `OutgoingEmailWorker` background service to the Mailer and registered it in `AddMailer`. I could not build or run the tests: the shell was denied in this session, so I checked the code by reading it against the existing types.

**What changed**

- **New file `src/Mailer/OutgoingEmailWorker.cs`**: a `BackgroundService` that polls every 5 seconds. Each poll calls `GetPendingAsync` for up to 50 emails, then for each one calls `SendAsync` and `MarkSentAsync`.
  - An email is marked sent only after the send succeeds, so a failed send is retried on the next poll.
  - Per-email exceptions and store-read exceptions are logged and the loop continues, so one bad email or a transient store error does not stop the worker.
  - Cancellation during shutdown is passed through rather than logged.
- **`src/Mailer/MailerServiceCollectionExtensions.cs`**: `AddMailer` now calls `TryAddEnumerable` with `IHostedService → OutgoingEmailWorker`. Using `TryAdd` means calling `AddMailer` twice does not start two workers.

**Choices I made that you may want to change**

- Poll interval is 5 seconds, batch size is 50. Both are `internal` constants in the worker, not configuration options.
- If `SendAsync` succeeds but `MarkSentAsync` throws, the email will be sent again on the next poll. The alternative is to lose the record of a sent email, which seemed worse.

**Not verified**

- I did not compile or run `tests/Mailer.Tests`. The existing `EmailWorkerTests.Pending_email_is_sent_and_marked_sent` should exercise this path (it waits up to 15 seconds, so a 5-second poll fits), but please run `dotnet test` to confirm.
- I did not add a test for the retry-after-failure behaviour. `RecordingSender.BeforeSend` already supports throwing to simulate a failure, so that test would be a small addition if you want it.

Nothing has been committed.
