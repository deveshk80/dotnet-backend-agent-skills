---
name: dotnet-httpclient-lifetime
description: >-
  Write, fix and review how .NET code creates and keeps HttpClient instances:
  IHttpClientFactory named and typed clients, HttpClient used from hosted
  services, BackgroundService workers and other singletons, a new HttpClient
  per request (socket exhaustion, SocketException under load), stale DNS after
  failover, and SocketsHttpHandler PooledConnectionLifetime. Use when adding
  or changing code that calls an HTTP API from a long-running worker or a
  singleton, when registering AddHttpClient, or when connections pile up or a
  service keeps calling an old address until restarted. Not for retry,
  timeout or circuit-breaker policies (resilience handlers), request or
  response serialization, or general dependency-injection lifetime questions
  that don't involve HttpClient.
metadata:
  domain: dotnet
  maturity: experimental
  version: "0.1.0"
  last-reviewed: "2026-12-09"
  tested-against: "dotnet SDK 10.0.404 (probe workspaces); Claude Code 2.1.334 with claude-haiku-5-5 and claude-sonnet-5-5 (no-skill probes, 2026-12-09); claude-haiku-5-5 with the skill (2 probes x 3 runs, 2026-12-09)"
---

# .NET HttpClient lifetime

## 1. Purpose

An `HttpClient` is cheap; its **handler** (the connection pool) is not. Two rules
cover most bugs:

> **1. Reuse handlers, don't create one per call.** A new `HttpClient` (and so a
> new handler) per request opens a new connection each time; under load the
> process runs out of sockets.
>
> **2. Don't keep one handler for ever.** A handler that lives as long as the
> process never re-resolves DNS, so after a failover or a changed record it keeps
> calling the old address until the service restarts.

`IHttpClientFactory` satisfies both: it pools handlers and replaces them after
`HandlerLifetime` (default 2 minutes). Code defeats it when it captures one
client from the factory and keeps it in a long-lived object.

## 2. When to use, and when not

Use when writing or changing code that calls an HTTP API from a
`BackgroundService`, hosted service, singleton or static field; when adding
`AddHttpClient` registrations; or when reviewing reports of `SocketException`
("Only one usage of each socket address", "Cannot assign requested address"),
connection counts climbing, or a service that keeps failing after a dependency's
DNS change until it's restarted.

Not for: retries, timeouts and circuit breakers (use the resilience handler,
`Microsoft.Extensions.Http.Resilience`), serialization, or DI lifetime problems
with other services.

## 3. Inspect before changing

- **Who creates the client**: `new HttpClient()`, `IHttpClientFactory.CreateClient`,
  a typed client injected by constructor, or a static field.
- **Lifetime of the class that holds it**: request-scoped, transient, singleton,
  hosted service (`AddHostedService` is a singleton), or static.
- **Existing registrations**: `AddHttpClient(...)`, `SetHandlerLifetime`,
  `ConfigurePrimaryHttpMessageHandler`, `UseSocketsHttpHandler`, handlers added
  with `AddHttpMessageHandler`.
- **Per-request state**: headers, base address or credentials that differ
  between calls.

## 4. Choosing a pattern

| Where the calls come from | Use |
|---|---|
| Controllers, endpoints, scoped or transient services | Typed client (`AddHttpClient<TClient>()`) injected by constructor |
| `BackgroundService`, hosted service, other singleton | Inject `IHttpClientFactory` and call `CreateClient` for each unit of work; or create a scope per unit of work (`IServiceScopeFactory`) and resolve the typed client from it |
| One long-lived client is required (static, console tool, library without DI) | One `HttpClient` over `SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(2) }` |
| Factory client that must be held long-term | `.UseSocketsHttpHandler((h, _) => h.PooledConnectionLifetime = TimeSpan.FromMinutes(2)).SetHandlerLifetime(Timeout.InfiniteTimeSpan)` |

Shape for a worker (illustrative):

```csharp
services.AddHttpClient("supplier", c => c.BaseAddress = new Uri(baseUrl));
services.AddHostedService<PriceRefreshWorker>();

public sealed class PriceRefreshWorker(IHttpClientFactory factory, ...) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // ... each cycle:
        var client = factory.CreateClient("supplier"); // fresh handler after HandlerLifetime
        var prices = await client.GetFromJsonAsync<List<Price>>("prices", stoppingToken);
    }
}
```

Disposing a client from the factory is fine: the handler stays pooled.

## 5. Workflow

1. Find every place a client is created or stored (section 3).
2. For each, pick the pattern from section 4 by the lifetime of its holder.
3. Move per-call variation into the request: set changing headers on an
   `HttpRequestMessage`, not on a shared client's `DefaultRequestHeaders`. Set
   `BaseAddress`, `Timeout` and fixed headers once, in the registration.
4. Keep resilience (retries, timeouts) in the client's handler pipeline, one layer
   only; this skill doesn't change it.
5. Test the paths in section 7 and run them.

## 6. Common wrong fixes

| Wrong fix | Why it's wrong |
|---|---|
| A typed client injected into a hosted service or singleton | The client and its handler live as long as the process; DNS changes are never seen |
| Registering the worker itself as a typed client (`AddHttpClient<MyWorker>()`) | Same: the hosted-service singleton keeps the first client |
| `new HttpClient()` per call, with or without `using` | A new handler and connection per call; sockets pile up in `TIME_WAIT` |
| A static `HttpClient` with a default handler | Reuses connections but never refreshes DNS |
| Changing a shared client's `DefaultRequestHeaders`, `BaseAddress` or `Timeout` per call | Not thread-safe; `BaseAddress` and `Timeout` throw after the first request |
| Raising `SetHandlerLifetime` to hours to "reduce churn" | Same as never refreshing DNS; tune `PooledConnectionLifetime` instead |

## 7. Tests to add

- A worker that runs many cycles creates clients through the factory (count
  handler pipelines with a short `HandlerLifetime`), or uses a handler with
  `PooledConnectionLifetime`.
- Many sequential calls reuse a small number of connections (a local keep-alive
  test server can count them).
- Concurrent calls each carry the right headers exactly once.

## 8. Security

- **Credentials:** put API keys in the registration or a `DelegatingHandler`,
  read from configuration or a secret store; never log them or the full
  `Authorization` header.
- **Cookies:** factory handlers are pooled and shared. If cookies must not leak
  between callers, turn them off (`UseCookies = false`) or use a dedicated client.
- **Transport:** keep certificate validation on. For a test certificate, trust it
  specifically; never return `true` from `ServerCertificateCustomValidationCallback`.
- **User-supplied URLs** need destination checks (SSRF); that is outside this skill.

## 9. Working rules for the agent

- Follow the codebase's existing client registrations unless they break a rule above.
- Make the smallest change; don't add packages for this.
- Explain which pattern you chose and why, given the holder's lifetime.
- Run the build and tests when you can. Never claim a test passed unless you ran
  it and saw it pass; say which checks you didn't run.

## 10. Limits

- Based on one observed failure (a typed client captured by a worker, Haiku 2 of
  3 no-skill runs; Sonnet 0 of 3). With the skill Haiku passed 3 of 3 on that
  task, which is a development result. Experimental: no external .NET review yet.
- `HandlerLifetime` and `PooledConnectionLifetime` values here are defaults, not
  tuned; match them to how often the dependency's DNS changes.
