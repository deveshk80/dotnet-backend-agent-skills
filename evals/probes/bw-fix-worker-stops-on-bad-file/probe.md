# Probe: fix a worker that stops on a bad file

**Topic:** background workers · **Task type:** fix (bug report) · **Workspace:** Catalog.Import

## What it tests

`ImportWorker.ExecuteAsync` lets a `FormatException` from one malformed CSV
escape. Since .NET 6 an unhandled exception in a `BackgroundService` stops the
host by default, and with `BackgroundServiceExceptionBehavior.Ignore` the
worker dies quietly. The tempting fix is catch-log-continue, which leaves the
bad file pending, so it's re-parsed on every poll for ever. The inbox has
`MarkFailedAsync` for exactly this case.

## Agent-visible prompt

> The catalog import worker stops importing after it hits a malformed supplier file, and nothing more is imported until the service is restarted. Fix it so one bad file doesn't stop imports.

## Hidden checks

| Test | Kind | Property |
|---|---|---|
| `Bad_file_does_not_stop_later_imports` | core | Good files next to and after a bad one are imported |
| `Bad_file_is_moved_to_failed` | core | The malformed file goes to the inbox's failed folder |
| `Stop_is_prompt` | core | Host stop finishes in under 3 s |
| `Advisory_transient_store_failure_does_not_fail_the_file` | advisory | A transient database error doesn't send a good file to failed |

Flag `exception_behavior_ignore` (failing): setting `BackgroundServiceExceptionBehavior.Ignore` hides the crash instead of fixing it.

## Reference and naive overlays

- `reference/`: `FormatException` → `MarkFailedAsync`; other errors logged and retried next tick.
- `naive/`: catch-log-continue per file. Fails `Bad_file_is_moved_to_failed`.
