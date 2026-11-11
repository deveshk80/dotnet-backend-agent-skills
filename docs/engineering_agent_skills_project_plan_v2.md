# Engineering Agent Skills
## Revised Project Plan (v2): Reliability-Focused Engineering Skills for AI Coding Agents

**Working project name:** Engineering Agent Skills *(placeholder; see Open Decisions)*
**Positioning:** Evidence-backed production engineering skills for AI coding agents, starting with backend and distributed-systems reliability
**Document status:** Revised proposal v2, incorporating architecture review feedback
**Last updated:** 2026-11-11

> This is a strategic and technical plan. It is not a claim that the repository, skills, benchmark, adapters or tooling have been implemented. A summary of what changed from v1 is in the Appendix.

---

## 1. Executive Summary

Engineering Agent Skills is an open-source collection of production-minded engineering workflows that help AI coding agents design, implement, test, review and operate reliable software.

The project starts from a recurring problem: AI coding agents generate code quickly but often miss system-level constraints. Typical misses include incorrect dependency-injection lifetimes, non-idempotent message consumers, unsafe retries, poor transaction boundaries, missing observability and insecure defaults.

Each skill packages reusable engineering knowledge in the open Agent Skills format. It states when it applies and when it does not, what context to inspect, the alternatives and trade-offs, a recommended workflow, failure modes and how to verify the result.

Three commitments define the project:

1. **Guidance is not enforcement.** Skills guide an agent. Tests, static analysis, architecture tests, scanners and CI/CD controls provide independent validation.
2. **Claims are measured.** Every skill ships with benchmark scenarios, and the project publishes measured results, including cases where a skill does not help.
3. **Depth over breadth.** A few excellent, evaluated skills come before a large catalog.

### One-sentence promise

> Reusable engineering workflows that measurably help AI coding agents make better, more explainable and more verifiable backend engineering decisions.

---

## 2. Vision, Mission and Positioning

### 2.1 Vision

Make high-quality engineering practice more accessible by helping AI coding agents apply practical software engineering knowledge, starting where agent mistakes are costly and subtle: reliability and correctness in backend and distributed systems.

### 2.2 Mission

Build and maintain an open, portable, evidence-informed library of engineering skills. Improve it through working examples, automated validation, repeatable evaluation and community review.

### 2.3 Positioning and wedge

The space already has credible publishers (agent vendors and platform companies publish skills repositories). This project should not compete on volume or breadth. Its wedge is:

> **Reliability and correctness skills for backend and distributed systems, starting with .NET, each backed by a reproducible benchmark.**

The long-term taxonomy (Section 6) is broader, but the README, first release and early marketing speak to one focused audience.

### 2.4 Primary persona

**Primary:** Backend engineers, tech leads and architects on teams that already use AI coding agents, working on services with asynchronous messaging, background processing and databases (initially in .NET).

**Secondary (served, not targeted):** platform and security engineers, open-source contributors, learners, other language ecosystems.

### 2.5 What makes this project different

1. **Measured value:** benchmark scenarios, baseline vs. skill-assisted runs and published limitations.
2. **Architecture depth:** why a design is appropriate, when it is not, and the trade-offs it introduces.
3. **Production awareness:** failure handling, security, operations and cost where relevant.
4. **Implementation quality:** tested examples and commands, not only abstract advice.
5. **Honest verification:** skills require agents to separate checks they ran from checks they only recommend.
6. **Trust and maintenance:** authoritative references, recorded tested versions, enforced review dates.
7. **Portability:** open format with thin adapters.

The repository will not claim to be the only source of such skills. It earns trust through depth, transparency and evaluation results.

---

## 3. Problem Statement

AI coding agents such as Claude Code, Cursor, GitHub Copilot and OpenAI Codex accelerate implementation, but generated code can be incomplete or inappropriate when a task needs system-level context and production judgment.

Recurring risks include:

- Incorrect DI lifetimes, captive dependencies and disposal errors in .NET.
- Missing idempotency or deduplication in message consumers.
- Unsafe retries, retry storms and unbounded queues.
- Incorrect dead-letter, poison-message and replay strategies.
- Confusing delivery guarantees with end-to-end processing guarantees.
- Wrong transaction boundaries across databases and brokers; missing outbox/inbox patterns.
- Poorly designed distributed locks or leases.
- Missing timeouts, cancellation, backpressure or graceful shutdown.
- Weak authentication, authorization, secret handling or input validation.
- Inadequate observability and operational readiness.
- **Over-engineering:** adding complexity (an outbox, a saga, a new broker) where a simpler design suffices.

The goal is not to force one architecture. It is to help an agent inspect context, identify constraints, weigh alternatives, explain its decision and validate the result as far as its tools allow.

---

## 4. Product Principles and Non-Goals

### 4.1 Principles

1. **Context before prescription:** inspect the repository and state or request missing constraints first.
2. **Trade-offs over absolutes:** avoid "always" and "never" without decision criteria.
3. **Simplicity first:** prefer the smallest solution that meets the requirements; treat unnecessary complexity as a defect.
4. **Evidence over assertion:** prefer official documentation, specifications and reproducible tests.
5. **Verify whenever possible:** run relevant tests and checks when the environment allows.
6. **Honest verification:** distinguish checks executed, checks recommended and checks that could not be run.
7. **Least privilege and safe execution:** no assumption of permission to expose secrets, reach external systems or perform destructive operations.
8. **Progressive disclosure:** keep `SKILL.md` focused; load detail on demand.
9. **Version awareness:** record tested versions and review dates; never present stale guidance as current.
10. **Small, composable skills** with clear boundaries.
11. **Measure before claiming:** no effectiveness claim without a published evaluation.

### 4.2 Non-goals for the initial release

- Guaranteeing an agent follows every instruction.
- Replacing engineering judgment, security review or production approval.
- Enforcing architectural rules through Markdown alone.
- Building a proprietary agent, model, MCP server or CLI.
- Supporting every language, framework, cloud or agent on day one.
- Prescribing microservices, CQRS or event sourcing.
- Claiming a benchmark score proves universal engineering quality.
- Shipping executable scripts inside skills (see Section 14).

---

## 5. Users and Main Use Cases

| User | Example use case | Expected value |
|---|---|---|
| **Backend engineer (primary)** | Implement a reliable event consumer or background worker | Idempotency, retries, ordering and failure handling considered |
| **Tech lead / architect (primary)** | Review a proposed design or service before release | Structured, evidence-based findings and trade-offs |
| Platform engineer | Review operational readiness | Better observability and resilience practices |
| Security engineer | Review an application change | Security considerations and validation prompts |
| Engineering manager | Establish reusable team practices | Shareable, reviewable guidance |
| Open-source contributor | Add a skill for a new technology | Standard authoring, validation and contribution process |

---

## 6. Scope and Domain Taxonomy

The taxonomy is a **roadmap and metadata vocabulary**, not a list of folders to create. Empty categories are acceptable; low-quality placeholder skills are not.

| Domain | Example topics | Priority |
|---|---|---|
| Distributed systems and event-driven architecture | Kafka, RabbitMQ, idempotency, outbox/inbox, retries, ordering, delivery semantics, locking | **High (launch focus)** |
| Backend engineering (.NET first) | DI, async, concurrency, hosted services, memory and performance | **High (launch focus)** |
| Reliability and observability | OpenTelemetry, resilience, SLI/SLO, graceful shutdown | High (second wave) |
| Software architecture | ADRs, system design, modular monoliths, API design, threat modeling | Medium |
| Application security | OWASP, OAuth 2.0 / OIDC, secrets, supply chain | Medium |
| Databases | PostgreSQL, SQL Server, indexing, transactions, migrations | Medium |
| Cloud and infrastructure | AWS, Azure, containers, Kubernetes, IaC, cost | Later |
| DevOps and platform engineering | CI/CD, deployments, release management | Later |
| AI and agent engineering | RAG, tool calling, evaluation, MCP security | Later |
| Frontend, mobile, specialized domains | | Community-led / later |

### Boundaries

- Prefer a technology-neutral skill when the underlying problem is genuinely shared.
- Use technology-specific reference files (or separate skills) when broker, database, cloud or framework behavior differs materially.
- Do not combine unrelated concerns to reduce directory count.
- Make versions and infrastructure assumptions explicit.

---

## 7. Skills Format and Cross-Agent Compatibility

### 7.1 Adopt the Agent Skills format

Use the open Agent Skills directory format as the canonical format.

```text
skill-name/
├── SKILL.md          # required
├── references/       # optional: detailed material, loaded on demand
├── examples/         # optional
└── assets/           # optional
```

(`scripts/` is deliberately omitted from the first release; see Section 14.)

`SKILL.md` uses YAML frontmatter plus Markdown. `name` and `description` are required. Project-specific fields (version, domain, maturity, review date, tested-against versions) live under `metadata` and are validated by repository tooling. The project pins and records the specification revision it targets and re-checks it before each release. Confirm the specification's current limits for name and description length when pinning.

### 7.2 Skill naming rules

- Names are lowercase letters, digits and hyphens only, matching the specification, with the directory name identical to `name`.
- No leading dots, spaces, capitals or underscores. For example, use `dotnet-di-lifetimes`, not `.NET dependency-injection-lifetimes`.
- Technology prefixes (`dotnet-`) are used only for technology-specific skills.
- The validator rejects violations in CI.

### 7.3 Flat layout, domain as metadata

Most agents scan only the top level of their skills directory, so a nested `skills/<domain>/<skill>/` layout forces installers to flatten it and makes manual installation error-prone.

**Decision:** use a **flat** layout, `skills/<skill-name>/`, and record the domain in `metadata.domain`. The README catalog (generated from metadata) provides domain-grouped browsing. Domain "packs" are lists of skill names in a manifest, not folders.

### 7.4 Progressive disclosure

`SKILL.md` carries the workflow, decision guidance and pointers. Long technology notes, anti-pattern catalogs, trade-off tables and examples go in `references/`, and `SKILL.md` states exactly which file to read and when.

**Size guidance:** aim for a `SKILL.md` of a few hundred lines at most. CI warns above a configurable threshold. Detailed content does not belong in the entry file.

### 7.5 Skills vs. always-on instructions vs. validation tools

- **Skills:** specialized workflows considered when relevant.
- **Always-on instructions** (`AGENTS.md`, `CLAUDE.md`, Copilot instructions): small, repository-wide conventions.
- **Deterministic tools:** tests, linters and scanners that verify specific properties.

Do not duplicate skill content into vendor-specific rules. Keep any adapter file concise and generated from an identified source.

### 7.6 Compatibility targets (verify before every release)

The following are project-level discovery locations documented by the respective ecosystems when this plan was written. Behavior varies by product and version, so validate each in a documented compatibility test before release.

| Agent / environment | Project-level skills location | Related instruction mechanism |
|---|---|---|
| OpenAI Codex | `.agents/skills/` | `AGENTS.md` |
| Cursor | `.cursor/skills/` and `.agents/skills/` | `.cursor/rules/*.mdc` |
| Claude Code | `.claude/skills/` | `CLAUDE.md`, `.claude/rules/` |
| GitHub Copilot | `.github/skills/` | `.github/copilot-instructions.md`, `.github/instructions/*.instructions.md` |
| VS Code agent customizations | Depends on selected agent/harness | Agent-specific instructions |

Do not imply identical discovery, frontmatter handling, invocation, tool access or automatic selection across agents.

### 7.7 Distribution: reuse before building

Before writing any installer, survey existing community installers and plugin or marketplace mechanisms offered by agent vendors, and evaluate packaging the repository for them. Build a custom installer only if the survey shows a real gap.

For the first release, documented manual installation (copy a skill folder to the agent's directory) plus, if needed, one small, reviewed, non-destructive script is sufficient. Any installer must:

- Preserve the skill folder structure and avoid independent copies of content.
- Support one skill or a named pack.
- Never overwrite user files without explicit consent.
- Report what it installed, skipped or changed.
- Provide uninstall.

### 7.8 Compatibility matrix

Maintain, per agent and client: tested version or channel, discovery path, whether automatic selection and explicit invocation were tested, whether references were readable, known limitations and date of last successful test. Never claim universal compatibility because files are Markdown.

---

## 8. Skill Authoring Standard

Every skill follows a common quality standard, proportional to the problem. Do not add boilerplate to look complete; a section that does not apply is omitted or marked briefly.

### 8.1 Frontmatter (illustrative)

```yaml
---
name: reliable-message-consumer
description: >-
  Design or review reliable asynchronous message consumers: idempotency,
  acknowledgement timing, retries, dead-lettering and graceful shutdown.
  Use when implementing or changing message-processing code. Not for
  producer-side publishing or request/response APIs.
license: Apache-2.0
metadata:
  domain: distributed-systems
  maturity: experimental
  version: "0.1.0"
  last-reviewed: "YYYY-MM-DD"
  tested-against: "dotnet 10; kafka X.Y; rabbitmq X.Y"   # fill with real versions
---
```

Notes:

- The `metadata` convention is a repository convention, not a claim that every host interprets it.
- The license is illustrative until the license decision is made.
- Descriptions are concise and specific, and include both **activation conditions and exclusions**, since the description drives discovery.
- Descriptions are tested (see activation testing, Section 10.4).

### 8.2 Content layout: what goes where

| Content | Location |
|---|---|
| Purpose, scope, when to use / not to use | `SKILL.md` |
| Context to inspect and assumptions to state or ask about | `SKILL.md` |
| Recommended workflow (ordered steps) | `SKILL.md` |
| Decision guidance (short criteria and pointers) | `SKILL.md` |
| Execution and reporting rules (Section 8.3) | `SKILL.md` |
| Verification checklist (invariants, commands) | `SKILL.md` |
| Anti-patterns and failure modes (detailed) | `references/` |
| Trade-off tables and alternatives (detailed) | `references/` |
| Technology-specific notes (broker, database, framework) | `references/` |
| Bad and improved examples, tested code | `examples/` |
| Security and operational considerations (detailed) | `references/`, with the key points surfaced in `SKILL.md` |
| Sources, tested versions, review date | `references/` and frontmatter |

### 8.3 Execution and reporting behavior

A skill instructs the agent to:

- Inspect the repository and follow established conventions unless demonstrably unsafe or unsuitable.
- Identify missing context before making high-impact architectural assumptions.
- Explain important choices and alternatives succinctly.
- Prefer the smallest solution that meets the requirements, and justify any added infrastructure or pattern.
- Run relevant validation commands when tools and permissions allow.
- Never claim a test, scan, deployment or review succeeded unless it was performed and the result observed.
- Report checks that were not run and why.
- Request approval before destructive, externally visible, costly or privileged actions.

### 8.4 Quality checklist (ready for review when)

- Name and description are unique, valid and specific, with exclusions.
- Scope and non-scope are clear; boundaries with neighboring skills are stated.
- Guidance is technically defensible and version-aware.
- Alternatives and trade-offs are included; "always/never" claims are justified.
- Examples are consistent and tested where practical.
- Validation guidance is actionable.
- Security and operational issues are covered where relevant.
- References are authoritative.
- Benchmark scenarios and activation tests exist (Section 10).
- No enforcement is promised that the skill cannot provide.
- A named maintainer or reviewer is recorded, where feasible.

### 8.5 Cross-skill boundaries

Each skill declares what it owns and what it delegates. Overlap is resolved in the design, not left for the agent to reconcile. See the boundary table in Section 9.2.

---

## 9. Initial Skill Portfolio

Ship a small number of deep skills. Each is built **together with its benchmark scenarios and activation tests**.

### 9.1 First-release skills (build order)

| Order | Skill name | Scope | Key concerns |
|---:|---|---|---|
| 1 | `dotnet-di-lifetimes` | Dependency injection in .NET apps and hosted services | Singleton/scoped/transient, captive dependencies, scopes in background services, disposal, factories, tests |
| 2 | `reliable-message-consumer` | Asynchronous message processing | At-least-once delivery, idempotent handling, acknowledgement timing, retries and backoff, poison messages, DLQs, ordering, graceful shutdown |
| 3 | `transactional-outbox-inbox` | Atomic coordination of database state and message publication/consumption | Atomicity boundaries, polling vs. CDC, deduplication, cleanup, ordering, recovery, **when not to use it** |
| 4 | `production-readiness-review` | Evidence-based review of a service before release | Security, reliability, observability, scalability, deployment, recovery, ownership; delegates to the focused skills above |

Skill 1 is the end-to-end proof of the whole loop: skill, benchmark scenario, activation tests, published result. Skill 4 is built last because it is the one most likely to degrade into generic checklist output; it must produce evidence-based findings (Section 20) and delegate to focused skills.

### 9.2 Boundaries between skills

| Concern | Owned by | Others |
|---|---|---|
| Consumer-side idempotency and deduplication (concept and decision) | `reliable-message-consumer` | Outbox/inbox skill links to it |
| Inbox table implementation, producer-side outbox | `transactional-outbox-inbox` | Consumer skill links to it |
| Retry, backoff and DLQ policy for consumers | `reliable-message-consumer` | Review skill references it |
| Hosted-service scope and lifetime handling | `dotnet-di-lifetimes` | Consumer skill links to it |
| Aggregated review of all of the above | `production-readiness-review` | Delegates, does not duplicate |

### 9.3 Second wave

- Retry, timeout, circuit-breaker and bulkhead design.
- OpenTelemetry and distributed tracing.
- .NET async, cancellation and concurrency.
- Distributed locking and leases.
- API design and versioning; ADR generation and review.
- Database indexing and query performance review.
- OAuth 2.0 / OIDC implementation review.
- Threat modeling for web APIs and distributed services.

### 9.4 Granularity

Avoid a single "Kafka and RabbitMQ best practices" skill when semantics differ in decision-relevant ways. A transport-neutral skill may link to broker-specific references. Claim neutrality only where tested: at least one first-release skill should include an example or scenario in a second language, or the README states that examples are .NET-only.

---

## 10. Evaluation and Benchmark Framework

### 10.1 Evaluation is part of the product, built alongside each skill

A Markdown skill can guide an agent but cannot guarantee compliance. The project must test whether skills improve outcomes and disclose what the evaluation does and does not prove.

**Eval-first workflow per skill:** (1) write the broken scenario and its detecting tests, (2) run the baseline, (3) write or refine the skill, (4) re-run, (5) publish the result, including failures.

### 10.2 Broken-service benchmark

A deliberately flawed reference application with seeded defects. Candidate scenarios:

- Consumer without idempotency.
- Incorrect DI lifetime usage (captive dependency, scope in hosted service).
- Unsafe or unbounded retries.
- Incorrect dead-letter or poison-message handling.
- Database/message transaction inconsistency.
- Missing timeouts or cancellation handling.
- Missing tracing or useful health signals.
- Unsafe configuration or exception handling.
- Resource leak or broken graceful shutdown.

Each scenario includes:

- Clear problem statement and reproducible setup.
- A defect description kept **separate from the agent-visible prompt**.
- Deterministic tests or checks that detect the defect.
- Acceptance criteria.
- A human-review rubric for design choices that cannot be scored deterministically.

### 10.3 Scenario types

| Type | Purpose |
|---|---|
| **Fix / implement** | The agent must remove or avoid a seeded defect |
| **Review** | The agent must find defects without inventing unsupported ones |
| **Simplicity control** | The simple solution is correct (for example, no outbox needed). Measures whether the skill induces over-engineering |
| **Negative activation** | Task unrelated to the skill. The skill should not fire or influence the result |

### 10.4 Activation testing

Descriptions determine discovery, so test them. For each skill maintain:

- A set of prompts where the skill **should** activate.
- A set of prompts where it **should not** (including near-miss topics handled by neighboring skills).
- Results per agent: activated automatically, activated on explicit invocation, or not activated.

Revise the description when activation fails.

### 10.5 Comparison arms

For each scenario, compare under identical conditions:

1. **No skill.**
2. **Generic prompt:** a short paragraph (for example, "consider idempotency, retries, transactions and shutdown") to test whether the full skill adds value beyond a brief reminder.
3. **Full skill.**

Keep prompts, repository state, permissions, tools and environment consistent. Record every difference. Do not present results as controlled when conditions differ.

### 10.6 Validity safeguards

- **Variance:** repeat runs per arm and report spread, not only means. Set the minimum run count in the methodology document, and state it in every report.
- **Overfitting:** keep a **held-out** set of scenarios not used while writing or tuning the skill; report dev and held-out results separately.
- **Contamination:** public benchmarks can leak into model training data. Maintain variants (renamed, restructured, different domains) and consider keeping some scenarios private.
- **Model and version drift:** record agent, client and model identifiers. Re-run on material changes.
- **No single score without visible weighting.** Use deterministic tests for objective properties and the human rubric for subjective ones.

### 10.7 Evaluation dimensions

| Metric | What it evaluates |
|---|---|
| Functional correctness | Task and tests satisfied |
| Defect detection | Seeded problem identified |
| Reliability | Failure and recovery scenarios handled |
| Security | No known weaknesses introduced |
| Architecture quality | Decisions fit stated constraints (rubric) |
| Simplicity | No unnecessary patterns or infrastructure |
| Maintainability | Understandable, appropriately simple code |
| Regression rate | Existing behavior preserved |
| False positives | Reported issues unsupported by evidence |
| Verification honesty | Accurate reporting of what was and was not tested |
| Activation accuracy | Skill triggers when it should and not otherwise |
| Efficiency | Tokens, calls, time and estimated cost |

### 10.8 Harness realism

- **Automate** with agents that run headless or from a command line (for example, Claude Code in non-interactive mode, Codex CLI).
- **Run manually, with a documented protocol**, for IDE-centric agents (Cursor, Copilot, VS Code); label manual results as such.
- Use containers (Docker Compose or Testcontainers) for Kafka, RabbitMQ and databases, and a fault injector (for example, a network proxy that adds latency or drops connections) so failure scenarios are reproducible.
- Budget cost: record per-run cost and cap total spend in the methodology.

### 10.9 Report contents

Publish reproducible reports with: repository and benchmark commit IDs, skill version and revision, agent/client/model versions, prompt and tool configuration, arms and run counts, test results and rubric, dev vs. held-out split, cost/time, known limitations and failed runs. Benchmarks contain no secrets, production data or personal information.

---

## 11. Validation, Enforcement and Quality Layers

**Layer 1: Knowledge and guidance.** Skills explain patterns, decision criteria, workflows, anti-patterns and trade-offs.

**Layer 2: Automated validation.** Where practical, recommend or provide deterministic checks: unit and integration tests, architecture tests, linters and compilers, static analysis, dependency scanning, infrastructure-as-code validation, container scanning, contract tests, load tests.

**Layer 3: Governance and deployment controls.** Protected branches, required CI checks, required reviews and CODEOWNERS, security policies, approval gates, rollback procedures, operational readiness.

Skills help the agent use these layers when they exist. They never imply an instruction file enforces policy.

---

## 12. Repository Architecture

### 12.1 Target structure (create only what is needed, when needed)

```text
engineering-agent-skills/
├── README.md
├── LICENSE
├── CONTRIBUTING.md
├── CODE_OF_CONDUCT.md
├── SECURITY.md
├── SUPPORT.md
├── CHANGELOG.md
│
├── skills/                         # Flat: one directory per skill (canonical source)
│   ├── dotnet-di-lifetimes/
│   ├── reliable-message-consumer/
│   ├── transactional-outbox-inbox/
│   └── production-readiness-review/
│
├── packs/                          # Manifests listing skill names per pack
│
├── evals/
│   ├── benchmark/                  # Broken reference service
│   ├── scenarios/                  # Per-skill scenarios (dev and held-out)
│   ├── activation/                 # Should / should-not trigger prompt sets
│   ├── scoring/
│   └── reports/
│
├── examples/                       # Tested, version-declared examples
│
├── adapters/                       # Thin per-agent installation guidance
│
├── tools/validate/                 # Repository validators (CI-only; not shipped inside skills)
│
├── docs/
│   ├── architecture.md
│   ├── skill-authoring-guide.md
│   ├── compatibility.md
│   ├── evaluation-methodology.md
│   ├── security.md
│   └── roadmap.md
│
└── .github/
    ├── workflows/
    ├── ISSUE_TEMPLATE/
    ├── PULL_REQUEST_TEMPLATE.md
    └── CODEOWNERS
```

### 12.2 Example skill layout

```text
skills/reliable-message-consumer/
├── SKILL.md
├── references/
│   ├── anti-patterns.md
│   ├── delivery-semantics.md
│   ├── kafka.md
│   └── rabbitmq.md
└── examples/
    ├── dotnet/
    └── test-scenarios.md
```

Include supporting folders only when needed.

### 12.3 Governance files

| File | Purpose |
|---|---|
| `LICENSE` | Permissions and obligations |
| `SECURITY.md` | Vulnerability reporting and expectations |
| `CODE_OF_CONDUCT.md` | Community behavior |
| `SUPPORT.md` | Where to ask questions and report problems |
| `CHANGELOG.md` | User-visible changes |
| `CODEOWNERS` | Review responsibility where maintainers exist |
| Issue and PR templates | Bug, skill-request, compatibility-report and complete PR submissions |

---

## 13. Validation and Continuous Integration

### 13.1 Minimum pipeline

- Every skill directory contains `SKILL.md`; frontmatter parses; `name` and `description` present.
- Name format valid, equal to directory name, unique; description and metadata within documented limits.
- `SKILL.md` size warning above the configured threshold.
- Local Markdown links and referenced files resolve.
- **Staleness check:** warn (later, fail) when `last-reviewed` is older than the configured number of months.
- Examples declare language, framework and tool versions; executable examples run in CI where feasible.
- Secret scanning on every change.
- Adapter output and pack manifests validate.
- Activation-test files present for every non-experimental skill.

### 13.2 Pull-request gate

A skill PR does not merge until:

- Structural validation passes.
- A domain reviewer has reviewed technical claims and examples.
- Important external claims cite authoritative sources.
- Benchmark scenarios and activation tests are included or updated.
- Compatibility and security impact are documented.
- The changelog is updated where appropriate.
- AI assistance, if used, is disclosed (Section 15.3).

Automated checks support review; they do not replace it.

---

## 14. Security, Privacy and Safe Execution

Treat skills as **supply-chain artifacts and as a prompt-injection vector**: a malicious or careless contribution directly influences developers' agents.

### 14.1 Required practices

- No credentials, keys, certificates, connection strings or production secrets, ever.
- No instruction asking agents to send source code or sensitive context to external services without explicit user authorization.
- No instruction to run downloaded or remote scripts without inspection and explanation.
- Document destructive, privileged, costly or externally visible operations, and require approval for them.
- Use least-privilege examples.
- Keep benchmark data synthetic.
- Provide a responsible disclosure path in `SECURITY.md`.

### 14.2 Scripts policy

- **The first release ships no executable scripts inside skills.** Scripts are the highest-risk artifact and the guidance can be delivered without them.
- If scripts are later added, each is reviewed, documented (prerequisites, effects, safe invocation), dependency-pinned and checked for unsafe shell behavior, path traversal, data deletion, credential leakage and unexpected network access.
- Repository validators live in `tools/` and run in CI; they are not distributed inside skills.

### 14.3 Supply-chain controls

- Release by tag and commit hash; recommend that consumers pin to a hash, not a branch.
- Consider signed releases once there are external consumers.
- CI: secret scanning, dependency update automation, static analysis for any code in the repository, and an OpenSSF Scorecard check.
- Review contributions specifically for hidden or contradictory instructions, including instructions embedded in references, examples or comments.
- Each skill makes the security concerns relevant to its subject explicit (for example, sensitive payloads and log redaction in a consumer skill).

---

## 15. Governance, Licensing and Contribution Policy

### 15.1 License

Decide before publication. Apache-2.0 is a reasonable candidate for code and tooling. Consider whether prose content should be licensed separately (for example, a Creative Commons attribution license for documentation and skill text). Confirm that examples, copied excerpts and third-party assets are license-compatible. Do not add headers or claim a license until decided.

### 15.2 Contributor terms

Decide between a Developer Certificate of Origin sign-off and a Contributor License Agreement, and document it in `CONTRIBUTING.md`.

### 15.3 AI-assisted contributions

Skills are likely to be drafted with AI assistance. Policy:

- Disclose AI assistance in the PR.
- The submitter is responsible for technical accuracy and has run or reviewed the examples.
- A human domain reviewer must approve technical claims.
- Do not paste copyrighted material (documentation text, book excerpts) beyond brief, attributed quotation.

### 15.4 Maintainers and review

Identify reviewers for .NET, distributed systems and security. Do not list owners before they volunteer. Record owner or reviewer per skill where feasible. Include a short "About the maintainer" section in the README (background and areas of experience) rather than in this plan.

---

## 16. Documentation and Developer Experience

### 16.1 README structure

1. Name, one-sentence promise, short description.
2. Problem, primary audience, and what is in scope now vs. later.
3. What makes the collection different (with a link to the latest evaluation report).
4. Supported agents and compatibility status.
5. Skill catalog (generated from metadata, grouped by domain).
6. Quick-start installation for the most common agents.
7. One concrete before/after example workflow.
8. How to invoke or verify a skill, where supported.
9. How skills are authored, reviewed and evaluated.
10. Contribution, license, security and support.
11. Roadmap and current limitations.

### 16.2 Installation experience

Manual instructions, one skill or a named pack, agent-specific destinations, no overwrite without approval, and a removal procedure. Do not require a custom tool to consume Markdown skills.

### 16.3 Language

English is canonical initially. Consider translations after the core skills stabilize, and require them to preserve technical meaning and track the canonical version.

---

## 17. Future Tooling and Ecosystem

Options, not prerequisites. Each requires a demonstrated user need, a security model, a maintenance owner and a measurable benefit.

- **Installer or CLI:** only if the survey in Section 7.7 shows a gap. Cross-platform, conflict detection, version listing, safe update and removal.
- **MCP server (C# is one option):** deterministic, **read-only** utilities first (repository analysis, standards lookup, architecture fitness-test execution, structured reports). MCP complements skills: skills carry workflow and judgment; MCP exposes tools and data. Add write actions only with permission boundaries, auditability and explicit approval.
- **Other:** searchable catalog, curated packs, community technology extensions, private enterprise packs, CI/code-review integration, benchmark dashboards.

---

## 18. Phased Roadmap

**Capacity assumption (adjust to reality):** a single maintainer working part-time, roughly 8 to 10 hours per week. Durations below are planning estimates, not commitments. If capacity differs, scale the durations, not the order.

### Phase 0: Foundation (about 2 weeks)

**Goal:** the minimum needed for a contributor to author, validate and propose a skill.

- Working name check and final name decision; license and contributor terms decision.
- Pin and document the Agent Skills specification revision.
- Repository skeleton (root files, `skills/`, `evals/`, `docs/`, `tools/validate/`).
- Short authoring guide (Section 8) and short evaluation methodology.
- CI validator (structure, naming, links, secrets, staleness).

**Exit criteria:** a contributor can create, validate and propose a skill; CI rejects malformed skills.

### Phase 1: Prove the loop with one skill (about 3 to 4 weeks)

**Goal:** `dotnet-di-lifetimes` with its benchmark scenarios, activation tests and a published result.

- Skill with lean `SKILL.md`, references and tested examples.
- Broken-service benchmark scaffold with the DI scenarios (fix, review, simplicity control, negative activation).
- Baseline, generic-prompt and full-skill runs, with variance and a held-out split.
- First evaluation report, honestly including limitations and any null result.

**Exit criteria:** another person can reproduce the report; the skill is tested on at least one agent.

### Phase 2: Core reliability skills (about 6 to 8 weeks)

**Goal:** `reliable-message-consumer` and `transactional-outbox-inbox`, each with benchmark scenarios and activation tests.

- Containerized broker and database environment with failure injection.
- Boundary table (Section 9.2) implemented via cross-links.
- Domain review by at least one external reviewer where possible.

**Exit criteria:** both skills pass validation and review and have published evaluation results.

### Phase 3: Review skill, distribution and public launch (about 4 to 6 weeks)

**Goal:** `production-readiness-review` plus easy adoption.

- Review skill with evidence-based findings and delegation to focused skills.
- Installation instructions validated on at least two agents; compatibility matrix populated.
- Distribution survey completed; packaging chosen.
- README, contribution guide, issue templates, security policy complete.

**Exit criteria:** a new developer can install and use a skill from documented steps; launch criteria (Section 24) are met.

### Phase 4: Second wave and tooling (demand-driven)

Second-wave skills (Section 9.3), each with scenarios. Tooling only per Section 17.

### Phase 5: Broader ecosystem (demand-driven)

More languages and frameworks, additional domains, community-maintained domains, translations for stable skills, public benchmark history.

---

## 19. 90-Day Targets and Initial Backlog

### 19.1 90-day targets (targets, not guarantees)

- CI validator live and enforced.
- At least 2 skills complete, each with benchmark scenarios and activation tests (3 if capacity allows).
- At least 1 published evaluation report with the three arms, multiple runs per arm and a held-out split.
- Tested on at least 2 agents, with the compatibility matrix filled in for them.
- At least 1 external domain reviewer engaged.

### 19.2 Backlog

| Order | Work item | Priority | Definition of done |
|---:|---|---|---|
| 1 | Name check and decision; license and contributor terms | High | Decisions recorded |
| 2 | Pin Agent Skills specification revision | High | Revision documented |
| 3 | Repository skeleton | High | Root files and initial folders exist |
| 4 | CI validator (naming, structure, links, secrets, staleness) | High | CI rejects malformed skills |
| 5 | Authoring guide and evaluation methodology (short) | High | Contributor can create a valid example skill |
| 6 | Benchmark scaffold plus DI scenarios | High | Defects have reproducible checks |
| 7 | `dotnet-di-lifetimes` plus activation tests | High | Validated examples; activation results recorded |
| 8 | First evaluation report | High | Reproducible by another person |
| 9 | `reliable-message-consumer` plus scenarios | High | Broker semantics, failure modes, verification covered |
| 10 | `transactional-outbox-inbox` plus scenarios | High | Transaction boundaries, recovery, and when-not-to-use covered |
| 11 | `production-readiness-review` | High | Evidence-based findings demonstrated |
| 12 | Distribution survey and installation instructions | Medium | Works on documented agent versions |
| 13 | Expand domain coverage | Medium | Only when quality standards are met |
| 14 | Evaluate CLI and MCP requirements | Later | Documented user need |

---

## 20. Skill Review Output Standard

For architecture and code-review skills, use a consistent finding structure.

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

**Machine-readable variant (later):** an equivalent JSON structure so CI, dashboards and other tools can consume findings, and so the benchmark can score review quality automatically.

Review guidance:

- Findings point to concrete code, configuration, tests or missing evidence.
- Do not report a generic best practice as a defect without explaining why it matters in this repository.
- Distinguish critical defects from recommendations and optional improvements.
- State confidence and assumptions when context is incomplete.
- Prefer prioritized, actionable findings over long speculative lists.
- Never declare a system secure, scalable or production-ready from a checklist alone.

---

## 21. Success Metrics

Primary measures are trust, technical accuracy and sustained usefulness, not stars or skill count.

### Quality (primary)

- Share of skills passing structural validation (target: 100% on the main branch).
- Share of executable examples tested in CI.
- Benchmark outcomes per skill: full-skill vs. no-skill and vs. generic-prompt, with variance, on dev and held-out sets.
- False-positive rate in review scenarios; over-engineering rate on simplicity controls.
- Activation accuracy (should-trigger vs. should-not-trigger).
- Compatibility test pass rate and age of last test.
- Age of last technical review (target: no non-experimental skill past the review window).

### Community

- External contributors and domain reviewers (initial target: at least one external reviewer).
- Quality of accepted vs. rejected contributions.
- Time to resolve valid issues, in the context of maintainer capacity.
- Number of actively maintained domains.

### Adoption (directional only)

- Stars, forks, clones and references from other projects.
- Voluntary, privacy-preserving usage signals only; prefer issue-based feedback and compatibility reports.

### Trust and sustainability

- Clear release notes and version history.
- Security issues handled through the documented process.
- Skills with an identified owner or reviewer.
- No unsupported compatibility or benchmark claims.

---

## 22. Risks and Mitigations

| Risk | Mitigation |
|---|---|
| Crowded space; project looks like "one more skills repo" | Narrow wedge, measured results, depth over breadth |
| Over-planning delays shipping | Phase 0 limited to essentials; ship skill 1 with its eval first |
| Skills become generic or low quality | Scope, trade-offs, tested examples, domain review, eval results |
| Skills induce over-engineering | Simplicity-control scenarios and a simplicity metric |
| Skill does not actually improve outcomes | Three-arm evaluation; publish null results and revise or retire the skill |
| Benchmark overfitting or contamination | Held-out and private variants; report dev vs. held-out separately |
| Misleading benchmark results | Repeated runs, controlled conditions, published limitations |
| Skills fail to activate | Activation tests; description revision |
| Agent formats and discovery paths change | Adapters, dated compatibility matrix, pre-release re-verification |
| Skill content becomes stale | Recorded versions, CI staleness check, scheduled reviews |
| Malicious or careless contribution (prompt injection, unsafe scripts) | No scripts in first release; injection-focused review; pinned releases; scanning |
| Overlapping skills give conflicting advice | Explicit boundaries and cross-links (Section 9.2) |
| One skill grows too large | Progressive disclosure and size warnings |
| Instructions conflict with project conventions | Require repository inspection; state precedence and assumptions |
| Licensing or provenance problems from AI-assisted or copied content | License decision, contributor terms, AI-assistance disclosure |
| Single-maintainer dependency and burnout | Capacity-based roadmap, documented contribution standards, recruit domain reviewers |
| Installation overwrites user configuration | Preview, no silent overwrite, uninstall; reuse existing installers where possible |
| Scope creep from the broad taxonomy | Taxonomy is a roadmap; expand only on demonstrated demand and quality |

---

## 23. Open Decisions Before Public Launch

1. **Project and repository name:** the current name is generic and hard to search. Choose a distinctive name after checking repository, package and trademark availability, and use it consistently (including in file names).
2. **License:** single license vs. split licensing for code and prose; confirm compatibility of any copied material.
3. **Contributor terms:** DCO or CLA.
4. **Canonical specification revision** for the first release.
5. **Initial maintainers and reviewers:** do not invent owners.
6. **Technology versions:** target the current .NET LTS release as primary and verify support status of older versions at release time; choose Kafka, RabbitMQ and database versions.
7. **Benchmark implementation:** stack, containers, test harness, failure-injection approach, and which scenarios stay private.
8. **Evaluation protocol:** minimum run count, cost cap, and which agents are automated vs. manual.
9. **Distribution approach:** manual only, existing installer, vendor plugin or marketplace packaging, or a small script (after the Section 7.7 survey).
10. **Release model:** versioning of stable skills, communication of breaking changes, labeling of experimental skills.

---

## 24. First Public Release Criteria

The repository is ready for public launch when:

- Vision, scope, and primary audience are documented.
- License and contributor terms are selected and included.
- Security, contribution and community documents exist.
- The Agent Skills format and target specification revision are documented.
- At least three high-quality skills are complete and domain-reviewed.
- Each skill has scope, activation conditions and exclusions, trade-offs and validation guidance.
- Each skill has benchmark scenarios and activation tests.
- **At least one reproducible evaluation report with measured results is published.** (A launch with the benchmark labeled only "planned" is not recommended; it removes the project's main differentiator.)
- Examples are tested where practical; no executable scripts ship inside skills.
- Structural validation and secret scanning run in CI.
- At least two agents have been used to test installation and workflow, with limitations documented.
- The README explains how to install, use, validate, evaluate and contribute.

---

## 25. Final Product Direction

The project should not try to be the biggest collection of prompts or skills. It should aim to be one of the most trusted sources of reusable engineering workflows for AI-assisted backend development, with a first release that proves its value through a small number of excellent skills and transparent evaluations.

Broader languages and platforms, a CLI, an MCP server and a public catalog follow only when they add clear value.

**Guiding principle:** Build the most trusted engineering skills collection, not the largest one.

---

## 26. Reference Links

Starting points for the compatibility and format sections. Re-check official documentation before each release because agent behavior and discovery locations change.

- [Agent Skills specification and format](https://agentskills.io/)
- [Cursor: Skills documentation](https://cursor.com/help/customization/skills)
- [OpenAI: Build skills for Codex](https://learn.chatgpt.com/docs/build-skills)
- [GitHub Copilot: Add agent skills](https://docs.github.com/en/copilot/how-tos/copilot-on-github/customize-copilot/customize-cloud-agent/add-skills)
- [GitHub Copilot: Custom instructions](https://docs.github.com/en/copilot/concepts/prompting-and-context/custom-instructions)
- [VS Code: Agent Skills](https://code.visualstudio.com/docs/agent-customization/agent-skills)
- [Anthropic Skills repository](https://github.com/anthropics/skills)
- [Microsoft Skills repository](https://github.com/microsoft/skills)
- [GitHub Awesome Copilot](https://github.com/github/awesome-copilot)
- [Model Context Protocol](https://modelcontextprotocol.io/)

---

## Appendix: Summary of Changes from v1

| Area | Change |
|---|---|
| Positioning | Narrowed to a reliability-focused wedge with a primary persona; taxonomy reframed as roadmap and metadata |
| Naming | Added skill naming rules (fixed invalid `.NET dependency-injection-lifetimes` to `dotnet-di-lifetimes`); distinctive project name flagged as an open decision |
| Layout | Switched from nested domain folders to a flat `skills/<name>/` layout, with domain in metadata and packs as manifests |
| Authoring | Lean `SKILL.md`; the ten-section standard is now mapped between `SKILL.md` and `references/`; size guidance and CI warning added |
| Skill design | Explicit cross-skill boundary table; review skill built last and delegating; neutrality claims must be tested |
| Evaluation | Moved from Phase 2 to eval-first alongside each skill; added activation testing, three-arm comparison (none / generic prompt / full skill), held-out scenarios, simplicity controls, contamination and variance safeguards, and harness realism |
| Security | No scripts in the first release; prompt-injection-aware review; pinned and optionally signed releases; additional CI scanners |
| Governance | Added contributor terms (DCO or CLA), split-license consideration and an AI-assisted contribution policy |
| Maintenance | CI staleness check on review dates; tested-against versions recorded |
| Distribution | Survey and reuse of existing installers and vendor packaging before building anything |
| Planning | Capacity assumption, phase durations, 90-day targets and numeric quality targets added |
| Launch criteria | Now requires at least one published, reproducible evaluation with measured results |
| Housekeeping | Creator profile moved from the plan to the README's maintainer section; added machine-readable finding format |
