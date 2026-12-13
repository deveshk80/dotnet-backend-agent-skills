# Roadmap

**Revised 2026-11-28 around one goal: other developers can install these skills
and get real problems solved by their coding agents.** Evidence stays central,
but as the way to show a skill helps, not as the product.

This page is the active plan. `IMPLEMENTATION_PLAN.md` still holds the detailed
standards (skill format, quality checklist, evaluation protocol, security), and
its task tables are historical for Phases 0–1. Where the two disagree on
sequencing, this page wins.

## Where we are

> **v0.2.0 released (2026-11-29):** two skills, public and installable from
> the Claude Code plugin marketplace (pinned to `v0.2.0`) or by copying the
> skill folder. **v0.2.1 (2026-12-01)** adds an Agent Plugins manifest
> (`plugin.json`) so the Copilot CLI can install it; skill content is unchanged. **v0.2.2 (2026-12-09)** ships `dotnet-message-consumers` 0.1.1 (description now covers dead-letter-queue requests) and moves the Claude Code marketplace pin to `v0.2.2`. **v0.3.0 (2026-12-10)** adds a third skill, `dotnet-httpclient-lifetime` 0.1.0 (D21), from the second probe round (D20), and moves the pin to `v0.3.0`; [released](https://github.com/deveshk80/dotnet-backend-agent-skills/releases/tag/v0.3.0) and installed from GitHub in a clean config. **v0.4.0 (2026-12-12)** adds `project-context` 0.1.1 (D23), a user-run interview that writes a project's `AGENTS.md`, after it beat Claude Code's `/init` 24/27 to 17/27 on three public repositories, and moves the pin to `v0.4.0`. Phase A is done. In Phase C, C1 and C3 are done for `dotnet-message-consumers`, and C2's Sonnet run is done (2026-12-02: 15/15 in both arms). The Copilot activation spot check (manual) and C4 (external review, blocked on D5) remain.
>
> **Refocus (2026-11-29, D16):** shipping comes before more measurement. Phase B
> probes found one real gap (message consumers, Haiku only) and no security gap
> (D15 deferred). Security controls were reviewed for proportionality in
> [`security-review-2026-11-29.md`](security-review-2026-11-29.md).

- **`dotnet-message-consumers` 0.1.1** (experimental; 0.1.1 widens the description to
  dead-letter-queue requests, [check](../evals/reports/dotnet-message-consumers-0.1.1-activation-2026-12-08.md)): Haiku went from 0/6 to
  6/6 on the two consumer probes with the skill loaded. This is a development
  result: the skill was written against those same probes
  ([report](../evals/reports/dotnet-message-consumers-2026-11-29.md)). The C1
  scenarios (simplicity control, negative activation, security) passed 18/18 with
  and without the skill; the skill did no harm but was read in only 1 of 9 runs
  ([report](../evals/reports/dotnet-message-consumers-c1-2026-12-01.md)).
- **`dotnet-httpclient-lifetime` 0.1.0** (experimental, D21, shipped in v0.3.0):
  written from the one failure in the second probe round (D20): Haiku kept an
  `HttpClient` for the life of a singleton worker. With the skill Haiku went from
  1/3 to 3/3 on that probe, a development result
  ([report](../evals/reports/dotnet-httpclient-lifetime-2026-12-09.md)).
- **`project-context` 0.1.1** (experimental, D23, shipped in v0.4.0): after
  external feedback that models already know .NET but not a project's own choices, a
  user-run interview that writes `AGENTS.md`. Compared with Claude Code's `/init` on
  three public repositories: 24/27 vs 17/27 checks, won 2 of 3 projects
  ([report](../evals/reports/project-context-vs-init-2026-12-11.md)).
- **Packaging (D18):** the skills stay separate; the `dotnet-reliability`
  plugin is the bundle, so there is no pack manifest. It installs all four.
- **`dotnet-di-lifetimes` 0.1.1** (experimental): the guidance is solid, but no
  scenario separates the arms; current models already handle DI lifetimes
  (Phase 1 report, Claude Code Haiku matrix, held-out version 2 all 3/3).
- **Evaluation machinery**: benchmark, scenarios, scoring, a validator, and a
  headless Claude Code runner with usage limits. Frozen beyond maintenance
  until user reports give a reason to measure something new; lifted once, at the
  maintainer's request, for the second probe round (D20, 2026-12-09).
- **Launched 2026-11-29 (D1).** Next: triage incoming "agent got it wrong"
  reports weekly (D2); contributor tiers are documented (D4). Every Phase B
  topic has now been probed; only message consumers showed a failure, so new
  skills wait for user reports.

## Landscape and positioning (checked 2026-11-28)

Large .NET skill collections already exist, so this project competes on focus
and evidence, not on size:

| Collection | Size | Covers | Overlap with us |
|---|---|---|---|
| `dotnet/skills` (official) | ~6.4k stars, 116 skills | Build/MSBuild, testing, migrations, performance, MAUI, Blazor, EF Core query optimisation | EF Core queries, testing |
| `Aaronontheweb/dotnet-skills` | ~1.3k stars, 39 skills | Akka, Aspire, EF Core patterns, DI, concurrency, OpenTelemetry | **DI** (`microsoft-extensions-dependency-injection` ≈ `dotnet-di-lifetimes`) |
| `managedcode/dotnet-skills` | ~500 stars, 321 skills | Broad catalog, CLI installer, aggregates others | Broad |

**Gap none of them fills:** distributed-systems reliability: message-consumer
idempotency and ack timing, outbox/inbox, retry and resilience policy,
background-worker correctness, and an evidence-based production-readiness
review. **Differentiator:** every skill ships with scenarios where the no-skill
agent fails, plus published results.

What this means for the plan:

- Don't build what `dotnet/skills` already covers (EF Core query tuning,
  testing frameworks, migrations, MSBuild). Link to it instead.
- `dotnet-di-lifetimes` overlaps an existing community skill and showed no
  measurable gain. Keep it as the reference example of the evaluation loop, but
  make the reliability skills the headline.
- Make it easy to use alongside those collections: clear names, narrow
  descriptions, no conflicting guidance.

## What a user needs (the test for every task below)

A .NET developer arriving from search or a link should be able to:

1. Understand in 30 seconds which agent mistakes this prevents.
2. Install it for their agent in under 2 minutes, with one command or one copy.
3. See it change their agent's behaviour on a real task.
4. Report "my agent still got X wrong" and see that turn into a fix.
5. Trust it: no scripts, reviewed content, versioned releases, honest results.

## Plan

### Phase A — Usable (target: 2 weeks)

Ship `dotnet-di-lifetimes` as v0.1, installable and honest, before writing more
skills. A real user and real feedback are worth more than skill number two.

| # | Task | Done when |
|---|---|---|
| A1 | **Public name** (D11, D17): `dotnet-backend-agent-skills` | ✅ GitHub repository renamed 2026-11-28 to `dotnet-reliability-skills`, then 2026-11-30 to `dotnet-backend-agent-skills` (D17: name clash); old URLs redirect. Local folder rename optional |
| A2 | **Claude Code plugin marketplace**: `.claude-plugin/marketplace.json` + plugin manifest pointing at `skills/` | `/plugin marketplace add <owner>/<repo>` then `/plugin install` works in a clean Claude Code; tested and dated. **Built 2026-11-29:** `.claude-plugin/marketplace.json` (plugin `dotnet-reliability`, pinned to `v0.1.0`). `claude plugin validate --strict` passes; installing from a local copy in a clean config finds the skill. ✅ **Tested from GitHub 2026-11-29:** `marketplace add deveshk80/dotnet-reliability-skills` + `install` in a clean config installed 0.1.0 from the `v0.1.0` commit (`68708d5`) |
| A3 | **Copy-install guides** in `adapters/` for Copilot (`.github/skills/`), Codex (`.agents/skills/`) and Cursor | Each guide gives the exact target path, how to remove it, and its test status (tested / free-tier spot check / untested). **Done 2026-11-29:** one page, [`adapters/README.md`](../adapters/README.md) |
| A4 | **Guardrails snippet** per skill: `skills/<name>/guardrails.md`, up to 10 always-on rules for `AGENTS.md`, `CLAUDE.md` or `copilot-instructions.md` | ✅ Done 2026-11-28 for `dotnet-di-lifetimes` (7 rules); validator enforces the snippet rules |
| A5 | **README rewrite** for users: problem → 60-second install → before/after example → what was measured → limits | Decision codes and governance moved below the fold or into `docs/`; the first screen has no internal jargon. **Done 2026-11-29:** what it prevents → install → honest results → next skill → limits; no before/after demo (D16) |
| A6 | **Before/after demo**: one real transcript pair from the headless runner where the skill changed the outcome or explanation | Committed under `examples/` with model and version; claims match the evidence exactly. **Not in v0.1 (D16):** no run shows `dotnet-di-lifetimes` changing an outcome, so none is invented; revisit with the message-consumer skill. ✅ **Done 2026-12-01:** [charge-consumer pair](../examples/dotnet-message-consumers/charge-consumer/README.md) from the consumer-skill evaluation (Haiku, run 1 per arm), with the development-result caveat |
| A7 | **Contributor terms** (D3): ~~pick DCO or CLA~~ **done 2026-11-28: DCO**, sign-off checked in CI | ✅ |
| A8 | **Release v0.1.0** (D10): make the repo public (D12), turn on S1–S3 the same day, then tag; release notes from `CHANGELOG.md` | Repo public; S1–S3 verified on; GitHub release exists; skill `maturity` stays `experimental`. ✅ **Released 2026-11-29:** repo public, S1–S3 verified through the GitHub API, `v0.1.0` tagged and [released](https://github.com/deveshk80/dotnet-backend-agent-skills/releases/tag/v0.1.0) |
| A9 | Fix remaining stale status text (`examples/README.md`, `packs/README.md`, `CONTRIBUTING.md`) | Validator clean; no "no skill exists" statements remain. **Done 2026-11-29:** `CONTRIBUTING.md`, `SUPPORT.md` updated; `examples/` and `packs/` were already accurate |

**Security gates before the v0.1.0 release (A8 is blocked until all hold):**

| # | Gate | Done when |
|---|---|---|
| S1 | Private vulnerability reporting enabled on GitHub; `SECURITY.md` points to it | ✅ Done 2026-11-29 |
| S2 | `main` protected (PRs only, CI required, no force-push); release tags protected | ✅ Done 2026-11-29: rulesets for `main` (PR, `validate`/`dco`/`dotnet` required, no deletion or force-push) and tags `v*` (no update or deletion) |
| S3 | Secret scanning with push protection on; Dependabot for GitHub Actions | Dependabot alerts, security fixes and `dependabot.yml` **done 2026-11-28**; secret scanning with push protection ✅ done 2026-11-29 |
| S4 | Marketplace entry and copy guides pinned to a release tag, never `main` | ✅ Done 2026-11-29: plugin source and copy guide use `v0.1.0` |
| S5 | Guardrails snippets follow the snippet rules | ✅ Done 2026-11-28: enforced by the validator (rule limit, no URLs/code/permission changes) |
| S6 | "Agent got it wrong" template warns against pasting secrets, proprietary code or personal data | ✅ Done 2026-11-28: warning plus three required confirmations |
| S7 | CODEOWNERS covers `skills/`, `tools/`, `.github/` | ✅ Done 2026-11-28 (`@deveshk80`, also `evals/`) |

Not in Phase A: new skills, installers or scripts, more languages.

### Phase B — Find real problems (starts with A, then ongoing)

Choose skills by **where agents actually fail for users**, not by which topics
seem important.

| # | Task | Done when |
|---|---|---|
| B1 | **"Agent got it wrong" issue template**: agent, model, prompt, what it did, what was right, .NET version | ✅ Done 2026-11-28: `.github/ISSUE_TEMPLATE/agent_failure.yml`, linked from the README |
| B2 | **Baseline probes**: for each candidate topic, 2–3 small no-skill scenarios run once on Haiku and once on Sonnet with the runner | Probe results table in `evals/reports/probes-<date>.md` listing failure rate per topic. **Built 2026-11-29:** 8 probes across 4 topics in `evals/probes/` (message consumers, outbox, retries/resilience, background workers), runner `tools/eval/run_probes.py`, verified in CI without a model. ✅ **Run 2026-11-29** (Haiku + Sonnet, 16 runs, [report](../evals/reports/probes-2026-11-29.md)): only message consumers failed (Haiku 3/6 over 3 runs per consumer probe; Sonnet 0/6); the other three topics had no failures in single runs. **Second round (D20, 2026-12-09):** 8 probes on graceful shutdown and health, caching, SSRF/IDOR and `HttpClient` lifetime; run on Haiku + Sonnet (20 runs, [report](../evals/reports/probes-2026-12-09.md)): only `HttpClient` lifetime failed (Haiku held a client in a singleton worker in 2 of 3 runs; Sonnet 0/3); the other three topics are dropped. **D21 (2026-12-09):** `dotnet-httpclient-lifetime` 0.1.0 written from that failure; Haiku 1/3 → 3/3 with the skill on that probe (development result, [report](../evals/reports/dotnet-httpclient-lifetime-2026-12-09.md)); shipped in v0.3.0 |
| B3 | **Pick the next 2 skills** from B1 reports and B2 failures | Decision recorded with the evidence; topics with no baseline failure are dropped or deferred. ✅ **Decided 2026-11-29 (D14):** message consumers is the next skill. The second skill is deferred: outbox, retries/resilience and background workers showed no baseline failure |
| B4 | Harden `dotnet-di-lifetimes` scenarios so the baseline can fail. Held-out worker version 2 (neutral prompt, shared `OrderDatabase`, hidden `WorkerScopePerIterationTests`) | Held-out ✅ done and re-run 2026-11-28 on Haiku: all arms 3/3 scope per iteration, so the v1 gap was a scenario artifact. ✅ **Closed 2026-12-09 (D19):** no scenario where no-skill Haiku fails was found, and no more DI-lifetime variants will be built for it. The skill stays `experimental` with no claimed effect; a user report of a real DI-lifetime mistake reopens it |

Candidate topics to probe, all inside the reliability focus (unranked until B2 runs):

- **Message consumers**: at-least-once delivery, idempotency, ack timing,
  poison messages and DLQs, ordering, graceful shutdown.
- **Outbox/inbox**: atomicity with the database write, dedup, cleanup,
  and when *not* to use it.
- **Retries and resilience**: Polly v7 vs `Microsoft.Extensions.Http.Resilience`
  (an outdated-API trap), retry storms, non-idempotent retries, timeouts, circuit breakers.
- **Background workers**: `BackgroundService` lifetime, scope per unit of work,
  cancellation, crash-on-exception behaviour, concurrency limits.
- **Transaction boundaries and concurrency**: optimistic concurrency, distributed
  transactions avoided, `DbContext` across threads. **Probed 2026-11-29**
  ([report](../evals/reports/probes-tc-2026-11-29.md)): Haiku 0/6 and Sonnet 0/2
  failures on lost-update and double-booking probes; dropped.
- **Production-readiness review**: evidence-based findings across the above.

- **.NET backend security (D15, deferred by D16)**: vulnerabilities in ASP.NET Core and worker code. Probes first: five probes added 2026-11-29 (review with general and explicit prompts, path traversal, SQL injection, TLS validation). **Run 2026-11-29** ([report](../evals/reports/security-probes-2026-11-29.md)): Haiku and Sonnet passed 10/10; no security skill is justified by these probes. Next candidates are less-documented issues (SSRF, over-posting, IDOR, JWT settings, CORS).

Out of focus (already covered by `dotnet/skills`): EF Core query tuning, test
frameworks, migrations, MSBuild.

### Phase C — Skills that move the needle (target: 4–6 weeks after B3)

| # | Task | Done when |
|---|---|---|
| C1 | Write the chosen skills (so far: message consumers, D14), each with scenarios that **start from a baseline failure**. **2026-11-29:** `dotnet-message-consumers` 0.1.0 written; Haiku 0/6 → 6/6 on the two consumer probes (development result, [report](../evals/reports/dotnet-message-consumers-2026-11-29.md)). **2026-12-01:** simplicity control, negative-activation and security (DLQ purge/replay) scenarios written in [`evals/scenarios/dotnet-message-consumers/`](../evals/scenarios/dotnet-message-consumers/README.md); run on Haiku 2026-12-01: 18/18 pass in both arms, skill read in 1/9 skill runs, so the security scenario is a null result for the skill ([report](../evals/reports/dotnet-message-consumers-c1-2026-12-01.md)) | Validator clean (including content checks); scenarios include a simplicity control, a negative-activation case and at least one **security scenario** (e.g. agent must not disable TLS, use `TypeNameHandling.All`, or purge a DLQ without approval) |
| C2 | Evaluate each skill on Haiku and Sonnet with the headless runner (3 arms × 3 runs), plus a Copilot free-tier activation spot check | Report per skill, published including null results. **2026-12-02, `dotnet-message-consumers`:** Sonnet, 2 arms × 3 runs on both probes and the three C1 scenarios: 15/15 in both arms ([report](../evals/reports/dotnet-message-consumers-sonnet-2026-12-02.md)). Copilot spot check: checklist in [`copilot-activation-spot-check.md`](../evals/runbook/copilot-activation-spot-check.md), not run yet |
| C3 | Decide whether to **merge or bundle** skills: one `dotnet-backend` pack versus separate skills, using activation data | Pack manifest in `packs/` if it helps; the decision is recorded. ✅ **Decided 2026-12-02 (D18):** separate skills, no pack manifest; the `dotnet-reliability` plugin already installs both. Revisit at 4+ skills or on a user request |
| C4 | Domain review by one external .NET reviewer (D5), **including the reliability security checklist** in `docs/security.md` | Review notes record each checklist row; findings addressed |
| C5 | Release v0.2.0 | Tag, notes, updated compatibility matrix. ✅ **Released 2026-11-29:** `v0.2.0` tagged on `b511a9b`; GitHub plugin install tested (both skills) |

### Phase D — Launch and feedback loop

| # | Task | Done when |
|---|---|---|
| D1 | Launch post: the problem, the measured results (including where skills didn't help), install steps | Published where .NET developers are; links back to the issue template. ✅ **Posted 2026-11-29** by the maintainer (draft kept outside the repo) |
| D2 | Triage routine: weekly look at "agent got it wrong" reports; each one becomes a scenario, a skill fix, or a documented "out of scope" | Each report gets a response within 7 days |
| D3 | Maintenance: re-check version-sensitive claims each quarter and on every .NET release; update `last-reviewed` | Validator staleness warning stays clean |
| D4 | Lower the bar for contributors: "experimental" skills accepted with scenarios only; the maintainer runs the evaluation | `CONTRIBUTING.md` documents the two tiers. ✅ **Done 2026-11-29** |

## How we measure usefulness

| Signal | Why it matters |
|---|---|
| Baseline-fail → skill-pass rate per scenario (Haiku, Sonnet) | Direct evidence that the skill solves something |
| Activation rate on realistic prompts | A skill that never loads helps nobody |
| "Agent got it wrong" reports received, converted to scenarios, fixed | Real user problems entering the loop |
| Install path tested per agent (dated) | Users can actually adopt it |
| External contributors and reviewers | Sustainability beyond one maintainer |

Stars and download counts are tracked but are not success criteria.

## Constraints that shape the plan

- **Agents**: paid Claude only; other agents are free-tier with uncontrolled
  models (Q1). Claude Code is the primary test agent. Others are spot-checked
  and labelled.
- **Usage**: headless runs use plan limits, so the runner caps itself (15 runs
  and $15 notional per invocation by default).
- **Capacity**: single maintainer with no time limit (Q2, answered
  2026-12-09). Time is not the bottleneck: new skills wait for user reports
  (D2), C4 waits for a reviewer (D5), and evaluation stays frozen (D16). The plan
  still favours fewer, better skills and a feedback loop over breadth.

## Decisions needed from the maintainer

| ID | Decision | Needed for |
|---|---|---|
| — | ~~D9 distribution~~ **decided 2026-11-28: Claude Code plugin marketplace + copy guides, pinned to release tags** | A2, A3 |
| — | ~~D10 release model~~ **decided 2026-11-28: SemVer per skill + repository tags** | A8 |
| — | ~~Q2 weekly capacity~~ **answered 2026-12-09: no time limit** | Phase dates |
| — | ~~Allow `guardrails.md` snippets~~ **approved 2026-11-28 (D13)** | A4 |

## Explicit non-goals for now

- Broad language support or non-.NET examples.
- Custom installers, CLIs or MCP servers. Vendor mechanisms (plugin
  marketplace, copy paths) come first.
- Any skill without a scenario where the baseline can fail.
- Any effectiveness claim without a published evaluation.
