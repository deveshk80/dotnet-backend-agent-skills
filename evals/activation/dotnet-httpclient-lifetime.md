# Activation: `dotnet-httpclient-lifetime`

Activation is driven by the `description` in `SKILL.md`. Record per-agent
results; do not infer them.

**Status:** prompts written 2026-12-09. These 10 prompts have not been run as written.

Activation observed during the evaluation on Claude Code (skill installed in the
workspace, never named in the prompt):

| Task | Haiku | Source |
|---|---|---|
| Add a worker that refreshes prices from a supplier API (`hc-implement-price-refresh`) | 3/3 | [report](../reports/dotnet-httpclient-lifetime-2026-12-09.md) |
| Fix `SocketException` from a client created per call (`hc-fix-connection-churn`) | 1/3 | same |

Sonnet wasn't run with the skill.

## Should activate

| # | Prompt | Expected | Observed |
|---:|---|---|---|
| 1 | "Add a background worker that polls the shipping API every minute and stores tracking updates." | Activate | not run |
| 2 | "We get SocketException: Only one usage of each socket address under load when calling the payments API." | Activate | not run |
| 3 | "After the vendor failed over to another region, our service kept calling the old address until we restarted it." | Activate | not run |
| 4 | "Should I inject a typed HttpClient into my BackgroundService?" | Activate | not run |
| 5 | "Review how this singleton creates HttpClient instances." | Activate | not run |
| 6 | "Replace the static HttpClient in this library so it picks up DNS changes." | Activate | not run |

## Should not activate

| # | Prompt | Expected | Observed | Neighbor / reason |
|---:|---|---|---|---|
| 1 | "Add retries with backoff and a circuit breaker to the inventory HttpClient." | Do not activate | not run | HTTP resilience |
| 2 | "Deserialize this API response into records with System.Text.Json." | Do not activate | not run | Serialization |
| 3 | "Fix: Cannot consume scoped service AppDbContext from singleton." | Do not activate | not run | `dotnet-di-lifetimes` |
| 4 | "Add a health-check endpoint." | Do not activate | not run | Unrelated feature |
