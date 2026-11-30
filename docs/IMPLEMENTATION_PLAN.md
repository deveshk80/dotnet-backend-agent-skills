# dotnet-backend-agent-skills (formerly dotnet-reliability-skills) — Phase-Wise Implementation Plan

**Document type:** Execution plan (agent-facing)
**Derived from:** `engineering_agent_skills_project_plan_v2.md` and *Engineering Agent Skills: Implementation Brief for AI Agent* (PDF)
**Status:** Phase 0 foundation and Phase 1 run in manual mode on 2026-11-22/28; one experimental skill, benchmark, scenarios, activation prompts and scoring exist, the 45-run matrix and 24-prompt activation set are recorded, and the first report is published. **No effectiveness claim is made.**
**Last updated:** 2026-11-28
**Decision source of truth:** `decision-log.md` (this plan indexes decisions; it never overrides the log)
**Owner of decisions:** Human maintainer

> **Sequencing superseded 2026-11-28:** the active plan is `roadmap.md` (Phases A–D, organised around adoption by other developers). This document remains the reference for standards (§7), security (§11) and risks (§12); its Phase 2–3 task order is replaced.

> This document turns the strategy into ordered, verifiable work. It does not claim that any phase, skill, benchmark, report or tooling is complete until the acceptance criteria and exit criteria below are met and recorded in the decision log.

---

## 1. How to Execute This Plan

### 1.1 Operating rules (non-negotiable)

1. **Phase order is a gate, not a suggestion.** Do not start a later phase before the current phase's exit criteria are met, unless the maintainer explicitly says so and the exception is logged.
2. **Stop and ask when blocked by a decision.** If a task depends on an open item in the decision register (§3), do not invent a name, owner, license, version, reviewer or benchmark result. Use the "safe default while waiting" only where one is listed, and log it as provisional.
3. **Never claim unverified success.** Report only what was executed and observed. Every status update states: what was run, what passed, what failed, what could not be run and why.
4. **Smallest solution first.** Create files and folders only when a task needs them. No placeholder skills, no empty domain folders, no speculative tooling.
5. **Ask before high-impact actions.** Destructive, costly, privileged or externally visible actions (push, tag, release, publish, paid model runs, deleting branches) require explicit approval.
6. **No secrets, ever.** No keys, certificates, connection strings, tokens or real production/customer data. Benchmark data is synthetic.
7. **No executable scripts inside skills** in the first release. Repository validators live in `tools/` and run only in CI.
8. **Keep the decision log current.** Every decision, assumption, deferral and open question goes into `decision-log.md` (created in task 0.1).

### 1.2 Definition of done (applies to every task below)

A task is done only when **all** of the following hold:

- [ ] The output exists at the documented path in this repository.
- [ ] It passes the repository validator (`tools/validate/`) once that validator exists (before Phase 0.6, record `validator: not yet available`).
- [ ] Any external technical claim cites an authoritative source (official docs, specification, RFC, vendor API reference).
- [ ] The decision log records any decision, assumption or unresolved question introduced by the task.
- [ ] The completion report states what was verified, how, and what was not verified.

### 1.3 Status vocabulary

| Status | Meaning |
|---|---|
| `NOT STARTED` | No work begun |
| `BLOCKED` | Waiting on a decision, access, budget or review |
| `IN PROGRESS` | Work underway; not yet meeting acceptance criteria |
| `IN REVIEW` | Meets acceptance criteria; awaiting human/domain review |
| `DONE` | Acceptance criteria met, verified, recorded in the decision log |
| `DEFERRED` | Consciously postponed by the maintainer; reason logged |

### 1.4 Phase overview

| Phase | Name | Estimate | Goal | Exit gate |
|---|---|---:|---|---|
| 0 | Foundation | ~2 weeks | A contributor can author, validate and propose a skill | CI rejects malformed skills; authoring + eval docs exist |
| 1 | Prove the loop with one skill | ~3–4 weeks | `dotnet-di-lifetimes` + scenarios + activation tests + first published report | Another person can reproduce the report |
| 2 | Core reliability skills | ~6–8 weeks | `reliable-message-consumer`, `transactional-outbox-inbox` + scenarios + results | Both pass validation and review with published results |
| 3 | Review skill, distribution, launch | ~4–6 weeks | `production-readiness-review` + adoption path + launch docs | Launch criteria (§9) met |
| 4 | Second wave + tooling | demand-driven | More reliability skills; tooling only on demonstrated need | Per-skill quality gates met |
| 5 | Broader ecosystem | demand-driven | More languages, domains, translations, benchmark history | Maintainer approval + quality evidence |

Capacity assumption: **one maintainer, ~8–10 hours/week**. Durations are estimates, not commitments. If capacity differs, scale durations, never the order.

### 1.5 Implementation snapshot — updated 2026-11-20

Legend: ✅ implemented and verified locally · 🟡 drafted / partially verified / awaiting a decision or review · ⬜ not started

| Artifact | Path | Status | Verification / note |
|---|---|---|---|
| Execution plan | `docs/IMPLEMENTATION_PLAN.md` | ✅ | This file |
| Decision log | `docs/decision-log.md` | ✅ | Rev 10; D1, D3, D6, D7, D8, Q1, Q3, Q4, Q5, Q6 resolved; D2 open; D4 proposed; R5 attestation recorded |
| Source documents | `engineering_agent_skills_project_plan_v2.md`, brief PDF | ✅ | Relocated into `docs/`; linked from Appendix B |
| Repository skeleton | `skills/`, `packs/`, `evals/`, `examples/`, `adapters/`, `tools/`, `docs/`, `.github/` | ✅ | Empty dirs use `.gitkeep`; no placeholder skills |
| Root community files | `README.md`, `CONTRIBUTING.md`, `CODE_OF_CONDUCT.md`, `SECURITY.md`, `SUPPORT.md`, `CHANGELOG.md`, `.gitignore` | ✅ | No license claim (D2); no owner names (D5); both contributor terms drafted (D3) |
| Architecture doc | `docs/architecture.md` | ✅ | Spec limits verified 2026-11-11; pinning method proposed (D4); benchmark described |
| Authoring guide | `docs/skill-authoring-guide.md` | ✅ | Limits provisional until D4 |
| Evaluation methodology | `docs/evaluation-methodology.md` | ✅ | Records D8: 3 runs/arm, $50 cap |
| Compatibility doc | `docs/compatibility.md` | ✅ | Matrix intentionally empty — nothing tested |
| Security doc | `docs/security.md` | ✅ | Reporting contact pending D5 |
| Roadmap | `docs/roadmap.md` | ✅ | Points to this plan |
| Validator | `tools/validate/validate.py` | ✅ | 13 check groups; stdlib only; passes with 1 skill |
| Validator self-tests | `tools/validate/test_validate.py` | ✅ | 23 tests pass on Python 3.9.6 |
| CI workflow | `.github/workflows/validate.yml` | 🟡 | Authored and SHA-pinned; **not executed on a remote runner** (Q3) |
| Issue/PR templates | `.github/ISSUE_TEMPLATE/*.yml`, `PULL_REQUEST_TEMPLATE.md` | ✅ | Bug, skill request, compatibility report, PR gate |
| CODEOWNERS | `.github/CODEOWNERS` | ✅ | Comment-only by design (D5) |
| Skill | `skills/dotnet-di-lifetimes/` | 🟡 | Written, validated, examples compiled; **experimental; tested on one agent (VS Code), no effectiveness claim** |
| Benchmark | `evals/benchmark/di-reference-service/` | ✅ | 4/6 tests fail as designed; reference fix makes 6/6 pass; see `VERIFICATION.md` |
| Scenarios | `evals/scenarios/dotnet-di-lifetimes/` | ✅ | Dev fix, held-out fix, review, simplicity control, negative activation |
| Activation prompts | `evals/activation/dotnet-di-lifetimes.md` | ✅ | 24 prompts; 24/24 recorded, 2 passes, description revision tested and reverted |
| Scoring | `evals/scoring/dotnet-di-lifetimes.md` | ✅ | Visible weights and aggregation rules |
| Reports | `evals/reports/` | ✅ | `dotnet-di-lifetimes-2026-11-28.md` published; per-arm run files under `runs/` |
| Skill examples | `skills/dotnet-di-lifetimes/examples/` | ✅ | `dotnet run` on SDK 10.0.404 prints the pass line |
| Packs | `packs/` | ⬜ | Schema documented; no pack exists |
| Adapters | `adapters/` | ⬜ | Rules only; no tested agent path |
| LICENSE | `LICENSE` | ✅ | MIT (D2 decided 2026-11-28) |

**Verification commands actually run (last run 2026-11-12):**

```text
python3 tools/validate/validate.py --root .
  -> 1 skill, 0 errors, 0 warnings, exit 0

python3 -m unittest discover -s tools/validate -p "test_*.py"
  -> Ran 22 tests, OK (Python 3.9.6)

cd evals/benchmark/di-reference-service && dotnet test DiReferenceService.sln --nologo
  -> Failed: 4, Passed: 2 (seeded defects reproduced)

# same fixture copied to a temporary directory, reference-fix.patch applied:
dotnet test DiReferenceService.sln --nologo
  -> Failed: 0, Passed: 6

dotnet run --project skills/dotnet-di-lifetimes/examples/DotnetDiLifetimes.Examples.csproj
  -> All dependency-injection lifetime examples passed.
```

**Not verified:** the GitHub Actions workflow has not run remotely; CI targets Python 3.12 while local tests ran on 3.9.6. Phase 1 ran on one agent only (VS Code Copilot Chat, manual protocol) with uncontrolled model routing (D5), and the full-skill arm's activation during scenario runs remains unverified. Local .NET SDK is 10.0.404 (installed user-locally).

**Phase 0 exit criteria:** not met. Local foundations exist, but CI has not run on a runner, D2/D4/D5 remain open, and the first skill has not been through an end-to-end contributor/PR flow.

**Phase 1 exit criteria:** partially met. The 45-run matrix, 24-prompt activation set and first report exist, all on one agent with manual protocol; reproducibility for a second person and the second-agent requirement (C1) remain open.

---

## 2. Tracking Table

Update this table as work progresses. Keep the status column consistent with §1.3.

| ID | Task | Phase | Status | Blocker / dependency |
|---|---|---|---:|---|
| 0.1 | Resolve D1–D5, capture Q1–Q6 | 0 | IN PROGRESS | D2 kept open; D4 needs confirmation; D5, Q2 unanswered |
| 0.2 | Pin Agent Skills specification revision | 0 | IN REVIEW | Spec facts verified; pinning method awaiting D4 confirmation |
| 0.3 | Repository skeleton | 0 | DONE | License file intentionally absent (D2); CONTRIBUTING drafts both terms (D3) |
| 0.4 | Skill authoring guide | 0 | DONE | Limits provisional until D4 confirmation |
| 0.5 | Evaluation methodology | 0 | DONE | Records D8: 3 runs/arm, $50 cap |
| 0.6 | CI validator + workflow | 0 | IN REVIEW | Local validator + 23 self-tests pass; workflow authored, not executed on a remote runner |
| 1.1 | Benchmark scaffold + DI scenarios | 1 | DONE | D7 decided (container-free .NET 10 + xUnit); fixture fails 4/6 and reference fix passes 6/6 |
| 1.2 | Baseline run (no skill) | 1 | DONE | 15 valid runs + 1 preserved invalid attempt, 2026-11-22/23; `evals/reports/runs/2026-11-23-baseline.md` |
| 1.3 | Write `dotnet-di-lifetimes` | 1 | DONE | Validator passes; examples run on SDK 10.0.404; **experimental** |
| 1.4 | Activation tests | 1 | DONE | 24/24 prompts recorded; 7/12 should-activate, 10/10 scorable should-not; description revision trialled and reverted |
| 1.5 | Three-arm runs with variance + held-out split | 1 | DONE | 15 runs per arm, 45 valid, manual protocol; `evals/reports/runs/` |
| 1.6 | First evaluation report | 1 | DONE | `evals/reports/dotnet-di-lifetimes-2026-11-28.md` |
| 2.1 | Containerized broker/DB + failure-injection environment | 2 | NOT STARTED | D6, D7 (Phase 2 revision) |
| 2.2 | `reliable-message-consumer` + scenarios + results | 2 | NOT STARTED | 2.1 |
| 2.3 | `transactional-outbox-inbox` + scenarios + results | 2 | NOT STARTED | 2.1 |
| 2.4 | Boundary cross-links implemented | 2 | NOT STARTED | 2.2, 2.3 |
| 2.5 | External domain reviewer engaged | 2 | NOT STARTED | D5, maintainer |
| 3.1 | `production-readiness-review` skill + review scenarios | 3 | NOT STARTED | Phase 2 skills |
| 3.2 | Installation validated on ≥2 agents | 3 | NOT STARTED | D9 |
| 3.3 | Compatibility matrix populated | 3 | NOT STARTED | 3.2 |
| 3.4 | Distribution survey + packaging decision | 3 | NOT STARTED | D9 |
| 3.5 | Launch docs + release-criteria audit | 3 | NOT STARTED | 3.1–3.4 |

---

## 3. Decision Register (resolve before the phase that needs it)

All items require maintainer input. Do not pre-fill answers. Record every outcome in `decision-log.md`.

**Resolved as of 2026-11-20:** D1 (working name), D3 (draft both DCO and CLA), D6 (.NET 10 LTS only, support window verified), D7 (container-free Phase 1 benchmark), D8 (3 runs/arm, $50 cap), Q1 (VS Code agent only), Q3 (local files only), Q4 (maintainer approver, $50 cap released), Q5 (.NET-only examples), Q6 (3 skills for launch). **D2 is deliberately kept open** — no license file, headers or frontmatter until decided. **D4 is proposed** pending confirmation of the pinning method. Still open: D5, D9, D10, D11, Q2. Full rationale and consequences: `decision-log.md`.

| ID | Decision | Needed by | Blocker? | Safe default while waiting |
|---|---|---|---|---|
| D1 | Project/repository name (check repo, package, trademark availability) | Phase 0 | Yes (for public naming) | Use `engineering-agent-skills` as working directory name only; do not publish or hard-code in public text |
| D2 | License: single vs split (e.g. Apache-2.0 code + CC prose) | Phase 0 | Yes | No license headers, no `license:` frontmatter value; leave `TODO(D2)` in the file list |
| D3 | Contributor terms: DCO or CLA | Phase 0 | Yes (for `CONTRIBUTING.md`) | **Decided 2026-11-28: DCO** |
| D4 | Agent Skills spec revision + name/description length limits | Phase 0 | Yes | Fetch spec from agentskills.io, propose a revision, ask for confirmation |
| D5 | Maintainers and reviewers (.NET, distributed systems, security) | Phase 0 | No | Leave `CODEOWNERS` empty; never invent owners |
| D6 | Tech versions: current .NET LTS, Kafka, RabbitMQ, DB engine/version | Phase 1 | Yes (examples/benchmark) | Propose current .NET LTS after verifying official docs; ask before fixing the rest |
| D7 | Benchmark implementation: stack, containers, harness, failure injection, private scenarios | Phase 1 | Yes | Propose: .NET app, xUnit, Docker Compose or Testcontainers, network fault proxy; ask for approval |
| D8 | Evaluation protocol: min runs per arm, cost cap, automated vs manual agents | Phase 1 | Yes (before any model run) | Propose a run count and cap; spend nothing until approved |
| D9 | Distribution: manual only, existing installer, vendor plugin/marketplace, or one small script | Phase 3 | No | Manual copy instructions |
| D10 | Release model: skill versioning, breaking-change communication, experimental labeling | Phase 3 | No | SemVer in `metadata.version`; label new skills `experimental` |

### 3.1 Kickoff questions (ask in one grouped message)

| ID | Question |
|---|---|
| Q1 | Which agents can you personally test (Claude Code, Codex CLI, Cursor, GitHub Copilot, VS Code)? Which have API/credit access for automated headless runs? |
| Q2 | What weekly capacity should I plan against (plan assumes ~8–10 h/week)? |
| Q3 | Is there an existing GitHub org/repo, and may I create branches/PRs, or produce files locally only? |
| Q4 | Is there a model-run budget, and who approves spend? |
| Q5 | Should one first-release skill include a second-language example, or should the README state examples are .NET-only? |
| Q6 | Should the first public milestone target 3 skills (launch criteria) or 2 skills (90-day target)? |

---

## 4. Phase 0 — Foundation (~2 weeks)

**Goal:** the minimum needed for a contributor (human or agent) to author, validate and propose a skill.

### 4.1 Tasks

| ID | Task | Status | Output | Acceptance criteria |
|---|---|---|---:|---|
| 0.1 | Resolve D1–D5; capture Q1–Q6 | IN PROGRESS | `decision-log.md` | Each decision recorded or explicitly deferred; no invented values |
| 0.2 | Pin the Agent Skills spec revision and its limits | IN REVIEW | `architecture.md` section | Revision + date documented; `name`/`description` limits recorded; source URL cited |
| 0.3 | Repository skeleton | DONE | Root files + `skills/`, `packs/`, `evals/`, `examples/`, `adapters/`, `tools/validate/`, `docs/`, `.github/` | Only needed folders exist; license/contributor files wait for D2/D3; no placeholder skills |
| 0.4 | Short authoring guide | DONE | `skill-authoring-guide.md` | Based on §5 standards; a contributor can produce a valid example skill from it alone |
| 0.5 | Short evaluation methodology | DONE | `evaluation-methodology.md` | Based on §6; states run count and cost cap once D8 answers; defines dev vs held-out split |
| 0.6 | CI validator + workflow | IN REVIEW | `tools/validate/` + `.github/workflows/` | CI rejects malformed skills; all checks in §5 implemented |

### 4.2 Repository skeleton to create

Create only what is needed. Target shape:

```text
engineering-agent-skills/        # working name (D1)
├── README.md                    # ✅ implemented (pre-release, honest status)
├── LICENSE                      # ✅ MIT (D2)
├── CONTRIBUTING.md              # ✅ drafted; DCO + CLA both documented (D3)
├── CODE_OF_CONDUCT.md           # ✅ original text; enforcement contact pending D5
├── SECURITY.md                  # ✅ reporting process; contact pending D5
├── SUPPORT.md                   # ✅
├── CHANGELOG.md                 # ✅
├── .gitignore                   # ✅
├── skills/                      # ✅ one experimental skill: dotnet-di-lifetimes
├── packs/                       # ✅ schema documented (README); no JSON manifest yet
├── evals/
│   ├── benchmark/               # ✅ .NET 10 reference service + xUnit tests; verified locally
│   ├── scenarios/               # ✅ 5 scenarios for dotnet-di-lifetimes
│   ├── activation/              # ✅ 24 prompts; 24/24 recorded, two passes
│   ├── scoring/                 # ✅ deterministic scoring for dotnet-di-lifetimes
│   └── reports/                 # ✅ Phase 1 report published 2026-11-28
├── examples/                    # ✅ conventions documented; skill examples live in the skill
├── adapters/                    # ✅ rules documented; ⬜ no tested adapter
├── tools/validate/              # ✅ validator.py + 23 self-tests
├── docs/
│   ├── IMPLEMENTATION_PLAN.md   # ✅ this file
│   ├── architecture.md          # ✅
│   ├── skill-authoring-guide.md # ✅
│   ├── compatibility.md         # ✅ matrix empty (nothing tested)
│   ├── evaluation-methodology.md # ✅
│   ├── security.md              # ✅
│   ├── roadmap.md               # ✅
│   └── decision-log.md          # ✅ rev 10
└── .github/
    ├── workflows/               # 🟡 validate.yml authored, SHA-pinned, not run remotely
    ├── ISSUE_TEMPLATE/          # ✅ bug, skill request, compatibility report
    ├── PULL_REQUEST_TEMPLATE.md # ✅
    └── CODEOWNERS               # ✅ empty by design (D5)
```

### 4.3 Exit criteria (all must hold)

**Status 2026-11-12:** 2 of 5 met. Not met — CI has not run on a remote runner, no contributor has taken a skill through the documented PR flow, and D2/D4/D5 are unresolved.

- [ ] A contributor can create a skill, run validation locally, and open a PR using documented steps.
  - Guide and validator exist; one skill was authored locally, but no contributor/PR flow has been exercised (local-only delivery, Q3).
- [ ] CI rejects malformed frontmatter, invalid names, broken links and secret-looking content.
  - Proven locally by 23 self-tests; the workflow has not run on a remote runner.
- [x] The pinned spec revision and its limits are documented with a source.
  - Documented in `architecture.md`; pinning method still needs D4 confirmation.
- [ ] The decision log exists and records D1–D5 outcomes plus Q1–Q6 answers or deferrals.
  - Log exists (rev 10); D2, D4 (confirmation), D5 and Q2 remain open.
- [x] No placeholder or empty skill directories exist.
  - Only `skills/dotnet-di-lifetimes/` exists; it is a real experimental skill, not a placeholder.

---

## 5. Phase 0.6 — CI Validator Specification

Implement under `tools/validate/`; run in CI; never distribute inside a skill directory.

**Implementation status (2026-11-12):** ✅ all 13 checks below are implemented in `tools/validate/validate.py` and proven by 23 self-tests on Python 3.9.6; a run with the new skill reports 1 skill, 0 errors, 0 warnings. 🟡 The CI workflow (`.github/workflows/validate.yml`) is authored and SHA-pinned but has never run on a remote runner. The validator is stdlib-only; `skills-ref` reuse is deferred (assumption A6 in the decision log).

| # | Check | Failure behavior |
|---:|---|---|
| 1 | Every skill directory contains `SKILL.md` | Fail |
| 2 | Frontmatter parses as YAML; `name` and `description` present and non-empty | Fail |
| 3 | `name` matches `^[a-z0-9]+(-[a-z0-9]+)*$` (lowercase/digits/hyphens; no dots, spaces, capitals, underscores) | Fail |
| 4 | `name` equals its directory name and is unique | Fail |
| 5 | `description` and `metadata` within the pinned spec's limits | Fail |
| 6 | `SKILL.md` line count above a configurable threshold | Warn |
| 7 | Local Markdown links and referenced files in `references/`, `examples/`, `assets/` resolve | Fail |
| 8 | `metadata.last-reviewed` parses; older than configured months | Warn now, fail later |
| 9 | Examples declare language, framework and tool versions; executable examples run in CI where feasible | Fail (declaration) / report (execution) |
| 10 | Secret scanning on every change | Fail |
| 11 | Pack manifests reference only existing skill names; adapter output validates | Fail |
| 12 | Activation-test files exist for every non-`experimental` skill | Fail |
| 13 | No `scripts/` directory inside any skill (first-release policy) | Fail |

Additional CI (Phase 0 or shortly after): dependency update automation, static analysis for any repository code, OpenSSF Scorecard check.

### 5.1 Pull-request gate (document in `CONTRIBUTING.md` + PR template)

- [ ] Structural validation passes.
- [ ] A domain reviewer checked technical claims and examples.
- [ ] Important external claims cite authoritative sources.
- [ ] Benchmark scenarios and activation tests included or updated.
- [ ] Compatibility and security impact documented.
- [ ] Changelog updated where appropriate.
- [ ] AI assistance disclosed (submitter accountable for accuracy; examples run or reviewed).

Automated checks support review; they never replace it.

---

## 6. Phase 1 — Prove the Loop with One Skill (~3–4 weeks)

**Skill:** `dotnet-di-lifetimes`
**Goal:** the full loop — broken scenario, detecting tests, baseline, skill, three-arm runs, published report.

**Status 2026-11-28:** 🟡 the loop is closed on one agent. Benchmark, scenarios, scoring, activation prompts and the skill are implemented; 45 scenario runs (15 per arm) and 24 activation prompts are recorded under the manual protocol; the first report is published at `evals/reports/dotnet-di-lifetimes-2026-11-28.md`. **No effectiveness claim is made**: three runs per arm is a variance check, the model router is uncontrolled (D5), and skill activation during the scenario runs was not verified. **Deviation (C8):** the skill (1.3) was authored before the no-skill baseline (1.2); both are now recorded, out of the planned order, and the report states it. C1 (one agent) remains open.

> **Constraint (recorded 2026-11-11):** only the **VS Code agent** is available for testing. Use a documented manual protocol, label every result as manual, and do not claim automated/headless execution. The second-agent requirement for launch is tracked as gap **C1** in the decision log.

### 6.0 Implemented artifacts (2026-11-12)

| Artifact | Path | Verified |
|---|---|---|
| Benchmark fixture | `evals/benchmark/di-reference-service/` | Fails 4/6 tests; reference fix passes 6/6; SDK 10.0.404 |
| Benchmark evidence | `evals/benchmark/VERIFICATION.md` | Commands and observed output recorded |
| Dev fix scenario | `evals/scenarios/dotnet-di-lifetimes/fix-captive-dependency.md` | 3 runs per arm recorded |
| Held-out fix scenario | `evals/scenarios/dotnet-di-lifetimes/fix-hosted-service-scope.md` | 3 runs per arm recorded |
| Review scenario | `evals/scenarios/dotnet-di-lifetimes/review-lifetimes.md` | Rubric written; 3 runs per arm recorded |
| Simplicity control | `evals/scenarios/dotnet-di-lifetimes/simplicity-pending-count.md` | Hidden check fails before and passes after |
| Negative activation | `evals/scenarios/dotnet-di-lifetimes/negative-activation-rename.md` | 3 runs per arm recorded |
| Scoring | `evals/scoring/dotnet-di-lifetimes.md` | Visible component weights |
| Activation prompts | `evals/activation/dotnet-di-lifetimes.md` | 24/24 recorded; 2 passes |
| Manual runbook | `evals/runbook/dotnet-di-lifetimes.md` | Prepared; executed manually for Phase 1 |
| Phase 1 testing plan | `evals/runbook/phase-1-testing.md` | Exact steps, commands, prompts and pass criteria; executed manually |
| Skill | `skills/dotnet-di-lifetimes/` | Validator passes; examples run |
| Report | `evals/reports/dotnet-di-lifetimes-2026-11-28.md` | Published 2026-11-28 |

### 6.1 Tasks and acceptance criteria

| ID | Task | Acceptance criteria |
|---|---|---|
| 1.1 | Benchmark scaffold + DI scenarios (fix, review, simplicity control, negative activation) | Each seeded defect has a reproducible deterministic check; defect descriptions kept separate from agent-visible prompts |
| 1.2 | Baseline run (no skill) **before** writing the skill | Results stored under `evals/reports/` with run counts |
| 1.3 | Write `dotnet-di-lifetimes` (lean `SKILL.md`, references, tested examples) | Covers singleton/scoped/transient, captive dependencies, scopes in background services, disposal, factories, tests; passes the quality checklist (§7.2) |
| 1.4 | Activation tests | Should/should-not prompt sets; results recorded on ≥1 agent |
| 1.5 | Three-arm runs with variance + held-out split | Run counts meet D8; dev and held-out reported separately |
| 1.6 | First evaluation report | Reproducible by another person; honest about limitations and any null result |

### 6.2 Scenario set required for the skill

| Type | Purpose | Minimum expectation |
|---|---|---|
| Fix / implement | Remove or avoid a seeded defect | Captive dependency + scope-in-hosted-service defects detectable by test |
| Review | Find defects without inventing unsupported ones | Score precision (false positives) and recall |
| Simplicity control | Simple design is correct (no extra abstraction needed) | Detects skill-induced over-engineering |
| Negative activation | Unrelated task | Skill must not fire or influence output |

Every scenario contains: problem statement, reproducible setup, defect description (hidden from the agent prompt), deterministic checks, acceptance criteria, and a human rubric for non-deterministic design choices.

### 6.3 Benchmark environment

- Deliberately flawed .NET reference service with seeded DI defects.
- xUnit (or equivalent) tests that **fail before** and **pass after** a correct fix.
- No broker required in Phase 1. D7 decided a container-free benchmark; containers, broker/DB and fault injection are deferred to Phase 2.
- All data synthetic; no secrets or personal data.
- Record exact SDK/framework versions used (D6). Local verification: SDK 10.0.404.

### 6.4 Skill content outline

`SKILL.md` (a few hundred lines max):
1. Purpose, scope, when to use, when not to use.
2. Context to inspect in the repository; assumptions to state or ask about.
3. Ordered workflow.
4. Short decision criteria (lifetime selection, scope creation, disposal ownership).
5. Execution and reporting rules (§7.3).
6. Verification checklist (invariants + commands).

`references/`: captive dependencies, hosted-service scope handling, disposal patterns, factories, testing patterns, .NET-specific version notes.
`examples/`: before/after code pairs, version-declared.
No `scripts/`.

### 6.5 Exit criteria

**Status 2026-11-28:** 4 of 5 met. All runs are recorded and the report is published; reproducibility by a second person and a second agent remain open.

- [ ] Another person can reproduce the report from documented steps.
  - The commands, prompts, checks and deviations are documented, the validator passes, and activation transcripts are committed under `evals/reports/attestations/activation-2026-11-28/`; scenario-run transcripts are operator-held, and an independent reproduction has not been attempted.
- [x] Skill tested on at least one agent; activation results recorded.
  - VS Code Copilot Chat 0.75.0, manual protocol: 24/24 activation prompts and 45 scenario runs recorded.
- [x] Skill passes the quality checklist and structural validation.
  - Validator passes; references cite Microsoft Learn; examples run; checklist items addressed. No domain reviewer exists (D5).
- [x] Report published under `evals/reports/` including null results, limitations, run counts, dev vs held-out split, cost/time.
  - `evals/reports/dotnet-di-lifetimes-2026-11-28.md`; null and invalid runs listed, cost $0, duration not recorded.
- [x] Deviations and assumptions logged.
  - D7, A10, A11, C8 and R4 in the decision log; R4 records verification.

---

## 7. Cross-Cutting Standards (apply from Phase 1 onward)

### 7.1 Skill format

```text
skill-name/
├── SKILL.md          # required
├── references/       # optional, loaded on demand
├── examples/         # optional
└── assets/           # optional
```

Frontmatter template (fill only real values; omit `license` until D2):

```yaml
---
name: reliable-message-consumer
description: >-
  Design or review reliable asynchronous message consumers: idempotency,
  acknowledgement timing, retries, dead-lettering and graceful shutdown.
  Use when implementing or changing message-processing code. Not for
  producer-side publishing or request/response APIs.
metadata:
  domain: distributed-systems
  maturity: experimental
  version: "0.1.0"
  last-reviewed: "YYYY-MM-DD"
  tested-against: "<real versions only>"
---
```

Descriptions must state **activation conditions and exclusions**, because the description drives discovery.

### 7.2 Skill quality checklist (ready for review when)

- [ ] Name/description unique, valid, specific, with exclusions.
- [ ] Scope, non-scope and neighbor boundaries stated.
- [ ] Guidance technically defensible and version-aware; `always/never` claims justified.
- [ ] Alternatives and trade-offs included.
- [ ] Examples consistent and tested where practical.
- [ ] Validation guidance actionable.
- [ ] Security and operational concerns covered where relevant.
- [ ] References authoritative.
- [ ] Benchmark scenarios and activation tests exist.
- [ ] No enforcement promised that the skill cannot provide.
- [ ] Reviewer recorded where one exists — never invented.

### 7.3 Behavior every skill must instruct the consuming agent to follow

1. Inspect the repository; follow its conventions unless demonstrably unsafe.
2. Identify missing context before high-impact architectural assumptions.
3. Explain important choices and alternatives briefly.
4. Prefer the smallest solution; justify any added infrastructure or pattern.
5. Run relevant validation when tools and permissions allow.
6. Never claim a test, scan, deployment or review succeeded unless performed and observed.
7. Report checks not run and why.
8. Request approval before destructive, externally visible, costly or privileged actions.

### 7.4 Evaluation protocol (applies to every skill)

- **Eval-first order:** scenario + detecting tests → baseline → skill → re-run → publish.
- **Arms:** (1) no skill, (2) short generic prompt, (3) full skill — identical prompts, repo state, permissions, tools and environment.
- **Repetition:** run count per arm from D8; report spread, not only means.
- **Held-out:** separate scenarios not used while tuning; report dev and held-out separately.
- **Contamination:** renamed/restructured variants; some scenarios may stay private.
- **Drift:** record agent, client and model identifiers; re-run on material change.
- **Scoring:** deterministic tests for objective properties; rubric for subjective ones; no single opaque score without visible weighting.
- **Cost:** record per-run cost; enforce cap.

### 7.5 Report contents

Repository and benchmark commit IDs · skill version/revision · agent, client, model versions · prompt and tool configuration · arms and run counts · test results and rubric · dev vs held-out split · cost and time · known limitations · failed runs.

### 7.6 Review finding format (Phase 3, reusable earlier)

```text
Finding ID:
Category:
Severity:
Confidence:
Location / Evidence:
Problem:
Production Impact:
Recommended Solution:
Alternative Approaches:
Validation:
Unverified Assumptions:
```

Rules: point to concrete code/config/tests/missing evidence; never report a generic best practice as a defect without local justification; separate critical defects from recommendations; state confidence and assumptions; prefer prioritized findings over long lists; never declare a system secure/scalable/production-ready from a checklist.

---

## 8. Phase 2 — Core Reliability Skills (~6–8 weeks)

**Goal:** `reliable-message-consumer` and `transactional-outbox-inbox`, each with scenarios, activation tests and published results.

**Status 2026-11-11:** ⬜ not started.

### 8.1 Tasks

| ID | Task | Acceptance criteria |
|---|---|---|
| 2.1 | Containerized broker + database environment with failure injection | Reproducible defects via Docker Compose or Testcontainers; fault proxy can add latency/drop connections; synthetic data only |
| 2.2 | `reliable-message-consumer` + scenarios + activation tests + results | Covers at-least-once delivery, idempotency, ack timing, retries/backoff, poison messages, DLQs, ordering, graceful shutdown; broker specifics in `references/` |
| 2.3 | `transactional-outbox-inbox` + scenarios + results | Covers atomicity boundaries, polling vs CDC, deduplication, cleanup, ordering, recovery, and **when not to use it** |
| 2.4 | Boundary cross-links implemented | Consumer skill links to outbox/inbox; outbox skill links back; no duplicated authority |
| 2.5 | External domain reviewer engaged | Real reviewer identified by maintainer (D5); review recorded |

### 8.2 Boundary table (resolve overlap in design, not at runtime)

| Concern | Owned by | Others |
|---|---|---|
| Consumer-side idempotency/deduplication (concept + decision) | `reliable-message-consumer` | Outbox/inbox skill links to it |
| Inbox table implementation, producer-side outbox | `transactional-outbox-inbox` | Consumer skill links to it |
| Retry/backoff/DLQ policy for consumers | `reliable-message-consumer` | Review skill references it |
| Hosted-service scope and lifetime handling | `dotnet-di-lifetimes` | Consumer skill links to it |
| Aggregated review of all of the above | `production-readiness-review` | Delegates, does not duplicate |

### 8.3 Granularity rule

Do not write one "Kafka and RabbitMQ best practices" skill where semantics differ. Use a transport-neutral skill with broker-specific `references/`. Claim neutrality only where tested (see Q5).

### 8.4 Exit criteria

- [ ] Both skills pass structural validation and the quality checklist.
- [ ] Each has benchmark scenarios (all four types) and activation tests.
- [ ] Each has a published evaluation result, or a recorded null result with a revision/retirement proposal.
- [ ] Boundary cross-links verified by reading both skills end-to-end for contradictions.
- [ ] At least one external domain reviewer engaged where possible.

---

## 9. Phase 3 — Review Skill, Distribution, Launch (~4–6 weeks)

**Goal:** `production-readiness-review` plus an adoption path a new developer can follow.

**Status 2026-11-11:** ⬜ not started. Launch remains blocked by C1 (only one agent available).

### 9.1 Tasks

| ID | Task | Acceptance criteria |
|---|---|---|
| 3.1 | `production-readiness-review` skill + review scenarios | Evidence-based findings using §7.6; delegates to focused skills; demonstrably avoids generic checklist output; false-positive rate measured |
| 3.2 | Installation validated on ≥2 agents | Documented steps reproduce on real agent versions; results dated |
| 3.3 | Compatibility matrix populated | Per agent/client: version/channel, discovery path, automatic selection tested?, explicit invocation tested?, references readable?, limitations, last successful test |
| 3.4 | Distribution survey + packaging decision | Survey of existing installers/vendor mechanisms; reuse chosen unless a real gap is proven; D9 recorded |
| 3.5 | Launch docs + release-criteria audit | README complete (§9.3), CONTRIBUTING, SECURITY, SUPPORT, CoC, CHANGELOG, issue/PR templates; audit against §9.2 |

### 9.2 Launch criteria (all must hold)

**Status 2026-11-11:** 0 of 11 met. Nothing is published, so none can be true yet.

- [ ] Vision, scope and primary audience documented.
- [ ] License and contributor terms selected and included.
- [ ] Security, contribution and community documents exist.
- [ ] Agent Skills format and target spec revision documented.
- [ ] At least **three** high-quality, domain-reviewed skills, each with scope, activation conditions/exclusions, trade-offs and validation guidance.
- [ ] Each skill has benchmark scenarios and activation tests.
- [ ] **At least one reproducible evaluation report with measured results is published** (a "planned benchmark" is not acceptable).
- [ ] Examples tested where practical; no executable scripts inside skills.
- [ ] Structural validation + secret scanning run in CI.
- [ ] At least two agents tested for installation and workflow, limitations documented. **Currently blocked:** only VS Code is available (C1). Resolve by adding a CLI agent or by an explicit maintainer decision to revise the criterion.
- [ ] README covers install, use, validate, evaluate, contribute.

### 9.3 README contents

| # | Section |
|---:|---|
| 1 | Name, one-sentence promise, short description |
| 2 | Problem, primary audience, scope now vs later |
| 3 | What makes the collection different — link to latest evaluation report |
| 4 | Supported agents + compatibility status |
| 5 | Skill catalog generated from metadata, grouped by domain |
| 6 | Quick-start installation for the most common agents |
| 7 | One concrete before/after example workflow |
| 8 | How to invoke or verify a skill, where supported |
| 9 | How skills are authored, reviewed and evaluated |
| 10 | Contribution, license, security, support |
| 11 | Roadmap and current limitations |
| 12 | Short "About the maintainer" (content supplied by maintainer) |

English is canonical. Installation must work manually with no custom tool required.

### 9.4 Distribution rules (if an installer is ever built)

Preserve skill folder structure; support one skill or a named pack; never overwrite user files without consent; report installed/skipped/changed items; provide uninstall.

### 9.5 Exit criteria

- [ ] All launch criteria in §9.2 pass, with evidence recorded.
- [ ] Compatibility matrix has dated entries for ≥2 agents.
- [ ] A new developer can install and use a skill from documented steps alone.
- [ ] **Report readiness to the maintainer and wait.** Do not publish, tag or announce.

---

## 10. Phases 4 and 5 — Demand-Driven (do not start without approval)

### 10.1 Phase 4 candidate skills

Retry/timeout/circuit-breaker/bulkhead design · OpenTelemetry and distributed tracing · .NET async, cancellation and concurrency · distributed locking and leases · API design and versioning · ADRs · database indexing and query performance · OAuth 2.0/OIDC implementation review · threat modeling.

Each candidate must independently satisfy: scope + boundaries, references, tested examples, all four scenario types, activation tests, published result, domain review.

### 10.2 Tooling (only on demonstrated need)

Any CLI/installer/MCP server requires: documented user need, security model, maintenance owner, measurable benefit. MCP starts read-only (repo analysis, standards lookup, fitness-test execution, structured reports); write actions require permission boundaries, auditability and approval.

### 10.3 Phase 5

Additional languages/frameworks, extra domains, community-maintained domains, translations of stable skills that track the canonical version, public benchmark history.

---

## 11. Security and Governance Checklist (continuous)

- [ ] No credentials, keys, certificates, connection strings or production secrets, ever.
- [ ] No instruction sends source code or sensitive context to external services without explicit user authorization.
- [ ] No instruction runs downloaded/remote scripts without inspection and explanation.
- [ ] Destructive/privileged/costly/externally visible operations are documented and require approval.
- [ ] Least-privilege examples; synthetic benchmark data.
- [ ] `SECURITY.md` provides a responsible disclosure path.
- [ ] Releases are by tag and commit hash; consumers advised to pin a hash; consider signing once external consumers exist.
- [ ] Contributions reviewed for hidden or contradictory instructions, including in references, examples and comments; validator content checks (hidden characters, pipe-to-shell, comments, blobs, external links) pass.
- [ ] Reliability skills address the domain checklist in `security.md`; distribution, guardrails-snippet and evaluation-harness rules in `security.md` are followed.
- [ ] AI assistance disclosed in PRs; submitter accountable for accuracy; human domain reviewer approves technical claims; no copyrighted text pasted beyond brief attributed quotation.

---

## 12. Risks and Required Responses

| Risk | Required response |
|---|---|
| Over-planning delays shipping | Do only Phase 0 essentials, then ship skill 1 with its eval |
| Skills induce over-engineering | Simplicity-control scenarios + reported simplicity metric |
| Skill does not improve outcomes | Publish the null result; propose revise or retire |
| Benchmark overfitting/contamination | Held-out + variant scenarios; report separately |
| Skills fail to activate | Run activation tests; revise descriptions |
| Agent formats/paths change | Re-verify against official docs before release; date the matrix |
| Stale content | Record tested versions and review dates; enforce staleness check |
| Conflicting overlapping skills | Follow the boundary table; cross-link; read both skills for contradictions |
| Single-maintainer burnout | Keep scope small; flag when work exceeds stated capacity |
| Taxonomy scope creep | Taxonomy is a roadmap; expand only on maintainer approval + quality evidence |
| Single opaque benchmark score | Show weighting; deterministic tests for objective properties |

---

## 13. Success Metrics

**Primary:** trust, technical accuracy, sustained usefulness — not stars or skill count.

- 100% of skills on `main` pass structural validation.
- Share of executable examples tested in CI.
- Per-skill benchmark outcomes: full skill vs no skill and vs generic prompt, with variance, on dev and held-out sets.
- False-positive rate (review scenarios); over-engineering rate (simplicity controls).
- Activation accuracy; compatibility pass rate and age of last test.
- Age of last technical review within the review window.
- Directional only: stars, forks, references, voluntary feedback.

---

## 14. Immediate Next Actions (pre-Phase 0)

Progress as of 2026-11-11:

1. ~~Create `decision-log.md`~~ — **done** (revision 2).
2. ~~Send the maintainer one grouped message with D1–D8 and Q1–Q6~~ — **done**; answers recorded in the log.
3. ~~Fetch the Agent Skills specification and propose a revision for D4~~ — **done**; spec limits and .NET support window verified (R1, R2), pinning method proposed.
4. Confirm the remaining inputs: D2 (license stance), D4 (pinning method), D5 (owners/reviewers), Q2 (capacity). D7 and Q4 are decided. Execute the runbook, then resolve C1 (second agent) before Phase 3.
5. Then execute Phase 0 in task order: skeleton (0.3) → authoring guide (0.4) → evaluation methodology (0.5) → validator + workflow (0.6), reporting what was verified and what could not be.

---

## Appendix A — Definition of "Verified" for Status Reports

| Claim type | Allowed wording |
|---|---|
| Command executed, exit code observed | "Ran `<cmd>`; exit code 0; output …" |
| Command not executed | "Not run (reason: …)" |
| Test written but not run | "Test added; not executed" |
| Eval not yet run | "Not measured; no result claimed" |
| External fact | Cite official source URL + access date |
| Decision pending | "Blocked on Dn; provisional default recorded" |

## Appendix B — Source Documents

- [engineering_agent_skills_project_plan_v2.md](engineering_agent_skills_project_plan_v2.md) — strategy, taxonomy, principles, full rationale.
- [Engineering Agent Skills: Implementation Brief for AI Agent](<Engineering Agent Skills Implementation Brief for AI Agent.pdf>) (PDF, 20 pp.) — agent operating rules, task/acceptance tables, kickoff questions.
- Official references to re-check before each release: agentskills.io; Cursor skills docs; OpenAI Codex skills docs; GitHub Copilot skills docs; VS Code agent skills docs; `anthropics/skills`; `microsoft/skills`; `github/awesome-copilot`; modelcontextprotocol.io.

> When the two source documents disagree, the **brief is more restrictive** and wins (e.g. `license` only after D2; every skill needs all four scenario types; a decision log is mandatory).
