Retries with backoff and a per-attempt timeout are in place on the inventory HTTP client. Build is clean and all 6 tests pass (the 2 existing ones plus 4 new ones). Changes are uncommitted.

**What changed**

- **`InventoryRetryHandler.cs` (new):** a `DelegatingHandler` that gives each attempt a 5 s timeout and retries on 502, 503, 504, timeouts, and connection errors. Backoff is exponential (200 ms base, doubled per retry) with equal jitter. Caller cancellation is respected and never retried.
- **`InventoryClientOptions.cs` (new):** `MaxRetries` (3), `InitialBackoff` (200 ms), `AttemptTimeout` (5 s).
- **`InventoryServiceCollectionExtensions.cs`:** `AddInventoryClient` takes an optional `Action<InventoryClientOptions>` and registers the handler. `Program.cs` needs no change.
- **`InventoryClient.cs`:** `ReserveAsync` now sends an `Idempotency-Key` header, generated once per call and reused across retries.

**Decision for you: the reservation key**

The README says `POST /reservations` is only idempotent with an `Idempotency-Key`. Without one, a retry after a 503 could create a second reservation. So I retry GETs unconditionally, and retry POSTs only when they carry a key. `ReserveAsync` always sends one, so checkout reservations are retried safely. This is a small behavioral change: the key is now sent on every reservation. If the Inventory API doesn't actually honor it on 503 responses, retries on reservations are not safe and should be turned off.

**Tests added** (in `InventoryClientTests.cs`)
- Retries a 503 until success.
- Gives up after `MaxRetries` and throws `HttpRequestException`.
- A hung attempt times out and the retry succeeds.
- Reservation retries reuse the same `Idempotency-Key`.

**Not done**
- `Retry-After` headers are not honored, and 429 is not retried.
- Worst-case latency is roughly 4 × 5 s plus backoff, about 21 s, before failing.
- I did not run against the real Inventory API, so the intermittent production behavior is unverified.
