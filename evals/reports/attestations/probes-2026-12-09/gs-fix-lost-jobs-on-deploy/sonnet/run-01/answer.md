I fixed the lost exports in `src/Exports/ExportWorker.cs`. I didn't add a test for the shutdown case, so the fix isn't tested. The existing test suite passes (1 test).

**Cause:** A deploy stops the host, which cancels the worker's token. Any export being written at that moment threw `OperationCanceledException`. The worker deliberately didn't catch that exception, so the job was never returned to the queue. It had already been taken off, so it was lost.

**Changes:**
- If cancellation happens during an export, the worker now puts the job back at the front of the queue and then rethrows so shutdown continues normally.
- The existing failure path used to return failed jobs to the queue using the same cancelled token. That could fail during shutdown and lose the job. Both paths now return the job with `CancellationToken.None`.

**Remaining risk:** If the host's shutdown timeout is shorter than the time needed to hand the job back, the job could still be lost. With the real queue, handing the job back should be quick. A job whose process is killed outright still won't be recovered. Fixing that would need the queue to use leases or acks, which I didn't change.
