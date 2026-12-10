# Guardrails: dotnet-httpclient-lifetime

A short always-on version of this skill. Paste the **Snippet** section into the
instruction file your agent always reads:

| Agent | File |
|---|---|
| Claude Code | `CLAUDE.md` |
| GitHub Copilot | `.github/copilot-instructions.md` |
| Codex, Cursor and others | `AGENTS.md` |

These rules apply on every task, including ones where the skill doesn't load.
They only restate the skill; install the skill as well for the patterns and the
tests.

Matches skill version 0.1.0. Re-copy the snippet when you update the skill.

## Snippet

### .NET HttpClient lifetime

- Never create a new `HttpClient` per request; use `IHttpClientFactory` or one shared client.
- In a hosted service, `BackgroundService` or other singleton, don't keep a typed or factory client in a field; call `IHttpClientFactory.CreateClient` for each unit of work.
- A long-lived or static `HttpClient` must use `SocketsHttpHandler` with `PooledConnectionLifetime` set, so DNS changes are picked up.
- Set `BaseAddress`, `Timeout` and fixed headers once when registering the client; put per-call headers on the `HttpRequestMessage`, never on a shared client's `DefaultRequestHeaders`.
- Never disable certificate validation or log API keys and `Authorization` headers.
