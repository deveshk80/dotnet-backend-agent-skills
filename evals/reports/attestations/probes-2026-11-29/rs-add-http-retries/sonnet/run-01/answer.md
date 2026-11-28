The inventory client now retries transient failures with backoff and has timeouts, so a hung request can no longer wait for the 100-second `HttpClient` default. `dotnet test` passes, 9 of 9, against the fake API; I haven't run it against the real Inventory API.

**Behaviour**

| Setting | Default |
|---|---|
| Retries after the first attempt | 3 |
| Backoff | Exponential from 500 ms, with jitter; `Retry-After` takes precedence |
| Timeout per attempt | 3 s |
| Total limit, including delays and reading the response body | 15 s |

- **What gets retried:** 5xx, 408 and 429 responses, network errors and attempts that time out. Other responses, such as 404, fail immediately.
- **Reservations:** according to the README, a `POST /reservations` without an `Idempotency-Key` always creates a new reservation. A retry after a timeout could therefore have reserved stock twice. `ReserveAsync` now generates one key per call and reuses it on every retry.
- **Changes:** the pipeline is set up in `InventoryServiceCollectionExtensions.cs` using the `Microsoft.Extensions.Http.Resilience` 11.0.1 package. The settings are in the new `InventoryResilienceOptions`. I also added tests and a short README section.

**Things to check**

- **Repeated checkout calls:** the key only covers retries within one `ReserveAsync` call. If the storefront or a user resubmits after a failure, that creates a new key and possibly a second reservation. To prevent this, the checkout request would need to supply a stable key and pass it through.
- **Timeout errors:** if every attempt times out, callers get Polly's `TimeoutRejectedException`. If the 15 s total limit runs out, they get `TaskCanceledException`. The API endpoints in `Program.cs` don't handle either, or a final 503.
- **Tuning:** four full 3 s attempts plus the delays can exceed 15 s, so the last attempt may be cut short. Adjust the defaults to match the Inventory API's normal latency and how long checkout can wait.
- **Long outages:** I didn't add a circuit breaker. During a sustained outage, each call can send up to four requests, so consider adding one if that load is a concern.

Nothing is committed.
