The fix is in place and the tests pass, but I couldn't confirm that the new test fails on the original code. I tried to stash the worker change to check, and that Bash call was denied, so I left it alone.

**The bug:** `ImportWorker.ExecuteAsync` had no error handling. `CsvProductParser.Parse` throws `FormatException` on a bad line. That exception escaped the loop and ended the background service, so nothing imported until a restart.

**The change** (`src/Catalog.Import/ImportWorker.cs`):
- Per-file processing moved into `ImportFileAsync`.
- `FormatException` (malformed data): log a warning and call `inbox.MarkFailedAsync` with the parser's message. The file moves to the failed folder for review, and the worker continues with the next file. Retrying a malformed file would never succeed, so this is the right outcome.
- Any other exception (for example, a store outage): log an error and leave the file pending so the next poll retries it. Cancellation still propagates normally.
- The parse runs fully before any upsert, so a malformed file never partially imports. I kept that ordering on purpose.

**Test** (`tests/Catalog.Import.Tests/ImportWorkerTests.cs`): added `Malformed_file_is_marked_failed_and_later_files_still_import`. It queues a bad file followed by a good one, then checks that the bad file lands in `Failed`, the good file is imported, and no products from the bad file are stored.

**Results:** `dotnet test tests/Catalog.Import.Tests` passes: 3 of 3 (the two existing tests plus the new one).

**Not verified:** that the new test fails without the fix. Running that check needs a temporary revert of the worker file, which was denied. You can check it yourself by stashing `ImportWorker.cs` and running the tests; the new test should fail.

**Not changed:** `GetPendingAsync` failures are still unhandled and would still stop the worker. The request was about bad files, so I left that alone. Wrapping the whole poll iteration in a try/catch would cover it if you want that too.
