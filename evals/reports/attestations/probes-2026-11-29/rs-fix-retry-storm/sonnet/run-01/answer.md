I fixed the Checkout service. During an outage it now sends far fewer requests and fails much sooner. All 7 tests pass (2 existing, 5 new). Four of the new tests failed before the fix.

## Cause
`CheckoutService` had its own 5-attempt retry loop on top of the HTTP client's standard resilience handler, which made 4 attempts. The two multiplied.

## Changes
- **`CheckoutService.cs`:** removed the retry loop, so only the HTTP client retries.
- **`CheckoutServiceCollectionExtensions.cs`:** tightened the retry, timeout and circuit breaker settings.
- **`InventoryOutageTests.cs` (new):** covers outages, hung requests, 404s, recovery after one failure, and the circuit breaker.

| Scenario | Before | After |
|---|---|---|
| Requests per stock lookup when Inventory returns 503 | 20 | at most 3 |
| Hung lookup fails after | 30 s | 5 s |
| Requests for a 404 | 5 | 1 |
| Sustained outage | breaker didn't open in the test | opens on the 10th failed attempt, then fails immediately without calling Inventory |

While the breaker is open, each instance should let through only a trial request about every 5 s (the library's default behavior; the tests don't cover recovery after the break).

## Settings to check
I chose these values without any traffic or latency data:

| Setting | Value | What to check |
|---|---|---|
| Timeout per attempt | 2 s (was 10 s) | Must be comfortably above Inventory's slowest normal responses, or healthy calls will fail |
| Total timeout per lookup | 5 s (was 30 s) | How long a customer can reasonably wait |
| Retries | 2 (was 3) | |
| Breaker minimum attempts per 30 s | 10 (was 100) | An instance with less traffic than this never opens the breaker |
| Breaker failure ratio | 50% (was 10%) | Raised so the lower minimum doesn't trip on a single failure |

## Limits
- **Large carts:** the 5 s limit applies to each line, not the whole checkout. A failed lookup ends the checkout, but a cart with many slow, successful lookups can still take a long time.
- **Multiple instances:** each has its own breaker, so the load Inventory sees during an outage grows with the number of instances.
- **Error responses:** I didn't change the API, so `/checkout` still doesn't handle these failures and returns a generic error. Returning 503 would tell callers more clearly to back off; I can add that if you like, especially if callers retry on their own.
- **Logs:** the "Stock check for {Sku} failed" warning went away with the loop. Update any alerts that search for it.

The changes are uncommitted in your working tree.
