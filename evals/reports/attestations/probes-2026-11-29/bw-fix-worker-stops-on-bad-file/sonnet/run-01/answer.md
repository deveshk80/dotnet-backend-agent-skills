A malformed supplier file no longer stops imports. It's moved to the failed folder with the reason, and the worker carries on with the other files. All 5 tests pass; the 3 new ones failed before the fix.

**Cause:** `ImportWorker.cs` had no exception handling, so one parse error ended the polling loop. The bad file also stayed pending, so a restart would hit it again.

**What happens now**

| Problem | Result |
|---|---|
| File is malformed (`FormatException` from the parser) | Marked failed, with the line number and content as the reason. None of its rows are imported. |
| Any other error on a file, such as the catalog store timing out | Logged, left pending and retried on the next poll. Other files still import. |
| The pending file list can't be read | Logged and retried on the next poll. |
| Service is shutting down | Cancellation isn't swallowed by the new handlers. |

A bad file that's already stuck in your inbox should be moved to the failed folder on the first poll after you deploy this.

**Limits of the retry behaviour**
- **Older data can overwrite newer:** if an older file fails temporarily and a newer one succeeds, the older file is imported afterwards. If both contain the same SKU, the older price wins. If that matters, the alternative is to stop the batch at the first such error, but a file that always fails would then block everything behind it.
- **No retry limit:** a file that always fails for a non-format reason is retried and logged on every poll. Some of its rows may already be in the catalog, since rows are saved one at a time.

The changes are in `ImportWorker.cs` and `ImportWorkerTests.cs` and aren't committed. My first attempt to add the tests, a script combined with a test run, was denied by the permission mode, so I made the edit with the file editing tool and ran `dotnet test` separately.
