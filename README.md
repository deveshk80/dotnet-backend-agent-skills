# dotnet-reliability-skills

*Community project; not affiliated with or endorsed by Microsoft or the .NET Foundation.*

> **Status: pre-release. Not ready for use.** One experimental skill exists (`dotnet-di-lifetimes`). Its first evaluation report ([`evals/reports/dotnet-di-lifetimes-2026-11-28.md`](evals/reports/dotnet-di-lifetimes-2026-11-28.md)) found **no measurable improvement in correctness** over a no-skill baseline on one agent; differences were in explanation quality and within run-to-run spread. **No effectiveness claim is made.** Other planned skills do not exist. Do not cite this project as evidence that any skill works.

Reusable engineering workflows that measurably help AI coding agents make better, more explainable and more verifiable backend engineering decisions.

## The problem

AI coding agents generate code quickly but often miss system-level constraints: dependency-injection lifetimes, non-idempotent message consumers, unsafe retries, wrong transaction boundaries, missing observability and insecure defaults. They also over-engineer — adding an outbox, a saga or a new broker where a simpler design would do.

This project packages production-minded engineering guidance in the open [Agent Skills](https://agentskills.io/) format. Each skill states when it applies and when it does not, what context to inspect, the alternatives and trade-offs, a recommended workflow, failure modes and how to verify the result.

## Scope

**Now (launch focus):** reliability and correctness for backend and distributed systems, starting with **.NET**.

**Later (roadmap, not commitments):** observability, architecture, application security, databases, cloud, platform engineering, other languages.

**Not goals:** guaranteeing agent compliance, replacing human review, enforcing architecture through Markdown, building a proprietary agent or model, or shipping every language and agent on day one.

Examples are **.NET-only** in the first release. No portability claim is made for other languages.

## Three commitments

1. **Guidance is not enforcement.** Skills guide an agent. Tests, analyzers, scanners and CI provide independent validation.
2. **Claims are measured.** Every skill ships with benchmark scenarios, and results are published — including cases where a skill does not help.
3. **Depth over breadth.** A few excellent, evaluated skills come before a large catalog.

## What exists today

| Path | Contents | Status |
|---|---|---|
| `skills/dotnet-di-lifetimes/` | .NET DI lifetime guidance, references and examples | **Experimental** — validated, examples run; Phase 1 evaluation published (no measurable correctness lift) |
| `evals/` | Benchmark, scenarios, activation prompts, scoring, reports | Benchmark, scenarios and first report (45 scenario runs, 24 activation prompts, one agent) |
| `tools/validate/` | Repository validator used locally and in CI | Implemented; 23 self-tests passing |
| `tools/eval/` | Headless Claude Code evaluation runner (pinned model, logged tool calls) | Built and self-tested; no real run yet — see `evals/runbook/claude-code-headless.md` |
| `docs/` | Architecture, authoring, evaluation, compatibility, security, roadmap, decision log | Drafted |
| `packs/`, `adapters/`, `examples/` | Pack manifests, per-agent install guidance, tested examples | Skill examples exist; no pack or adapter |
| `docs/IMPLEMENTATION_PLAN.md` | Phase-wise execution plan and acceptance criteria | Active |

## Planned first-release skills

Build order (each with benchmark scenarios and activation tests):

1. `dotnet-di-lifetimes` — **experimental**; Phase 1 evaluation published, no effectiveness claim
2. `reliable-message-consumer` — not started
3. `transactional-outbox-inbox` — not started
4. `production-readiness-review` — not started

A skill is not listed here as "available" until it passes the authoring standard, structural validation and domain review. The first skill is experimental; its published result does not show a correctness improvement.

## Installation

Not available yet. Installation will be documented manual copying of a skill folder into an agent's skills directory, plus optional named packs. No custom installer is required to consume Markdown skills. See `docs/compatibility.md` — no agent has been tested at this time.

## Evaluation

The project's differentiator is measured value, not volume. The methodology is documented in `docs/evaluation-methodology.md`. The first report for `dotnet-di-lifetimes` ran three arms (no skill, a one-line generic hint, full skill) × five scenarios × three runs on VS Code Copilot Chat. Summary:

- All 45 runs passed their deterministic checks; three of five scenarios scored 100 in every arm (ceiling effect).
- On the two fix scenarios the full skill scored 3–5 rubric points higher than no skill, mostly on explanation; the generic hint captured most of that gain.
- Activation was 7/12 on should-activate prompts and 10/10 clean on should-not prompts (single samples).
- One agent, an uncontrolled model router, three runs per arm: a variance check, not statistical proof.

A second evaluation repeated the matrix on **Claude Code with a pinned model** (`claude-haiku-5-5`, automated, all 45 runs' evidence published): [`evals/reports/dotnet-di-lifetimes-claude-code-haiku-2026-11-28.md`](evals/reports/dotnet-di-lifetimes-claude-code-haiku-2026-11-28.md).

- 44 of 45 runs passed their deterministic checks in every arm; the one failure was caused by the harness.
- The held-out worker fix first showed a difference (skill arm 2 of 3 used a scope per loop iteration, other arms 0 of 6). After the scenario was fixed (neutral prompt, fair fixture, hidden check), **all three arms got it right in 3 of 3 runs**: the earlier gap came from the scenario, not the skill.
- The skill activated on 9 of 9 DI tasks and 0 of 6 control tasks.

So far no scenario separates the arms for current models on DI lifetimes. Next: probe reliability topics where no-skill agents actually fail (roadmap Phase B), then run Sonnet. No effectiveness claim is made.

## Your agent got something wrong?

Open an ["My agent got it wrong" issue](.github/ISSUE_TEMPLATE/agent_failure.yml) (on GitHub: **New issue → My agent got it wrong**). Reports like that decide which skills come next. Keep examples synthetic: no secrets, proprietary code or personal data.

## Contributing

Read `CONTRIBUTING.md` and `docs/skill-authoring-guide.md`. Every contribution is reviewed for technical accuracy and for prompt-injection risk. AI-assisted contributions are allowed and must be disclosed. Automated checks support review; they never replace it.

## Security

Report vulnerabilities through the process in `SECURITY.md`. Do not include secrets, real credentials or production data in any contribution or benchmark fixture.

## License

[MIT](LICENSE). Covers skill text, examples, benchmark and tooling (D2, decided 2026-11-28).

## Maintainer

Maintainer identity, reviewers and code ownership are **not yet recorded** (D5). This section will not list people before they volunteer.

## Roadmap and current limitations

- One experimental skill with one published evaluation on one agent (VS Code Copilot Chat); no measurable correctness lift, and no compatibility test on any other agent.
- The Agent Skills specification is unversioned; the pinned limits are documented in `docs/architecture.md` and may change.
- The repository validator covers structural, link, staleness and secret checks only. It does not prove a skill is technically correct.
- See `docs/IMPLEMENTATION_PLAN.md` for phases, exit criteria and open decisions, and `docs/decision-log.md` for the current status of each.
