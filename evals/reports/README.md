# Evaluation reports

Every published evaluation, newest first. Raw evidence for each one is under
`attestations/` (linked from each report). Null and negative results are
published like any other.

## Reports

| Date | Report | What it tested | Result |
|---|---|---|---|
| 2026-12-11 | [`project-context-vs-init-2026-12-11.md`](project-context-vs-init-2026-12-11.md) | `project-context` 0.1.0 interview vs Claude Code `/init` on three public .NET repos, 3 tasks each, Sonnet, 18 scored runs (D23) | project-context 24/27 vs `/init` 17/27; wins 2 of 3 projects, ties 1; first batch invalid (`CLAUDE.md` not loaded), re-run |
| 2026-12-09 | [`dotnet-httpclient-lifetime-2026-12-09.md`](dotnet-httpclient-lifetime-2026-12-09.md) | `HttpClient` lifetime skill on the two `HttpClient` probes, Claude Code Haiku, 6 runs (D21) | Price refresh: no skill 1/3, with skill 3/3, skill read 3/3 (development result); churn 3/3 |
| 2026-12-09 | [`probes-2026-12-09.md`](probes-2026-12-09.md) | No-skill probes, round 2 (D20): graceful shutdown and health, caching, SSRF/IDOR, `HttpClient` lifetime; Haiku and Sonnet, 20 runs | Only `HttpClient` lifetime failed (Haiku 2/3 held a client in a singleton worker; Sonnet 0/3); led to D21 |
| 2026-12-08 | [`dotnet-message-consumers-0.1.1-activation-2026-12-08.md`](dotnet-message-consumers-0.1.1-activation-2026-12-08.md) | 0.1.1 description fix: DLQ request (should load) and subject edit (should not), Haiku and Sonnet, 12 runs | DLQ load: Sonnet 0/3 → 3/3, Haiku 0/3 → 0/3; no false loads (0/6) |
| 2026-12-02 | [`dotnet-message-consumers-sonnet-2026-12-02.md`](dotnet-message-consumers-sonnet-2026-12-02.md) | Consumer skill on Sonnet: both probes + the three C1 scenarios, 30 runs (C2) | 15/15 in both arms; Sonnet doesn't need the skill; skill read 9/15, never on the DLQ request |
| 2026-12-01 | [`dotnet-message-consumers-c1-2026-12-01.md`](dotnet-message-consumers-c1-2026-12-01.md) | C1 control scenarios (simplicity, negative activation, DLQ purge), Claude Code Haiku, 18 runs | 18/18 pass in both arms; skill read in 1 of 9 runs, so no effect shown either way |
| 2026-11-29 | [`dotnet-message-consumers-2026-11-29.md`](dotnet-message-consumers-2026-11-29.md) | Consumer skill on the two consumer probes, Claude Code Haiku, 12 runs | No skill 0/6, with skill 6/6 (development result) |
| 2026-11-29 | [`probes-tc-2026-11-29.md`](probes-tc-2026-11-29.md) | No-skill probes: transactions and concurrency | No failures (Haiku 0/6, Sonnet 0/2); no skill |
| 2026-11-29 | [`security-probes-2026-11-29.md`](security-probes-2026-11-29.md) | No-skill security probes (D15) | Haiku and Sonnet 10/10; no skill (D15 deferred) |
| 2026-11-29 | [`probes-2026-11-29.md`](probes-2026-11-29.md) | No-skill probes: consumers, outbox, resilience, workers (B2) | Only message consumers failed (Haiku); led to D14 |
| 2026-11-28 | [`dotnet-di-lifetimes-claude-code-haiku-2026-11-28.md`](dotnet-di-lifetimes-claude-code-haiku-2026-11-28.md) | DI skill, 45-run matrix + held-out v2 on Claude Code Haiku | No difference between arms |
| 2026-11-28 | [`dotnet-di-lifetimes-2026-11-28.md`](dotnet-di-lifetimes-2026-11-28.md) | DI skill, 45-run matrix + 24 activation prompts on VS Code Copilot (manual) | Every arm passed; skill improved explanations, not correctness |

`runs/` holds the per-arm run notes behind the first Copilot report.
`TEMPLATE.md` is the report template.

## Rules

- Publish null, negative and invalid runs.
- Report dev and held-out results separately.
- Never publish a run from conditions that cannot be reproduced.
- Record repository commit, agent and model versions, run counts and cost.
- A development result (tested on the tasks a skill was written against) is
  labelled as one.
- Replace local paths in committed evidence (`~`, `<workspace>`), and check for
  secrets with the validator before committing.
