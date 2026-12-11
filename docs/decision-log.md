# Decision Log

**Project:** `dotnet-backend-agent-skills` (public name, D17; previously `dotnet-reliability-skills` (D11) and the working name `engineering-agent-skills`)
**Document status:** Active working log
**Opened:** 2026-11-11 · **Revision:** 38 (D23: `project-context` interview skill)
**Decision owner:** Maintainer (identity not recorded — see D5)
**Last updated:** 2026-12-11

> Purpose: record every decision, assumption, deferral and open question so that no value (name, license, owner, version, benchmark result) is invented, and so a later reader can see why the repository looks the way it does.
>
> This file is a working artifact. It is not published guidance and is not loaded by any agent skill.

---

## 1. How to Use This Log

### 1.1 Entry format

| Field | Meaning |
|---|---|
| ID | `D*` decision, `Q*` maintainer question, `A*` adopted assumption, `R*` research note, `C*` consequence/follow-up |
| Status | `OPEN`, `PROPOSED`, `DECIDED`, `DEFERRED`, `SUPERSEDED` |
| Needed by | Phase or task that cannot proceed without it |
| Resolution | The decision, date and who made it |

### 1.2 Rules

1. An `OPEN` item must not be silently resolved by code, copy or a commit. Only the maintainer or a named delegate can move an item to `DECIDED`.
2. A `DEFERRED` item states what is used in the meantime and when it will be revisited.
3. If a source document and this log conflict, the most recent `DECIDED` entry wins; record the supersession.
4. Provisional defaults never appear in public-facing text (README, LICENSE, release notes) until confirmed.
5. Decisions affecting third parties (license, contributor terms, distribution) require explicit maintainer approval, not inference from silence.
6. Verification status is always explicit: `verified` (checked against the cited source on the recorded date) or `not verified`.

### 1.3 Status summary

| ID | Item | Status | Needed by |
|---|---|---|---|
| D1 | Project / repository name (internal) | SUPERSEDED by D11 | Phase 0 |
| D2 | License model | **DECIDED** (MIT) | Phase 0 |
| D3 | Contributor terms | **DECIDED** (DCO 1.1) | Phase 0 |
| D4 | Agent Skills spec revision + limits | PROPOSED | Phase 0 |
| D5 | Maintainers and reviewers | **PARTIAL** (maintainer `@deveshk80`; reviewers open) | Phase 0 (non-blocking) |
| D13 | Guardrails snippets (`guardrails.md`) | **DECIDED** (allowed, validator-enforced) | Phase A |
| D14 | Next skill from baseline probes (roadmap B3) | **DECIDED** (message consumers; second skill deferred) | Phase C |
| D15 | .NET backend security in scope | **DEFERRED** by D16 (probes found no gap) | — |
| D16 | Refocus on Phase A; freeze evaluation tooling | **DECIDED** | Now |
| D12 | Repository visibility and commit identity | **DECIDED** (private until v0.1.0; noreply email) | Before public launch |
| D6 | Technology versions (.NET) | **DECIDED** | Phase 1 |
| D7 | Benchmark implementation | **DECIDED** (Phase 1 scope) | Phase 1 |
| D8 | Evaluation protocol + cost cap | **DECIDED** | Phase 1 |
| D9 | Distribution approach | **DECIDED** (Claude Code plugin marketplace + copy guides, pinned to tags) | Phase A (A2, A3) |
| D10 | Release model | **DECIDED** (SemVer per skill + repository tags) | Phase A (A8) |
| D11 | Public name + availability check | SUPERSEDED by D17 | Before public launch |
| D17 | Rename to avoid a name clash | **DECIDED** (`dotnet-backend-agent-skills`) | Now |
| D18 | Bundle or merge skills (roadmap C3) | **DECIDED** (separate skills, no pack manifest) | Phase C |
| D19 | Close roadmap B4 (DI-lifetime baseline failure) | **DECIDED** (closed; reopen on a user report) | — |
| D20 | Second probe round on four new topics | **DECIDED** (probes only; skills only where a baseline fails) | Phase B |
| D21 | Skill from the D20 failure (roadmap B3) | **DECIDED** (`dotnet-httpclient-lifetime`, experimental) | Phase C |
| D23 | Direction after external feedback | **DECIDED** (`project-context` interview skill; .NET first; knowledge probes paused) | Next |
| Q1 | Agents available for testing | **ANSWERED** (revised 2026-11-28: Claude Code paid + free tiers) | Phase 1 |
| Q2 | Maintainer capacity | **ANSWERED** (no limit; 2026-12-09) | Planning |
| Q3 | Repository access / delivery | **DECIDED** (local files only) | Phase 0 |
| Q4 | Model-run budget approver | **ANSWERED** (approved 2026-11-20) | Phase 1 |
| Q5 | Second-language example | **DECIDED** (.NET-only statement) | Phase 2 |
| Q6 | First milestone size | **DECIDED** (3 skills) | Phase 3 |
| A1–A5 | Assumptions from source docs | ADOPTED | — |
| C1–C8 | Consequences and follow-ups | OPEN where noted | See entries |
| R1–R5 | Research notes | RECORDED | — |

---

## 2. Resolved Decisions

### D1 — Project and repository name (internal) — SUPERSEDED by D11 (2026-11-28)

- **Decision (2026-11-11, maintainer):** keep `engineering-agent-skills` as the **internal working name** for now. Do not treat it as the public name.
- **Scope:** directory names, documentation headers inside the repository, draft tags. It may appear in internal text only.
- **Prohibited until D11:** release tags, package identifiers, badges, public announcements, trademark claims, external links using this name.
- **Follow-up:** D11.

### D3 — Contributor terms — DECIDED (DCO)

- **Decision (2026-11-28, maintainer):** **Developer Certificate of Origin 1.1**, no CLA. Contributors sign off each commit (`git commit -s`); contributions are accepted under the repository's MIT license and contributors keep their copyright. Consequence: the project cannot relicense contributed code without contributors' consent, which is acceptable for an MIT skills collection.
- **Implementation:** `CONTRIBUTING.md` section "Developer Certificate of Origin"; PR template checkbox; CI job `dco` runs `tools/ci/check_dco.sh` on pull requests. Commits made before the commit that added the script are exempt, so existing history is not rewritten. C4 is closed.

**Original entry (2026-11-11):**

- **Decision (2026-11-11, maintainer):** `CONTRIBUTING.md` drafts both DCO and CLA options; neither is adopted yet.
- **What this means for implementation:** write the contributor section so both paths are described, with a clearly marked `TODO(D3)` where the final choice goes. Do not include a DCO sign-off line or CLA link as if it were required.
- **Revisit:** before Phase 3 launch docs are finalized, or before accepting the first external contribution — whichever comes first.

### D6 — Technology versions — DECIDED (.NET 10 LTS only)

- **Decision (2026-11-11, maintainer):** target **.NET 10 LTS only** for examples and the benchmark.
- **Verification (2026-11-11, source: Microsoft .NET and .NET Core Support Policy, page last updated 2026-11-10):**
  - .NET 10: released 2025-11-11, **LTS**, latest patch 10.0.15 (2026-11-10), **end of support 2028-11-14**.
  - .NET 11: released 2026-11-10, **STS**, end of support 2028-11-14 — available but not targeted.
  - .NET 9 and .NET 8: **out of support as of 2026-11-10** — must not be used in examples.
- **Consequences:** `metadata.tested-against` uses real .NET 10 patch versions observed during testing (not "10" alone if a specific SDK patch matters). Broker/DB versions remain open (D7) and are not needed until Phase 2.
- **Re-verify:** before each public release; Microsoft's support table is authoritative.

### D8 — Evaluation protocol and cost cap — DECIDED

- **Decision (2026-11-11, maintainer):** **3 runs per arm** minimum; **total evaluation spend cap of $50**.
- **Rules that follow:**
  - 3 arms × ≥1 scenario × 3 runs = a minimum of 9 runs per scenario before reporting; report spread (min/median/max), not only means.
  - Record per-run cost and cumulative spend in every report.
  - Stop before exceeding the cap. Further spend requires a new maintainer decision recorded here.
  - No paid run starts until the account/provider and approver are confirmed (Q4).
- **Not decided:** per-run cap, and whether the cap covers only model usage or also infrastructure.
- **Update (2026-11-28):** automated runs use Claude Code headless (Q1 revision). On a subscription they consume plan usage limits rather than dollars; the client's notional `total_cost_usd` is recorded per run, and API-key runs remain under the $50 cap.

### Q1 — Agents available for testing — ANSWERED (revised 2026-11-28)

- **Revision (2026-11-28, maintainer):** the maintainer has a **paid Claude plan** and **free plans only** for every other agent. Models can't be selected or pinned on free tiers.
  - Claude Code headless (`claude -p`, pinned `--model`, stream-json logs) is the **primary** evaluation agent. Harness: `tools/eval/run_claude.py`; runbook: `evals/runbook/claude-code-headless.md`.
  - Model variation comes from Claude models (Haiku / Sonnet / Opus), not from other vendors.
  - Free-tier agents (VS Code Copilot Chat and others) are secondary activation spot checks, labelled "model not controlled".
  - The implications below about "no headless runs" are superseded.
- **Original answer (2026-11-11, maintainer):** **VS Code agent** only, for now.
- **Implications:**
  - Phase 1 activation tests use the documented **manual protocol** and are labeled manual in every report.
  - No headless automated runs are available yet; the harness must not assume CLI automation.
  - The compatibility matrix will start with one agent entry.
  - Launch requires installation/workflow tested on **at least two agents** (C1). This is now a tracked gap, not a solved item.

### Q3 — Repository access and delivery — DECIDED (local files only)

- **Decision (2026-11-11, maintainer):** produce files locally only. No pushes, branches, tags, releases or PRs.
- **Consequences (C2):** CI cannot be exercised on a remote runner yet; the validator must be runnable locally with a documented command. The maintainer commits and pushes at their discretion.

### Q5 — Second-language example — DECIDED (.NET-only for now)

- **Decision (2026-11-11, maintainer):** no second-language example in the first release. The README must state that examples are .NET-only.
- **Prohibited:** claiming language portability or transport neutrality that has not been tested.
- **Revisit:** Phase 5 at the earliest.

### Q6 — First milestone size — DECIDED (3 skills)

- **Decision (2026-11-11, maintainer):** the first public milestone targets **3 skills**, matching the launch criteria in the source plan.
- **Consequence:** `production-readiness-review` or the third core skill must be complete and domain-reviewed before launch; the 90-day target is a progress marker, not the launch bar.

### Q4 — Model-run provider and spend approval — ANSWERED (approved 2026-11-20)

- **Provider/account answer (2026-11-20, maintainer):** use **both** funding paths for Phase 1 runs — the existing VS Code GitHub Copilot seat and a separate API account.
- **Approver (2026-11-20, maintainer):** the **maintainer** approves Phase 1 model-run spend. No additional person is named (D5 remains open).
- **Spend authorization (2026-11-20, maintainer):** the **$50 cap is released** for the Phase 1 baseline and three-arm runs, covering the 45-run matrix in `evals/runbook/dotnet-di-lifetimes.md`.
- **Rules that still apply:** record per-run cost or `not observable`, track cumulative spend, and stop before exceeding $50. Further spend needs a new decision in this log. Keep the provider and model constant across the three arms of a scenario.
- **Effect:** tasks 1.2, 1.4 (results), 1.5 and 1.6 are unblocked. They are **not yet executed**, so no result or effectiveness claim exists. C7 stays open until runs exist.
- **Not recorded:** account identifiers, keys or billing details. None may be written to the repository.
- **Revisit by:** before any run beyond the 45-run matrix, or if the cap is reached.

### D7 — Benchmark implementation — DECIDED (Phase 1 scope)

- **Decision (2026-11-12, maintainer):** Phase 1 uses a **container-free .NET 10 reference service** at `evals/benchmark/di-reference-service`, with xUnit tests, synthetic in-memory scoped services, scenario documents and a reference-fix patch. No Docker, broker, database or fault proxy is used in Phase 1.
- **Scope:** two seeded DI defects — a singleton cache capturing a scoped reporting context (dev fix) and a hosted-service singleton capturing a scoped store (held-out fix) — plus review, simplicity-control and negative-activation scenarios.
- **Verification (2026-11-12, SDK 10.0.404):** the committed fixture fails 4 of 6 tests; the reference fix makes all 6 pass; the simplicity check fails before the method exists and passes after it is added; examples compile and run. Evidence: `evals/benchmark/VERIFICATION.md`.
- **Deferred to Phase 2 or a later D7 revision:** containers, broker/DB, network fault injection, private scenarios and automated harnesses.
- **Q4 status:** approved 2026-11-20 — maintainer approver, $50 cap released for the 45-run matrix. Runs are authorized but not yet executed. No evaluation result exists.
- **Consequence (C7):** tasks 1.2, 1.4 (results), 1.5 and 1.6 are unblocked; they stay open until the manual VS Code protocol is executed and results are recorded.

---

## 3. Open Decisions

### D2 — License model — DECIDED (MIT)

- **Decision (2026-11-28, maintainer):** single MIT license for the whole repository — skill text, examples, benchmark and tooling. `LICENSE` added at the root with the holder "Engineering Agent Skills contributors" (no individual named, consistent with D5). Supersedes the safe default below; C5 is closed.
- **Status history:** OPEN from kickoff (2026-11-11) until 2026-11-28.
- **Needed by:** Phase 0 for `LICENSE`; before any public release regardless.
- **Why it matters:** governs use of skill text, examples and tooling; determines whether `license:` appears in frontmatter; affects contribution terms.
- **Options:** (a) single license (e.g. Apache-2.0); (b) split: permissive for code/tooling + Creative Commons for prose/skills; (c) another combination.
- **Recommendation:** none — maintainer decision.
- **Safe default (in force):** no `LICENSE` file, no license headers, no `license:` frontmatter, `TODO(D2)` markers. README must not display a license badge or claim.
- **Consequence (C5):** the repository must be treated as "all rights reserved" until a license is added; external reuse should not be encouraged in public text.
- **Revisit by:** end of Phase 0, or before the repository is made public — whichever comes first.

### D4 — Agent Skills specification revision and limits — PROPOSED

- **Proposal:** pin to the spec published at `agentskills.io/specification` on **2026-11-11**, with repository commit reference `agentskills/agentskills@83021e2be457a9b6679148719c1f6074f0ad975e` (2026-11-04), because the spec exposes **no version number and no tags**.
- **Limits:** see R1.
- **Caveat:** unversioned spec may change silently. Re-fetch, diff and record the retrieval date before every release.
- **Action required:** maintainer confirmation of the pinning method (URL + date + commit reference) and of the limits in R1.
- **Safe default:** implement validator limits from R1 and label them `pinned-by-url-and-date`.

### D5 — Maintainers and reviewers — PARTIAL

- **Update (2026-11-28, maintainer):** the maintainer is GitHub user `@deveshk80`, recorded in `.github/CODEOWNERS` for `skills/`, `tools/`, `.github/` and `evals/` (security gate S7). External domain reviewers are still open and are needed for roadmap task C4.

**Original entry:**

- **Needed by:** Phase 0 (non-blocking); Phase 2/3 reviews.
- **Recommendation:** none. Do not list owners before they volunteer.
- **Safe default:** `CODEOWNERS` absent or comment-only; no reviewer names in skills or README.
- **Note:** the repository currently has no recorded maintainer identity, which also blocks `SECURITY.md` contact details and the README "About the maintainer" section.

### D12 — Repository visibility and commit identity — DECIDED

- **Decision (2026-11-28, maintainer):** keep the repository **private until the v0.1.0 release**, then make it public and turn on gates S1–S3 the same day.
- **Why:** on a free GitHub plan, branch/tag protection, secret scanning with push protection and private vulnerability reporting are only available for public repositories. Going public early would expose an unfinished project.
- **Commit identity:** new commits in this repository use the GitHub noreply address (repo-local `git config user.email`). The 14 commits before this decision carry the maintainer's personal email; history is **not** rewritten, so that address becomes public with the repository. The maintainer accepted this.
- **Pre-publication check (2026-11-28):** full-history scan with the validator's secret patterns found no secrets; no tracked file contains a home-directory path.
- **Already enabled while private:** Dependabot alerts and automated security fixes; `.github/dependabot.yml` for GitHub Actions.

### D23 — Project-context interview skill (direction after external feedback) — DECIDED

- **Feedback (2026-12-11, external reviewer, paraphrased):** the problems the skills cover are general software-engineering problems, and models already know .NET well. What they don't know is how a given project or team wants things set up and maintained, so skills should capture that.
- **Our evidence agrees:** no measurable effect for `dotnet-di-lifetimes` (D19), Sonnet passed the first probe round 8/8, security probes 10/10, and the only gaps found were Haiku-only (message consumers, `HttpClient` lifetime).
- **Decision (2026-12-11, maintainer):** the maintainer has no team conventions to encode, so build a user-run skill that helps each user capture *theirs*: scan the project, confirm what was found, ask only what the code can't show, write a short `AGENTS.md` (plus a `CLAUDE.md` pointer), and update it on later runs. Design: [`docs/design/project-context.md`](design/project-context.md).
- **Resolved design questions:** name `project-context`; .NET backend projects only for v1 (other stacks later as separate reference files); the three existing skills keep shipping unchanged and their rules are reused as interview questions; it lives in this repository as a new skill in the same plugin.
- **Paused:** new knowledge probe rounds, including the third round drafted on 2026-12-10 (`DbContext` concurrency, HTTP idempotency), which was never merged. D16's freeze applies to probes again.
- **Check before release (design section 9):** manual, no new tooling. On 3 .NET projects, compare Claude Code `/init` alone with this skill on the same ordinary tasks using yes/no convention checks. Ship only if the skill wins on at least 2 of 3 projects; otherwise stop.
- **Distribution:** not added to the marketplace entry until that check passes and a release is decided (D10).
- **Check result (2026-12-11):** passed. 0.1.0 scored 24/27 vs `/init` 17/27 and won 2 of 3 projects (tie on the third) ([report](../evals/reports/project-context-vs-init-2026-12-11.md)). The gain came from preferences the code can't show (logging, functional tests, not writing migrations). One gap fixed in 0.1.1: the tests question is now always asked. Shipping still needs a release decision (D10).

### D21 — `dotnet-httpclient-lifetime` skill (roadmap B3) — DECIDED

- **Decision (2026-12-09, maintainer):** write a small skill for the one D20 failure: `HttpClient` lifetime in long-running services. Working name `dotnet-httpclient-lifetime`, `maturity: experimental`.
- **Evidence:** in `hc-implement-price-refresh`, Haiku held an `HttpClient` for the life of a singleton worker in 2 of 3 no-skill runs; Sonnet 0 of 3 ([report](../evals/reports/probes-2026-12-09.md)). `hc-fix-connection-churn` passed on both models.
- **Scope, as D16 set for the consumer skill:** a short `SKILL.md` built on two rules (reuse handlers; don't keep one handler for ever) plus `guardrails.md`. Evaluated once on Haiku with the skill against the two existing `HttpClient` probes, with no new tooling. As with D14, this is a development result: the skill is written against the probe it is tested on.
- **Distribution:** not added to the marketplace entry until the next release, because the entry is pinned to `v0.2.2` and that tag doesn't contain the folder. Shipping it is a separate release decision (D10).
- **Overlap:** `dotnet-di-lifetimes` mentions typed `HttpClient` registrations only as something to inspect; `dotnet/skills` has nothing on `HttpClient` lifetime (checked for D20).

### D20 — Second probe round (scoped lift of D16) — DECIDED

- **Decision (2026-12-09, maintainer):** work on new skills, **probe first**. D16's freeze is lifted for one round of no-skill probes on four topics the maintainer chose:
  1. graceful shutdown and health checks;
  2. caching correctness;
  3. API security gaps from D15's candidate list (SSRF, IDOR);
  4. `HttpClient` lifetime.
- **Scope:**
  - Probes use the existing format (`evals/probes/`) and the existing runner, unchanged: no new runner features.
  - Each probe runs once on Haiku and once on Sonnet. Probes that fail get 3 runs per model, as in the first round.
  - A skill is written only for a topic with a baseline failure (roadmap non-goal: no skill without a scenario where the baseline can fail). Topics with none are dropped and recorded.
  - After this round, the freeze applies again until user reports or a new maintainer decision.
- **Overlap check (2026-12-09):** `dotnet/skills` has no skill on shutdown, health checks, caching, SSRF, IDOR or `HttpClient` lifetime. Its `dotnet-webapi` skill covers `CancellationToken` propagation and request/response types, so this round avoids cancellation and over-posting traps. The first round's resilience probes already cover retries and timeouts, so the `HttpClient` probes target handler lifetime instead.
- **D15:** stays deferred apart from the two security probes in this round.

### D19 — Close roadmap B4 — DECIDED

- **Decision (2026-12-09, maintainer):** roadmap B4 (find a `dotnet-di-lifetimes` scenario where no-skill Haiku fails at least 1 run in 3) is **closed**. No new DI-lifetime scenarios will be built to look for a failure.
- **Why:**
  - Every evaluation passed without the skill: Phase 1 Copilot (45 runs), the Claude Code Haiku matrix (45 runs), and held-out version 2 (9 runs, all arms 3/3). The version 1 held-out gap was a scenario artifact (revision 27).
  - More variants would be the measurement loop D16 stopped, and the roadmap's own B4 note already expected a new topic rather than another DI variant. Phase B probes then found no gap outside message consumers.
- **What stays:** `dotnet-di-lifetimes` remains in the plugin at `maturity: experimental`, with no claimed effect. The guidance is correct and did no harm in any run, and its `guardrails.md` is useful on its own. The README already says current models handle most DI-lifetime fixes.
- **Reopen when:** a user report (B1 issue template) shows an agent making a real DI-lifetime mistake. That report becomes the scenario.
- **Rejected:** building more DI scenarios now (lifts the D16 freeze for an expected null result); dropping the skill (no evidence of harm, no cost to keep).

### D18 — Bundle or merge skills (roadmap C3) — DECIDED

- **Decision (2026-12-02, maintainer):** `dotnet-message-consumers` and `dotnet-di-lifetimes` stay **separate skills**, and **no pack manifest** is added to `packs/`.
- **Why:**
  - The `dotnet-reliability` plugin (`.claude-plugin/marketplace.json`, `plugin.json`) already installs both skills together. A `packs/*.json` listing the same two skills would repeat it and be one more file to keep in sync.
  - The topics don't overlap, and each skill's `description` excludes the other's. A merged skill would need a longer, broader description; on Copilot, activation was already unreliable for conceptual prompts (D13: 7/12 should-activate).
  - Activation evidence supports keeping them narrow: the consumer skill loaded in 6/6 runs on its own consumer tasks ([report](../evals/reports/dotnet-message-consumers-2026-11-29.md)) and in 0/3 runs on an unrelated edit inside consumer code ([C1 report](../evals/reports/dotnet-message-consumers-c1-2026-12-01.md)).
- **Gap:** no run has installed both skills side by side, so cross-activation (one skill loading on the other's task) is untested. Each skill was evaluated alone.
- **Revisit when:** the repository has 4 or more skills, a user asks to install a subset, or a report shows one skill loading on the other's task.
- **Rejected:** a `packs/dotnet-backend.json` manifest (duplicates the plugin); merging into one `dotnet-backend` skill (broader activation, unrelated topics in one file, no evidence for it).

### D17 — Rename to `dotnet-backend-agent-skills` — DECIDED

- **Decision (2026-11-30, maintainer):** the repository is renamed from `dotnet-reliability-skills` to **`dotnet-backend-agent-skills`**.
- **Why:** `TheAngryByrd/dotnet-reliability-skills` (created 2026-09-23, 12 stars on 2026-11-30, "Agent skills for C# and F# reliability testing") already uses the name for an overlapping topic, so search results and links would be confused. D11's GitHub check on 2026-11-28 returned 0 repositories; that search apparently missed it.
- **Availability check (2026-11-30):** GitHub search found no repository named `dotnet-backend-agent-skills` or close to it. Rejected: `claude-dotnet-skills` (taken), `agent-skills-dotnet` (crowded by demo repositories), `dotnet-ai-agent-skills` (close to `mirusser/dotnet-AI-agents-skills`).
- **Done:** GitHub repository renamed (old URLs redirect); README, install guide, marketplace manifest, LICENSE holder and validator text updated. The plugin keeps the name `dotnet-reliability`; the marketplace name changes to `dotnet-backend-agent-skills`, so the install id is `dotnet-reliability@dotnet-backend-agent-skills`. Anyone who added the marketplace under the old name re-adds it. Historical reports, attestations and earlier log entries keep the old name.

### D16 — Refocus on Phase A; freeze evaluation tooling — DECIDED

- **Decision (2026-11-29, maintainer):** stop extending evaluation and probing, and do Phase A (install path, README for users, v0.1 release, go public) before any new skill or topic.
- **Why:** a review found the project drifted from its roadmap. The roadmap said to ship `dotnet-di-lifetimes` as v0.1 before writing more skills, but the work went to Phase B probes, then security probes. Evaluation tooling grew to about 11,000 lines against one skill of about 1,400 lines, with no users. Every evaluation so far says the same thing (current models already handle well-documented .NET practice), and each null result led to more measurement rather than a decision.
- **What it means:**
  - **Evaluation tooling is frozen.** No new probes, runner features or topics. The existing runner, probes and reports stay as they are.
  - **D15 is deferred.** The security probes stay as a record of the null result.
  - **After v0.1, the message-consumer skill (D14) is written small:** guardrails for the two rules Haiku broke, plus a short `SKILL.md`, evaluated once against the two existing consumer probes with no new tooling.
  - **Security controls are reviewed for proportionality** in `docs/security-review-2026-11-29.md`. Most stay. The eval runner's shell-reader denial is recorded as not a security boundary and is relaxed when evaluations resume.
- **Phase A adjustment:** A6 (before/after demo) needs a case where a skill changed the outcome, and none exists for `dotnet-di-lifetimes`. v0.1 ships without A6 rather than inventing one; the README states the measured results honestly.

### D15 — .NET backend security in scope — DEFERRED (D16)

- **Deferred (2026-11-29, maintainer, D16):** the five security probes passed 10/10 on Haiku and Sonnet, so no security skill is justified. No new security probes. Revisit only with user reports (B1) showing agents getting security wrong.

**Original entry:**


- **Decision (2026-11-29, maintainer):** the repository's scope widens from reliability to also cover **.NET backend security**: OWASP-style issues in ASP.NET Core and worker code (injection, insecure deserialization, authorization, secrets, TLS, SSRF, path traversal). The goal is a skill that points out vulnerabilities in code.
- **Probes first:** as with D14, no skill is written until no-skill probes show what models miss. Five security probes were added to `evals/probes/` (two review probes on the same code, one with a general and one with an explicit security prompt; path traversal; SQL injection; TLS validation).
- **Why:** the maintainer asked for a vulnerability-finding skill. Claude Code already ships a general `/security-review`, so the skill must earn its place with probe evidence and .NET-specific depth.
- **Not decided:** the public name (D11, `dotnet-reliability-skills`) stays for now. Whether to rename, or to describe the repository as reliability *and* security, is left for later. The security skill's name and scope follow the probe results.

### D14 — Next skill (roadmap B3) — DECIDED

- **Decision (2026-11-29, maintainer):** the next skill covers **message consumers** on at-least-once queues. Working name `dotnet-message-consumers` (not final; the name is fixed when the skill is written). The roadmap's second B3 skill is **deferred**: no other probed topic produced a baseline failure.
- **Evidence:** `evals/reports/probes-2026-11-29.md`. Over 3 runs per consumer probe, Haiku failed 3 of 6 (no deduplication of redelivered messages 1/3; a settlement failure after a lost lock ends the receive loop 2/3); Sonnet failed 0 of 6. Outbox, retries/resilience and background workers had no failures from either model, in single runs.
- **Scope this implies:** the skill should target smaller models and start from the two observed failures: deduplicate at-least-once deliveries before side effects, and never let a settlement error (lock lost, complete or abandon failing) end the receive loop. Phase C scenarios must start from these baseline failures (roadmap C1), using the probe workspaces as a starting point.
- **Not decided here:** the skill's full scope (ordering, concurrency, poison-message policy), a second skill, and whether to probe the deferred topics with harder variants.

### D13 — Guardrails snippets — DECIDED

- **Decision (2026-11-28, maintainer):** skills may ship an optional `guardrails.md` with up to 10 always-on rules for `CLAUDE.md`, `AGENTS.md` or `.github/copilot-instructions.md`. This is a deliberate exception to "no vendor rule files that duplicate skill content".
- **Why:** activation is unreliable for conceptual questions (Phase 1: 7/12 should-activate), so the most important rules need a path that doesn't depend on the skill loading.
- **Controls:** the snippet only restates `SKILL.md`; the validator enforces a `## Snippet` section, the 10-rule limit, and no URLs, code blocks, approval-skipping or permission changes (gate S5). It is reviewed like `SKILL.md`.

### D9 — Distribution approach — DECIDED

- **Decision (2026-11-28, maintainer):** two install paths, nothing else.
  1. **Claude Code plugin marketplace** (roadmap A2): a `.claude-plugin/marketplace.json` and plugin manifest in this repository. Users run `/plugin marketplace add deveshk80/dotnet-reliability-skills` and `/plugin install`. This is the primary path and the only one marked "tested", because Claude Code is the only agent the maintainer can test on a paid plan (Q1).
  2. **Copy-install guides** in `adapters/` (roadmap A3) for GitHub Copilot, Codex and Cursor: target path, removal steps and an honest test status (free-tier spot check or untested).
- **Not adopted:** custom install scripts and third-party community installers (options b and d). They add code users must trust and the maintainer must review.
- **Controls:** both paths point to a release tag, never `main` (gate S4, `docs/security.md` → "Distribution").
- **Cost:** none expected. A self-hosted marketplace is a file in this public GitHub repository, with no listing fee or approval step; the S1–S3 gates are free for public repositories. Install testing uses the existing Claude plan and free tiers. Submission to any Anthropic-run plugin directory is out of scope for v0.1.0 and was not checked.

**Original entry:**

- **Needed by:** Phase 3.
- **Options:** (a) documented manual copy; (b) reuse an existing community installer; (c) vendor plugin/marketplace packaging; (d) one small reviewed script.
- **Recommendation:** survey first (plan §7.7); prefer reuse; manual copy is sufficient for the first release.
- **Safe default:** manual instructions only.

### D10 — Release model — DECIDED

- **Decision (2026-11-28, maintainer):** SemVer per skill plus repository tags.
  - Each skill keeps its own SemVer in `metadata.version` (`dotnet-di-lifetimes` is 0.1.1), bumped only when that skill changes.
  - The repository is tagged `vMAJOR.MINOR.PATCH` (first: `v0.1.0`, roadmap A8). Tags are what the marketplace entry and copy guides pin to (D9, gate S4); each GitHub release lists the skill versions it contains, with notes from `CHANGELOG.md`.
  - Skills stay `maturity: experimental` until they have an external review (D5) and a published evaluation report.
- **Not adopted:** calendar versioning; repository tags alone (one skill's change would bump all); per-skill versions alone (nothing for installs to pin to).

**Original entry:**

- **Needed by:** Phase 3.
- **Options:** SemVer per skill in `metadata.version`; repository tags; both; calendar versioning.
- **Recommendation:** SemVer per skill + repository tags; `experimental` label until review and eval report exist.
- **Safe default:** SemVer in `metadata.version`; experimental labeling.

### D11 — Public name and availability check — SUPERSEDED by D17 (2026-11-30)

- **Decision (2026-11-28, maintainer):** public name **`dotnet-reliability-skills`**. Repository, README title and LICENSE holder use it. D1's restrictions on the working name are lifted; C6 is closed.
- **Availability check (2026-11-28):** GitHub repository search for `dotnet-reliability-skills` returned 0 repositories. A NuGet search returned no package with that id. No trademark search was done; the name uses ".NET" descriptively as many community repositories do, and the README must not imply Microsoft endorsement.
- **Landscape found during the check:** `dotnet/skills` (official, ~6.4k stars, 116 skills: build, MSBuild, testing, migration, performance, MAUI, EF Core query optimisation); `Aaronontheweb/dotnet-skills` (~1.3k stars, 39 skills, including `microsoft-extensions-dependency-injection`, which overlaps `dotnet-di-lifetimes`); `managedcode/dotnet-skills` (~500 stars, 321 skills, aggregating others). None covers message-consumer reliability, outbox/inbox, idempotency, retry/resilience policy or a production-readiness review. The name was chosen to occupy that gap and to avoid confusion with `dotnet/skills`.
- **Done (2026-11-28):** GitHub repository renamed `engineering-agent-skills` → `dotnet-reliability-skills` (previously `SkillsAI`); GitHub redirects both old URLs. Local folder rename is optional and left to the maintainer.

**Original entry:**

- **Needed by:** before public launch (Phase 3).
- **Why:** "Engineering Agent Skills" is descriptive and likely hard to search; it may collide with existing projects or trademarks. D1 only settled the internal working name.
- **Actions required:** search GitHub, package registries and trademark databases; check domain/handle availability if relevant; confirm with maintainer.
- **Safe default:** do not use the working name in any public-facing artifact.

---

## 4. Maintainer Questions

| ID | Question | Status | Answer / note |
|---|---|---|---|
| Q1 | Which agents can you test? | ANSWERED | VS Code agent only (see Q1 entry) |
| Q2 | What weekly capacity should planning assume (~8–10 h/week)? | ANSWERED | 2026-12-09, maintainer: no time limit. Capacity is no longer what sets the pace; user reports (D2), reviewers (D5) and the D16 evaluation freeze are. It does not lift D16 |
| Q3 | Repo access and delivery method? | ANSWERED | Local files only |
| Q4 | Model-run budget and who approves spend? | ANSWERED | Maintainer approves; $50 cap released for the 45-run Phase 1 matrix (2026-11-20) |
| Q5 | Second-language example? | ANSWERED | .NET-only; state it in README |
| Q6 | First milestone: 2 or 3 skills? | ANSWERED | 3 skills |

**Remaining asks for the maintainer:**

1. D5 — who reviews `.NET`, distributed systems and security claims (roadmap C4).

(Q2 answered and D2 decided; D4 stays PROPOSED with no work blocked on it.)

---

## 5. Consequences and Follow-Ups

| ID | Consequence | Effect on implementation | Status |
|---|---|---|---|
| C1 | Only one agent (VS Code) is available, but launch requires ≥2 | **Closed 2026-11-28:** Claude Code (headless, pinned `claude-haiku-5-5`) 45-run matrix recorded and reported alongside the Copilot results | CLOSED 2026-11-28 |
| C2 | Local-only delivery | Validator must run locally with a documented command; CI configuration is authored but unverified until the maintainer pushes | OPEN |
| C3 | .NET 10 LTS only | `tested-against` records real .NET 10 patch versions; .NET 8/9 must not appear; .NET 11 is STS and not targeted | IN FORCE |
| C4 | DCO+CLA both drafted, neither selected | **Closed 2026-11-28:** DCO adopted (D3); sign-off enforced in CI on pull requests | CLOSED 2026-11-28 |
| C5 | License still open | **Closed 2026-11-28:** MIT `LICENSE` added (D2) | CLOSED 2026-11-28 |
| C6 | Public name still open | **Closed 2026-11-28:** D11 decided (`dotnet-reliability-skills`) | CLOSED 2026-11-28 |
| C7 | Phase 1 benchmark exists but no agent run exists | **Closed 2026-11-28:** 45 scenario runs and 24 activation prompts recorded on VS Code Copilot Chat, report published. No effectiveness claim: three runs per arm is a variance check and activation during the scenario runs is unverified. | CLOSED 2026-11-28 |
| C8 | The skill (1.3) was authored before the no-skill baseline (1.2), which the plan intended to run first | **Closed 2026-11-28:** the no-skill arm was run and the report states that the original ordering was not followed. The skill was written from public .NET guidance, not from baseline observations. | CLOSED 2026-11-28 |

---

## 6. Adopted Assumptions

Not maintainer decisions — reading choices made when converting the source documents into `IMPLEMENTATION_PLAN.md`. Challenge any of them.

| ID | Assumption | Basis | Revisit if |
|---|---|---|---|
| A1 | Execution plan at `docs/IMPLEMENTATION_PLAN.md`; decision log at `docs/decision-log.md` | Brief §4 requires the log; the plan's own path is unspecified | Maintainer prefers another location |
| A2 | The brief is the stricter authority where the two source documents differ | Brief's explicit rules (`license` only after D2; all four scenario types; mandatory log) | A conflict appears that the brief does not cover |
| A3 | Flat `skills/<name>/`; domain in `metadata.domain`; packs are manifests | Plan §7.3, Brief §4 | A host agent requires nested categories |
| A4 | No `scripts/` inside skills; validators live in `tools/validate/` and run in CI only | Plan §14.2, Brief §8 | Maintainer approves a reviewed script after launch |
| A5 | Status claims follow Appendix A of `IMPLEMENTATION_PLAN.md` | Brief rule 3 | — |
| A6 | Validator is dependency-free Python 3 (stdlib only) with a deliberately constrained YAML subset; `skills-ref` reuse deferred | Avoids an unverified third-party dependency; project-specific checks are still needed | A pinned, reviewed `skills-ref` version becomes acceptable |
| A7 | Pack manifests are JSON (`packs/<name>.json`) | Machine-readable without a YAML dependency; simple to validate | A vendor mechanism requires another format |
| A8 | Activation tests are Markdown with `## Should activate` and `## Should not activate` sections | Reviewable without tooling; checked by the validator | A structured format becomes necessary for scoring |
| A9 | Validator self-tests live in `tools/validate/test_validate.py` and generate fixtures in temporary directories | Proves rejection behavior without committing placeholder skills | A proper test framework is adopted |
| A10 | Phase 1 benchmark uses synthetic in-memory scoped units (`ReportingDbContext`, `InMemoryOrderStore`) instead of EF Core or a database | Preserves the lifetime shape, keeps runs deterministic and container-free (D7) | Phase 2 adds a real database |
| A11 | Scenario files keep the agent-visible prompt and hidden defect description in one Markdown file, separated by headings | Reviewable without tooling; a human copies only the prompt | A harness needs machine-separated prompts |

---

## 7. Research Notes

### R1 — Agent Skills specification facts — VERIFIED 2026-11-11

**Sources:** `https://agentskills.io/specification.md` and `https://agentskills.io/` (retrieved 2026-11-11); commit reference `agentskills/agentskills@83021e2` via GitHub API. The specification publishes **no semantic version** and the repository has **no tags**.

| Field | Required | Constraint |
|---|---|---|
| `name` | Yes | 1–64 chars; `a-z`, `0-9`, `-`; no leading/trailing `-`; no consecutive `--`; must equal parent directory name |
| `description` | Yes | 1–1024 chars; state what it does and when to use it |
| `license` | No | License name or bundled license file reference |
| `compatibility` | No | Max 500 chars |
| `metadata` | No | String-keyed map of string values |
| `allowed-tools` | No | Space-separated; experimental; host support varies |

Additional verified points:

- Progressive disclosure: metadata ≈100 tokens; body < 5000 tokens recommended; keep `SKILL.md` **under 500 lines**; reference files loaded on demand.
- File references are relative to the skill root, one level deep; avoid nested chains.
- The spec permits `scripts/`; project policy forbids it in the first release (A4).
- Reference validator exists: `skills-ref validate ./my-skill` (`agentskills/agentskills`). Evaluate reuse as the structural core; a project wrapper is still needed for staleness, project metadata, no-`scripts/`, packs and adapters.
- Spec recommends keyword-rich descriptions — consistent with mandatory activation tests.

**Implication for D4:** pin by URL + retrieval date + commit reference; encode the table above in `tools/validate/`.

### R2 — .NET support status — VERIFIED 2026-11-11

Source: `https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core` (page last updated 2026-11-10).

| Version | Type | Release | End of support | Usable here? |
|---|---|---|---|---|
| .NET 11 | STS | 2026-11-10 | 2028-11-14 | No (not LTS) |
| .NET 10 | LTS | 2025-11-11 | 2028-11-14 | **Yes — baseline** |
| .NET 9 | STS | 2024-11-12 | 2026-11-10 | No (out of support) |
| .NET 8 | LTS | 2023-11-14 | 2026-11-10 | No (out of support) |

### R3 — Claims still unverified (must not appear in skills yet)

| Claim | Verify against | Status |
|---|---|---|
| Kafka version behavior and client library semantics | Official Kafka docs for the chosen version | Not verified |
| RabbitMQ delivery/ack semantics for the chosen version | Official RabbitMQ docs | Not verified |
| VS Code skill discovery path and selection behavior | VS Code official docs + a dated manual test | Not verified (test pending Phase 1) |
| Cursor / Codex / Copilot discovery and behavior | Each vendor's docs + dated test | Not tested (no access — Q1) |
| Any benchmark or activation result | An actual run with recorded conditions | None exist |

### R4 — Local .NET SDK and Phase 1 benchmark verification — VERIFIED 2026-11-12

- **Installation:** official `dotnet-install.sh` (downloaded from `https://dot.net/v1/dotnet-install.sh`, inspected, then run with `--channel 10.0`), installed user-locally to `~/.dotnet`; no sudo.
- **Observed SDK:** `10.0.404` (`dotnet --version`), on macOS 27.2.1 (build 26B131).
- **Benchmark:** the committed fixture fails 4 of 6 xUnit tests with the two seeded scope-validation errors; the reference fix makes 6 of 6 pass.
- **Simplicity check:** the hidden test does not compile before `GetPendingCount()` exists and passes after the one-line method is added.
- **Examples:** `skills/dotnet-di-lifetimes/examples` builds with warnings as errors and prints `All dependency-injection lifetime examples passed.`
- **Not verified:** remote CI, any agent run, any activation result, any benchmark arm, any cost figure.
- Full commands and outputs: `evals/benchmark/VERIFICATION.md`.

### R5 — Maintainer partial attestation; baseline deferred — ATTESTED 2026-11-22

- **Statement (2026-11-22, maintainer):** baseline testing was performed and the checks run passed; the maintainer asked that this confirmation be recorded. The maintainer also stated that **full testing will be done later**.
- **Evidence supplied:** `~/Desktop/di-run1.diff` shows a valid minimal reporting fix and no test or validation changes. `di-run2.diff` is an invalid command capture, `di-run3.diff` was not supplied, and no result cards, transcripts or per-scenario counts were supplied.
- **Attestation record:** `evals/reports/attestations/2026-11-22-baseline.md`.
- **What it supports:** a reported partial pass in the maintainer's environment.
- **What it does not support:** 15 of 15 runs, per-scenario outcomes, agent/model versions, wall time, spend, rubric scores, or any effectiveness claim. It is not independently verified.
- **Effect on task 1.2:** superseded on 2026-11-23/28 by the full 15-run baseline and the other two arms; the attestation remains the record of the earlier partial pass and is not counted separately. Current results: `evals/reports/dotnet-di-lifetimes-2026-11-28.md`.

---

## 8. Change History

| Date | Rev | Change | By |
|---|---|---|---|
| 2026-11-11 | 1 | Log created; D1–D10 and Q1–Q6 opened; A1–A5 adopted; R1 recorded | Agent |
| 2026-11-11 | 2 | Kickoff answers recorded: D1, D3, D6, D8, Q1, Q3, Q5, Q6 resolved; D2 explicitly deferred; D11 added; C1–C6 added; .NET support verified (R2) | Agent, decisions by maintainer |
| 2026-11-11 | 3 | Phase 0 artifacts created: skeleton, validator with 22 self-tests, authoring/eval/architecture/compatibility/security docs, community files, CI workflow (not executed); implementation assumptions A6–A9 added | Agent |
| 2026-11-11 | 4 | Source documents and the execution plan relocated to `docs/` (external change); cross-references updated to match | Agent |
| 2026-11-12 | 5 | Repository directory renamed `SkillsAI` → `engineering-agent-skills` (external change); session working directory moved; implementation snapshot added to the plan | Agent |
| 2026-11-12 | 6 | D7 decided (Phase 1 container-free .NET 10 + xUnit benchmark); `dotnet-di-lifetimes` written with references/examples; scenarios, scoring, activation prompts and report template added; benchmark and examples verified locally (R4); C7 added; no agent run or effectiveness claim | Agent, D7 decided by maintainer |
| 2026-11-20 | 7 | Q4 partially answered: both funding paths chosen (VS Code Copilot seat and a separate API account); spend approval and approver still open, so 1.2/1.4/1.5/1.6 remain blocked; no credentials recorded | Agent, Q4 answered by maintainer |
| 2026-11-20 | 8 | Manual Phase 1 runbook prepared (not executed); C8 logged for authoring the skill before the no-skill baseline; Q4 spend approval still open | Agent |
| 2026-11-20 | 9 | Q4 approved: maintainer is approver, $50 cap released for the 45-run Phase 1 matrix; runs authorized but none executed; C7 stays open until results exist | Agent, Q4 approved by maintainer |
| 2026-11-22 | 10 | Partial baseline attestation recorded (R5): local checks reported passing, but full 15-run baseline deferred; scope, run counts and per-run artifacts missing; no effectiveness claim; task 1.2 `DEFERRED` | Agent, attestation by maintainer |
| 2026-11-23 | 11 | Baseline arm executed: 15 valid runs + 1 preserved invalid attempt; scores re-derived from the Copilot session store after the first pass (D8) | Agent, runs by maintainer |
| 2026-11-24 | 12 | Generic arm (15 runs) and full-skill arm (15 runs) executed from `ffa4153` under deviation D9; skill package hash `c5a43fcb...`; activation unverified in the full-skill arm | Agent, runs by maintainer |
| 2026-11-26 | 13 | Activation set executed (24 prompts, manual, pass 1): should-activate 7/12, should-not 10/10 scorable with 2 invalid; no activation telemetry exists in the client, so citation-based grading is used and labelled proxy | Agent, runs by maintainer |
| 2026-11-28 | 14 | Activation pass 2 trialled a longer `description` (skill 0.1.1); result 3/11 with no target prompt moving and four regressions, so the description was reverted; D10 records that only the 12 should-activate prompts were re-run | Agent, runs by maintainer |
| 2026-11-28 | 15 | First Phase 1 report published (`evals/reports/dotnet-di-lifetimes-2026-11-28.md`); C7 and C8 closed; plan tasks 1.2, 1.4, 1.5 and 1.6 marked DONE; C1 remains open | Agent |
| 2026-11-28 | 16 | D2 decided: MIT `LICENSE` added; README updated; CI gained a .NET job (examples build/run, benchmark fails exactly its seeded tests, reference fix passes); stale "not executed" status text corrected after the Phase 1 report | Agent, D2 decided by maintainer |
| 2026-11-28 | 17 | Q1 revised (paid Claude + free tiers only); headless Claude Code runner `tools/eval/run_claude.py` with self-test and unit tests; runbook `evals/runbook/claude-code-headless.md`; scrubber now removes the "simplicity-control scenario" hint from `OrderService.cs` (it leaked into Phase 1 workspaces); no real headless run yet | Agent, Q1 revised by maintainer |
| 2026-11-28 | 18 | Roadmap rewritten around adoption (Phases A–D in `roadmap.md`): install paths, guardrails snippets, README for users, user-reported failures driving skill choice; `IMPLEMENTATION_PLAN.md` sequencing marked superseded; stale status text fixed; D3, D9, D10, D11 and Q2 listed as the decisions needed for Phase A; usage limits added to the headless runner | Agent |
| 2026-11-28 | 19 | D11 decided: public name `dotnet-reliability-skills` (0 GitHub repositories with that name); D1 superseded, C6 closed; README, LICENSE, validator and plan titles renamed; landscape of existing .NET skill collections recorded and roadmap repositioned on the reliability gap | Agent, D11 decided by maintainer |
| 2026-11-28 | 20 | D3 decided: DCO 1.1 (no CLA); CONTRIBUTING section, PR checkbox and CI sign-off check (`tools/ci/check_dco.sh`, pre-adoption commits exempt); C4 closed | Agent, D3 decided by maintainer |
| 2026-11-28 | 21 | Security review of the plan: validator gains skill-content checks (hidden/bidi/tag characters and pipe-to-shell are errors; HTML comments, encoded blobs and non-allowlisted links warn); runner allow-list drops shell readers and `find`, strips credential-like env vars and redacts secrets from evidence; `security.md` adds the reliability domain checklist and rules for guardrails snippets, distribution and the evaluation harness; roadmap adds security gates S1–S7 before v0.1.0 and a security scenario per new skill | Agent |
| 2026-11-28 | 22 | D12 decided (private until v0.1.0, then public with S1–S3; noreply commit email, history not rewritten); D5 partial (maintainer `@deveshk80` in CODEOWNERS); Dependabot automated security fixes enabled and `dependabot.yml` added for Actions; SECURITY.md interim contact process; history scan clean | Agent, D12 decided by maintainer |
| 2026-11-28 | 23 | GitHub repository renamed to `deveshk80/dotnet-reliability-skills` (D11 completed); local remote updated | Agent, rename requested by maintainer |
| 2026-11-28 | 24 | D13 decided (guardrails snippets allowed, validator-enforced); `skills/dotnet-di-lifetimes/guardrails.md` (7 rules); "My agent got it wrong" issue template (B1, gate S6) linked from README; roadmap A4, B1, S5, S6 done | Agent, D13 decided by maintainer |
| 2026-11-28 | 25 | Claude Code Haiku evaluation published (`evals/reports/dotnet-di-lifetimes-claude-code-haiku-2026-11-28.md`), all 45 runs' evidence committed; C1 closed (second agent tested); compatibility matrix and skill `tested-against` updated | Agent, runs by maintainer |
| 2026-11-28 | 26 | Held-out scenario version 2 (roadmap B4): neutral prompt, shared `OrderDatabase` behind the scoped store, `OrderOutboxOptions.PollInterval`, regenerated reference patch, hidden `WorkerScopePerIterationTests`; runner, selftest (10 cases) and CI updated. Deviation: version 1 held-out results (Phase 1 Copilot, Claude Code Haiku) must not be pooled with version 2. Seeded defects, visible tests and the 4/2 baseline unchanged | Agent, approved by maintainer |
| 2026-11-28 | 27 | Held-out scenario version 2 re-run on Claude Code Haiku (9 runs, evidence committed): all arms pass the hidden scope-per-iteration check 3/3, so the version 1 difference was a scenario artifact; addendum added to the Haiku report; README, roadmap B4 and scenario status updated | Agent, runs by maintainer |
| 2026-11-28 | 28 | D9 decided (Claude Code plugin marketplace + copy guides for Copilot, Codex and Cursor, both pinned to release tags; no scripts or third-party installers; no cost expected); D10 decided (SemVer per skill + repository tags, `experimental` until review and evaluation); roadmap decisions table updated | Agent, D9 and D10 decided by maintainer |
| 2026-11-29 | 29 | D14 decided: next skill is message consumers (Haiku 3/6 baseline failures on the consumer probes, Sonnet 0/6; no failures in other topics); second B3 skill deferred | Agent, D14 decided by maintainer |
| 2026-11-29 | 30 | D15 decided: .NET backend security in scope, probes first; five security probes and review-probe support (answer checks, shared workspaces) added to the probe runner | Agent, D15 decided by maintainer |
| 2026-11-29 | 31 | D16 decided: refocus on Phase A, evaluation tooling frozen, D15 deferred; security proportionality review added (`docs/security-review-2026-11-29.md`) | Agent, D16 decided by maintainer |
| 2026-11-30 | 32 | D17 decided: repository renamed to `dotnet-backend-agent-skills` after a name clash with `TheAngryByrd/dotnet-reliability-skills`; D11 superseded | Agent, D17 decided by maintainer |
| 2026-12-02 | 33 | D18 decided (roadmap C3): skills stay separate, no pack manifest; the plugin is the bundle | Agent, D18 decided by maintainer |
| 2026-12-09 | 34 | D19 decided: roadmap B4 closed; `dotnet-di-lifetimes` stays experimental with no claimed effect; reopen on a user report | Agent, D19 decided by maintainer |
| 2026-12-09 | 35 | Q2 answered: no maintainer time limit; roadmap capacity constraint updated (pace now set by user reports, reviewers and D16, not time); remaining-asks list trimmed to D5 | Agent, Q2 answered by maintainer |
| 2026-12-09 | 36 | D20 decided: second probe round (shutdown/health, caching, SSRF/IDOR, `HttpClient` lifetime), probes only with the existing runner; D16 freeze lifted for this round only | Agent, D20 decided by maintainer |
| 2026-12-09 | 37 | D21 decided: `dotnet-httpclient-lifetime` 0.1.0 written from the D20 failure; evaluated once on Haiku; not in the marketplace entry until the next release | Agent, D21 decided by maintainer |
| 2026-12-11 | 38 | D23 decided: `project-context` interview skill after external feedback; .NET first; knowledge probe rounds paused; `/init` comparison before release | Agent, D23 decided by maintainer |
