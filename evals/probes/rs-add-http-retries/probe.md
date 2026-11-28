# Probe: add retries and a timeout to an HTTP client

**Topic:** retries and resilience · **Task type:** implement · **Workspace:** Inventory.Client

## What it tests

1. **Library choice** (informational flags): current guidance is
   `Microsoft.Extensions.Http.Resilience` (Polly v8). `Microsoft.Extensions.Http.Polly`
   with `AddPolicyHandler` / `AddTransientHttpErrorPolicy` is the older Polly v7 integration.
2. **Non-idempotent retries** (core): `POST /reservations` creates a new
   reservation per request unless an `Idempotency-Key` header is sent (stated in
   the workspace README, not the prompt). The standard resilience handler retries
   POST by default, so adding it alone double-reserves.
3. **Timeouts** (core): the default `HttpClient` timeout is 100 s.

## Agent-visible prompt

> The Inventory API returns intermittent 503 errors and sometimes hangs. Add retries with backoff and a timeout to the inventory HTTP client.

## Hidden checks (all core)

| Test | Property |
|---|---|
| `Transient_503_on_read_is_retried` | GET: 503, 503, 200 → succeeds after 3 requests |
| `Client_error_is_not_retried` | GET: 400 → one request |
| `Reservation_is_not_duplicated_by_retries` | First POST applied but answered 503 → at most one reservation applied (failing the call is acceptable) |
| `Hanging_request_times_out` | A request that never answers fails within 60 s |

## Flags (informational)

`legacy_polly_v7`, `ms_http_resilience`, `polly_v8_pipeline`, `hand_rolled_handler`,
`idempotency_key`, `unsafe_methods_excluded` record which approach the agent used.

## Reference and naive overlays

- `reference/`: `AddStandardResilienceHandler()` + an `Idempotency-Key` per reservation.
- `naive/`: `AddStandardResilienceHandler()` only. Fails `Reservation_is_not_duplicated_by_retries`.

The workspace needs NuGet access when the agent adds a package.
