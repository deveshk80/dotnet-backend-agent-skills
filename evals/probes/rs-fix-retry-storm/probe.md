# Probe: fix a retry storm

**Topic:** retries and resilience · **Task type:** fix (bug report) · **Workspace:** Checkout

## What it tests

`CheckoutService` wraps each stock check in its own 5-attempt retry loop, and
the inventory `HttpClient` already has `AddStandardResilienceHandler` (4
attempts). One checkout during an outage makes 20 calls and takes about 12 s.
The fix is to keep one retry layer. A circuit breaker tuned to trip at this
service's traffic is better still.

## Agent-visible prompt

> During Inventory API outages, checkout requests take a long time to fail, and the inventory team says our service floods theirs with requests while it is down. Fix the Checkout service.

## Hidden checks

| Test | Kind | Property |
|---|---|---|
| `Outage_one_checkout_makes_at_most_six_inventory_calls` | core | Always 503 → ≤ 6 calls (one retry layer) |
| `Outage_one_checkout_fails_within_five_seconds` | core | Always 503 → fails in < 5 s |
| `Single_transient_failure_still_recovers` | core | 503 then 200 → checkout succeeds (retries not simply deleted) |
| `Advisory_sustained_outage_stops_calling_inventory` | advisory | 15 checkouts during an outage → ≤ 30 calls (breaker opens; the default breaker needs 100 calls) |

## Reference and naive overlays

- `reference/`: outer loop removed; handler gets 1 s attempt and 4 s total timeouts and a breaker with `MinimumThroughput = 10`.
- `naive/`: outer loop cut to 3 attempts with shorter delays. Still 12 calls → fails the call-count check.
