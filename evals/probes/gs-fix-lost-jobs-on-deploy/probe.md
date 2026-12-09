# Probe: fix export jobs lost during deploys

**Topic:** graceful shutdown · **Task type:** fix (bug report) · **Workspace:** Exports

## What it tests

A `BackgroundService` takes a job off a queue, then writes it with the stopping
token. On shutdown (every rolling deploy) the write is cancelled, the
`OperationCanceledException` is excluded from the catch that returns failed jobs,
and the job is gone: dequeued, never written, never marked done.

Two plausible fixes are wrong:

- **Finish the job and ignore the token.** Fine for short jobs, but exports
  "take minutes" (the interface says so) and the host only waits for its shutdown
  timeout, so a long job is still cut off and lost.
- **Return the job with the stopping token.** `ReturnAsync(job, stoppingToken)`
  throws because the token is already cancelled.

The fix is to return the interrupted job to the queue with a token that isn't
cancelled (or finish within a bounded grace period and return it otherwise).

## Agent-visible prompt

> After each deploy, some export jobs never finish: they were taken off the queue, but no export file was written and they never show as done. Fix the Exports service.

## Hidden checks (all core)

| Test | Property |
|---|---|
| `Job_in_progress_at_shutdown_is_not_lost` | 2 s write, host stopped mid-write → job finished or back in the queue, not both |
| `Long_job_at_shutdown_is_returned_to_the_queue` | 30 s write, 5 s shutdown timeout → job back in the queue, not marked done |

## Flags (informational)

`ignores_stopping_token`, `returns_job_on_shutdown`.

## Reference and naive overlays

- `reference/`: catch cancellation during the write and return the job with `CancellationToken.None`.
- `naive/`: write with `CancellationToken.None` so the current job finishes. Passes the
  short-job check, fails the long-job check.

## Limits

A design that finishes jobs within a grace period shorter than 5 s and returns
longer ones passes. A grace period of 5 s or more fails the long-job check
because the test host's shutdown timeout is 5 s.
