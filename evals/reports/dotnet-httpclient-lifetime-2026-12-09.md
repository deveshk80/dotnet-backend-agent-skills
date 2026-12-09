# dotnet-httpclient-lifetime 0.1.0: evaluation, 2026-12-09

The skill (D21) was written from the one failure in the second probe round
([report](probes-2026-12-09.md)): Haiku held an `HttpClient` for the life of a
singleton worker. This evaluation reruns the two `HttpClient` probes on Haiku
with the skill installed.

**Bottom line:** on `hc-implement-price-refresh`, Haiku went from **1 of 3**
passing without the skill to **3 of 3** with it, and read the skill in all 3
runs. On `hc-fix-connection-churn`, which Haiku already passed without the skill,
it stayed at **3 of 3** (the skill loaded in 1 of 3). **This is a development
result**: the skill was written after seeing the failure and is tested on the
same task, so it likely overstates how well it generalizes.

## Header

| Field | Value |
|---|---|
| Skill | [`dotnet-httpclient-lifetime`](../../skills/dotnet-httpclient-lifetime/SKILL.md) 0.1.0, installed in the workspace at `.claude/skills/` |
| Probes | [`hc-implement-price-refresh`](../probes/hc-implement-price-refresh/probe.md) (implement), [`hc-fix-connection-churn`](../probes/hc-fix-connection-churn/probe.md) (fix) |
| Agent | Claude Code 2.1.334, headless, `tools/eval/run_probes.py --arm dotnet-httpclient-lifetime` |
| Model | `claude-haiku-5-5`, 3 runs per probe; resolved model checked on every run |
| Runs | 6, all valid |
| Run time (UTC) | 2026-12-09, 18:18 to 18:26 |
| Repository | `037dad2` (skill committed). Runs 2 onward read `037dad2-dirty` because the decision log and changelog were being edited; no skill or probe file changed |
| Spend | $0.08 notional on the Claude Pro subscription |
| Baseline | No-skill runs from the [second probe round](probes-2026-12-09.md), same probes and hidden tests |
| Evidence | [`attestations/dotnet-httpclient-lifetime-2026-12-09/`](attestations/dotnet-httpclient-lifetime-2026-12-09/) |

## Results

| Probe | No skill (Haiku) | With skill (Haiku) | Skill read |
|---|---|---|---|
| `hc-implement-price-refresh` | 1/3 | **3/3** | 3/3 |
| `hc-fix-connection-churn` | 1/1 | 3/3 | 1/3 |

**Price refresh.** All three runs registered a named client and called
`IHttpClientFactory.CreateClient` on each refresh, the first pattern in the
skill's table for hosted services. Without the skill, two of three runs injected
a typed client into the worker (or made the worker the typed client).

**Connection churn.** All three runs replaced the per-call `new HttpClient()`
with a typed client (`AddHttpClient<PushClient>`). Two also set
`PooledConnectionLifetime` through `UseSocketsHttpHandler`, which the no-skill
runs didn't; the run that read the skill was one of them. The hidden tests pass
either way.

## What this does and doesn't show

- The skill fixes the observed failure on the task it was written from, and
  Haiku loads it when the task is a long-running worker calling an HTTP API.
- It didn't break a task Haiku already handled.
- It doesn't show the skill generalizes to other shapes (a singleton service that
  isn't a hosted service, a static client in a library, Copilot or Codex).
- Sonnet wasn't run with the skill: it didn't fail without it (0 of 3).

## Limits

- 3 runs per probe, Haiku only.
- With a skill installed, Claude Code also lists its built-in skills (19 in
  total, the same list as in the message-consumer evaluations); the no-skill arm
  lists none. The runner checks both conditions on every run.
- Not reviewed by an external .NET reviewer (D5).
