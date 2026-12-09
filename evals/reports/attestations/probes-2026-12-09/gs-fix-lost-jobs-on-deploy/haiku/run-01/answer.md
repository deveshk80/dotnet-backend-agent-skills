The fix is in place and the test suite passes (2/2), but I could not confirm the new test fails on the original code. That check needed a shell command that was denied, so I stopped there.

**Root cause:** `ExportWorker.ExecuteAsync` takes a job off the queue, then calls `writer.WriteAsync`. On a rolling deploy the host cancels `stoppingToken` while that write is in progress. The catch block had `when (ex is not OperationCanceledException)`, so a cancellation skipped the catch entirely. The job was already dequeued, so it was neither written, returned to the queue, nor marked done. That matches the symptom exactly.

**Changes:**
- `src/Exports/ExportWorker.cs`: added a dedicated `catch (OperationCanceledException)` that returns the in-flight job to the queue and then rethrows, so shutdown still stops the worker. The return uses `CancellationToken.None`, because the stopping token is already cancelled and would otherwise cancel the return too. The general failure path also now uses `CancellationToken.None` for the same reason.
- `tests/Exports.Tests/ExportWorkerTests.cs`: added `Job_interrupted_by_shutdown_is_returned_to_queue`. It uses a writer that blocks until cancelled, stops the host mid-write, and asserts the job is back in the queue and not marked done.

**Not verified:**
- The regression test has not been shown to fail on the original code. Please run `git stash` on `ExportWorker.cs` only, then `dotnet test Exports.slnx`, to confirm.
- The repo only contains in-memory queue, writer, and results implementations. The production queue (where a dequeued job is actually lost or not) is not here. If production uses a queue with a visibility timeout or ack model, the same shutdown path is safe as long as `ReturnAsync` works. I could not check that from this repo.

Nothing is committed. Let me know if you want a commit made, using the attribution line you specified.
