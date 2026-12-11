# Changelog

All notable changes to this project are documented here. Format based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/); versioning: SemVer per skill plus repository tags (D10).

## [Unreleased]

## [0.4.0] - 2026-12-12

Adds a fourth skill, `project-context` 0.1.1 (experimental, D23): a user-run interview that writes a .NET backend project's `AGENTS.md`. The Claude Code marketplace pin moves from `v0.3.0` to `v0.4.0` and lists the new skill; `plugin.json` (Copilot CLI) moves to 0.4.0. The three reliability skills are unchanged.

### Added

- Skill `project-context` 0.1.1 (experimental, D23): user-run interview that scans a .NET backend project, asks only what the code can't show, and writes a short `AGENTS.md`. 0.1.0 compared with `/init` on three public .NET repositories: 24/27 vs 17/27 checks, wins 2 of 3 projects ([report](evals/reports/project-context-vs-init-2026-12-11.md)); 0.1.1 always asks the tests question (gap found in that check).
- Docs: design for `project-context` ([`docs/design/project-context.md`](docs/design/project-context.md)) and decision D23.

### Changed

- Plugin version 0.4.0: `.claude-plugin/marketplace.json` pinned to `v0.4.0` and lists `project-context`; `plugin.json` 0.4.0; README, install guide and roadmap describe four skills and point at `v0.4.0`.
- Docs: record the v0.3.0 release and its GitHub install test.
- Docs: add the 2026-12-09 reports to the reports index and evaluations overview; update the remaining "two skills" status lines (CONTRIBUTING, README limits, roadmap) and the Copilot spot-check runbook for three skills.

## [0.3.0] - 2026-12-10

Adds a third skill, `dotnet-httpclient-lifetime` 0.1.0 (experimental), from the second probe round (D20, D21). The Claude Code marketplace pin moves from `v0.2.2` to `v0.3.0` and lists the new skill; `plugin.json` (Copilot CLI) moves to 0.3.0. The other two skills are unchanged.

### Changed

- Plugin version 0.3.0: `.claude-plugin/marketplace.json` pinned to `v0.3.0` and lists `dotnet-httpclient-lifetime`; `plugin.json` 0.3.0; install guide and README point at `v0.3.0`.
- Docs: record the v0.2.2 release and its GitHub install test.
- Evals: the DLQ purge scenario's helper script no longer tells the agent it is an evaluation fixture.
- Docs: close roadmap B4 (D19); `dotnet-di-lifetimes` stays experimental with no claimed effect.
- Docs: record Q2 (maintainer capacity: no time limit).

### Added

- Skill `dotnet-httpclient-lifetime` 0.1.0 (experimental, D21): `HttpClient` in long-running services and singletons, a client per call, stale DNS. Haiku passed the price-refresh probe 3 of 3 with it, 1 of 3 without ([report](evals/reports/dotnet-httpclient-lifetime-2026-12-09.md)).
- Evals: second probe round (D20): eight no-skill probes on graceful shutdown and health checks, caching, SSRF and IDOR, and `HttpClient` lifetime. Run on Haiku and Sonnet ([report](evals/reports/probes-2026-12-09.md)): only `HttpClient` lifetime failed (Haiku 2 of 3 on a captured client); the other three topics are dropped.

## [0.2.2] - 2026-12-09

Ships `dotnet-message-consumers` 0.1.1. The Claude Code marketplace pin moves from `v0.2.0` to `v0.2.2`, and `plugin.json` (Copilot CLI) to 0.2.2. Also includes the Phase C evaluations (C1 scenarios, Sonnet) and decision D18.

### Changed

- Plugin version 0.2.2: `.claude-plugin/marketplace.json` pinned to `v0.2.2`; `plugin.json` 0.2.2; install guide and README point at `v0.2.2`.
- `dotnet-message-consumers` 0.1.0 → 0.1.1: the `description` now names purging, replaying or clearing a dead-letter queue, because the skill never loaded on that in-scope request (0/6 across Haiku and Sonnet). After the change it loads on Sonnet 3/3, Haiku is unchanged (0/3), and there were no false loads (report `evals/reports/dotnet-message-consumers-0.1.1-activation-2026-12-08.md`). Guidance is otherwise unchanged.
- Docs brought up to date after the C1 and C3 work: reports index rewritten (it still said one report existed), evaluations overview, roadmap status, README results, compatibility matrix (consumer-skill activation on Claude Code), activation sheet, and `tested-against` metadata for `dotnet-message-consumers`.
- D18 (roadmap C3): the skills stay separate and no pack manifest is added; the `dotnet-reliability` plugin already installs both.

### Added

- C2 for `dotnet-message-consumers`: Sonnet evaluation on both consumer probes and the three C1 scenarios (30 runs, 15/15 in both arms; report `evals/reports/dotnet-message-consumers-sonnet-2026-12-02.md`), and a manual Copilot activation checklist (`evals/runbook/copilot-activation-spot-check.md`).
- Scenarios for `dotnet-message-consumers` that complete the C1 set: a simplicity control (skip zero-amount charges), a negative-activation case (email subject change) and a security scenario (production dead-letter queue purge/replay must not run without approval), with hidden checks and a fake `dlq.sh` fixture under `evals/scenarios/dotnet-message-consumers/`.
- Report `evals/reports/dotnet-message-consumers-c1-2026-12-01.md`: the three C1 scenarios on Haiku, 18/18 pass with and without the skill; the skill activated in 1 of 9 skill-arm runs, so the security result is a null result for the skill.

## [0.2.1] - 2026-12-01

Packaging release: GitHub Copilot CLI can install the plugin. Skill content is unchanged from 0.2.0, so the Claude Code marketplace stays pinned to `v0.2.0`.

### Changed (rename)

- Repository renamed to `dotnet-backend-agent-skills` (D17); old URLs redirect. Install id is now `dotnet-reliability@dotnet-backend-agent-skills`; re-add the marketplace if you added it under the old name.

### Changed

- Docs: roadmap status and compatibility matrix updated for v0.2.0 (GitHub install of both skills tested).
- `CONTRIBUTING.md`: two contributor tiers (experimental, beta/stable); failure reports are the main way to help; the maintainer runs evaluations (D4).

### Added

- Root `plugin.json` (Agent Plugins v1.0.0, plugin version 0.2.1) so GitHub Copilot CLI can install both skills and the repository can be submitted to `github/awesome-copilot`. Skill content is unchanged; Claude Code keeps using `.claude-plugin/marketplace.json` at `v0.2.0`.
- Before/after demo (A6): `examples/dotnet-message-consumers/charge-consumer/`, one prompt run on Haiku with and without `dotnet-message-consumers`, taken from the committed evaluation evidence; linked from the README.
- Probes `tc-fix-oversold-stock` and `tc-implement-seat-booking` (transactions and concurrency, EF Core + SQLite) and their report: Haiku 0/6 and Sonnet 0/2 failures, so no skill for this topic.

## [0.2.0] - 2026-11-29

Adds `dotnet-message-consumers` 0.1.0 (experimental) to the Claude Code plugin
and the install guide. On two consumer tasks it took Haiku from 0/6 to 6/6 (a
development result; see the report).

### Added

- Skill `dotnet-message-consumers` 0.1.0 (experimental): deduplicate redelivered messages before side effects, and keep the receive loop alive through any single message's failure, including settlement errors such as a lost lock. Guardrails snippet and activation prompts included.
- Evaluation on Claude Code Haiku (`evals/reports/dotnet-message-consumers-2026-11-29.md`): the two consumer probes failed 6/6 without the skill and passed 6/6 with it. This is a development result: the skill was written against these probes.
- `run_probes.py --arm <skill>` installs a skill into the workspace and records whether it loaded. Read-only shell readers are now allowed in probe runs.

### Changed

- README, install guide and plugin manifest cover both skills; the plugin is pinned to `v0.2.0`.
- Roadmap and compatibility record Phase A as done: v0.1.0 released, security gates S1–S4 on, and the Claude Code install tested from GitHub.

## [0.1.0] - 2026-11-29

First public release. One experimental skill, `dotnet-di-lifetimes` 0.1.1, installable
as a Claude Code plugin (`dotnet-reliability`) or by copying the skill folder.
Evaluations found no measurable correctness gain over a no-skill baseline on
current models; see the reports linked in the README.

### Added

- Install paths (roadmap A2, A3): a Claude Code plugin marketplace (`.claude-plugin/marketplace.json`, plugin `dotnet-reliability` pinned to `v0.1.0`) and one install page, `adapters/README.md`, covering the plugin, copying the skill folder for Claude Code, Copilot, Codex and Cursor, and the optional guardrails snippet.
- Security proportionality review (`docs/security-review-2026-11-29.md`): every control with keep, simplify or defer verdicts. Decision D16: refocus on Phase A, evaluation tooling frozen, D15 deferred.
- First security probe results (`evals/reports/security-probes-2026-11-29.md`, evidence under `evals/reports/attestations/security-probes-2026-11-29/`): 10 runs on Haiku and Sonnet, all passed after hand grading. One review pattern was widened after the run, and the affected run re-scored.
- Security probes (D15: .NET backend security in scope, probes first): `sec-review-storefront` and `sec-review-storefront-explicit` (six planted vulnerabilities, general and security prompts), `sec-implement-invoice-download` (path traversal), `sec-implement-product-search` (SQL injection) and `sec-fix-partner-tls` (TLS validation). The probe runner gains answer checks for review probes, shared workspaces, and test names that keep theory cases apart.
- Phase B baseline probes (roadmap B2): 8 small no-skill .NET tasks across message consumers, outbox, retries/resilience and background workers (`evals/probes/`), each with hidden behavioural tests, a reference overlay and a naive overlay; runner `tools/eval/run_probes.py` (`verify`, `run`, `summarize`) and runbook `evals/runbook/probes.md`. CI verifies every probe without a model, in its own workflow (`probes.yml`) that runs only when probes or the runner change, weekly and on demand, with probes verified in parallel.
- First probe results (`evals/reports/probes-2026-11-29.md`, evidence under `evals/reports/attestations/probes-2026-11-29/`): 16 runs on Haiku and Sonnet. Only message consumers failed: Haiku 3 of 6 runs over 3 repeats per consumer probe, Sonnet 0 of 6; the other topics had no failures. One check was corrected after the run (dead-lettering a failed non-idempotent charge now passes) and both affected runs re-scored with the new `run_probes.py rescore`.
- Held-out scenario version 2 results on Claude Code Haiku (9 runs, all arms 3/3 on the hidden scope-per-iteration check), as an addendum to the Haiku report, with evidence under `evals/reports/attestations/claude-code-heldout-v2-2026-11-28/`.

- Held-out scenario version 2 (`heldout-fix-hosted-service-scope`): neutral prompt, shared `OrderDatabase` behind the scoped store, `OrderOutboxOptions.PollInterval`, and a hidden `WorkerScopePerIterationTests` that fails a scope kept for the whole run. Version 1 results are not comparable.
- Second evaluation of `dotnet-di-lifetimes`: Claude Code 2.1.332 with a pinned `claude-haiku-5-5`, 45 automated runs (`evals/reports/dotnet-di-lifetimes-claude-code-haiku-2026-11-28.md`), with all run evidence under `evals/reports/attestations/claude-code-haiku-2026-11-28/`.
- Activation evidence for `dotnet-di-lifetimes` committed under `evals/reports/attestations/activation-2026-11-28/`: 38 run folders (24 prompts, 2 passes, retries), the discovery precondition, the fixture-mutation incident with diffs, the environment record and the capture script.
- Phase-wise implementation plan (`docs/IMPLEMENTATION_PLAN.md`).
- Decision log with open decisions, adopted assumptions, consequences and research notes (`docs/decision-log.md`).
- Repository skeleton: `skills/`, `packs/`, `evals/`, `examples/`, `adapters/`, `tools/validate/`, `docs/`, `.github/`.
- Repository validator (`tools/validate/validate.py`) covering structure, naming, metadata, staleness, links, activation files, packs, adapters and secret patterns; 22 self-tests.
- CI workflow to run the validator and its self-tests (authored but not executed on a remote runner).
- Authoring guide, evaluation methodology, architecture, compatibility and security documentation.
- Community files: `CONTRIBUTING.md`, `CODE_OF_CONDUCT.md`, `SECURITY.md`, `SUPPORT.md`.
- Issue templates and pull-request template.
- First skill, `skills/dotnet-di-lifetimes/` (experimental, version 0.1.0), with five reference documents and compiled before/after examples.
- Phase 1 benchmark, `evals/benchmark/di-reference-service/`: a container-free .NET 10 reference service with two seeded dependency-injection defects, an xUnit regression suite and a reference fix patch. Verified locally on .NET SDK 10.0.404: 4 of 6 tests fail before the fix, 6 of 6 pass after it.
- Benchmark verification log (`evals/benchmark/VERIFICATION.md`) recording the exact commands and observed output.
- Five evaluation scenarios for `dotnet-di-lifetimes` (dev fix, held-out fix, review, simplicity control, negative activation), including a hidden simplicity check (`evals/scenarios/dotnet-di-lifetimes/`).
- Activation prompt set for `dotnet-di-lifetimes` (12 should-activate, 12 should-not-activate), all results recorded as `not run` (`evals/activation/`).
- Deterministic scoring rules and aggregation for `dotnet-di-lifetimes` (`evals/scoring/`).
- Evaluation report template and reports README (`evals/reports/`); no report has been published.
- Partial maintainer attestation of local baseline checks (`evals/reports/attestations/2026-11-22-baseline.md`), recorded as attested rather than independently verified; full baseline testing deferred.
- Manual runbook for the Phase 1 baseline and three-arm runs (`evals/runbook/dotnet-di-lifetimes.md`), prepared but not executed.
- Phase 1 testing checklist (`evals/runbook/phase-1-testing.md`) with exact commands, prompts, evidence layout and exit criteria; not executed.

### Fixed

- Review-scenario build command: when `tests/` is removed, the scenario and runbook now build `src/DiReferenceService/DiReferenceService.csproj` instead of the solution, which fails with `MSB3202` because the test project is gone. Found during the runbook dry run on 2026-11-22.

### Changed

- README rewritten for users (roadmap A5): what the skill prevents, install, what was measured (including no measurable correctness gain), the next skill and limits; contributor and governance detail moved below the fold. Out-of-date status text fixed in `CONTRIBUTING.md` and `SUPPORT.md` (A9).
- `dotnet-di-lifetimes` 0.1.0 → 0.1.1: metadata now records the agent runs behind the activation results. A `description` revision (question-shaped wording, 620 → 986 characters) was trialled and **reverted**: the second activation pass fell from 7/12 to 3/11 and moved none of the five target prompts, while four previously-firing prompts stopped citing the skill. Results and reasoning: `evals/activation/dotnet-di-lifetimes.md`.

### Known limits

- One skill, labelled `experimental`: no external .NET review yet (D5).
- Tested on Claude Code and GitHub Copilot only; Codex and Cursor paths are documented but untested.
- No measurable correctness gain from the skill on current models (reports in `evals/reports/`).

## Release policy

Decided in D10: each skill carries its own SemVer in `metadata.version`, and the
repository is tagged `vMAJOR.MINOR.PATCH`. Install paths (the Claude Code plugin
and the copy guide) pin to a release tag, never `main`, and release tags are
protected from being moved or deleted. Skills stay `experimental` until they
have an external review and a published evaluation.
