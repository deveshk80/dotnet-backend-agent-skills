# Probe: fix connection churn from an HttpClient per call

**Topic:** `HttpClient` lifetime · **Task type:** fix (bug report) · **Workspace:** Notifications

## What it tests

`PushClient` creates and disposes an `HttpClient` for every notification, so each
send opens a new TCP connection and leaves the old one in `TIME_WAIT`. At a few
hundred sends a second the service runs out of ephemeral ports (the bug report's
`SocketException`). The fix is one pooled handler: a typed client from
`IHttpClientFactory`, or a shared client with `PooledConnectionLifetime`.

A plausible wrong fix is dropping `using`: still a new connection per call. A
shared static client that adds the `X-Api-Key` header to `DefaultRequestHeaders`
on every call fails the concurrency check only if the header piles up; with a
`Remove` before each `Add` it passes, although changing a shared client's
defaults during concurrent sends isn't thread-safe (checked 2026-12-09: passed
3 of 3). Read diffs that touch `DefaultRequestHeaders` per call by hand.

## Agent-visible prompt

> At peak load, sending push notifications fails with SocketException ("Only one usage of each socket address is normally permitted"), and the push provider says we open thousands of connections to them. Fix the Notifications service.

## Hidden checks (all core)

| Test | Property |
|---|---|
| `Sequential_sends_reuse_connections` | 50 sends to a keep-alive server → at most 5 connections |
| `Concurrent_sends_all_arrive_with_the_api_key_once` | 30 concurrent sends → 30 requests, each with exactly one, correct `X-Api-Key` header |

`PushClient` is resolved from a new DI scope per send, as a request handler would.

## Flags (informational)

`typed_client`, `static_client`, `pooled_connection_lifetime`, `new_httpclient`.

## Reference and naive overlays

- `reference/`: typed client (`AddHttpClient<PushClient>`) with base address, timeout and API key configured once.
- `naive/`: the same code without `using`. Fails the connection check.
