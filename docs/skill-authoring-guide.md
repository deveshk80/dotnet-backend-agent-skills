# Skill Authoring Guide

> Phase 0 draft. It describes the standard. One experimental skill
> (`dotnet-di-lifetimes`) now follows it; its effectiveness has not been evaluated.

## 1. Before writing

Answer these first. If you cannot, the skill is not ready:

- What specific decision or task does this skill improve?
- When should it activate, and when must it **not** activate?
- Which neighboring skill owns the overlapping concern?
- Which context must the agent inspect before acting?
- What can be verified deterministically, and what needs a rubric?
- Which versions and environments does the guidance actually cover?

A skill is not a prompt dump. It is a workflow with scope, trade-offs and verification.

## 2. Naming

- Lowercase letters, digits and single hyphens: `dotnet-di-lifetimes`.
- No leading, trailing or consecutive hyphens; no dots, spaces, capitals or underscores.
- The directory name must equal the `name` field.
- Maximum 64 characters.
- Technology prefixes (`dotnet-`, `kafka-`) only for technology-specific skills.

The validator enforces all of this.

## 3. Directory layout

```text
skills/<skill-name>/
├── SKILL.md          # required
├── references/       # optional; loaded on demand, one level deep
├── examples/         # optional; tested, version-declared
└── assets/           # optional; templates or static resources
```

No `scripts/` directory in the first release.

## 4. Frontmatter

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
  last-reviewed: "2026-11-11"
  tested-against: "dotnet 10.0.x; rabbitmq X.Y"
---
```

Rules:

- `name` and `description` are required by the specification.
- The `description` drives discovery. State **what it does**, **when to use it** and **when not to**. Keep it specific and keyword-rich, under 1024 characters.
- The `license` field is added only after the license decision (D2).
- `metadata` is a repository convention, not a claim that every host reads it. Required keys: `domain`, `maturity`, `version`, `last-reviewed`.
- `maturity` is one of `experimental`, `beta`, `stable`, `deprecated`.
- `version` is SemVer `MAJOR.MINOR.PATCH`.
- `last-reviewed` is `YYYY-MM-DD` and must not be in the future.
- `tested-against` lists **real** versions actually used. Required for non-experimental skills; a warning while experimental.
- The validator parses a constrained YAML subset: plain scalars, quoted strings, `>` / `|` block scalars, and one level of nesting under `metadata`. Lists, flow maps, anchors and multi-document files are rejected.

## 5. What goes where

| Content | Location |
|---|---|
| Purpose, scope, when to use / not use | `SKILL.md` |
| Context to inspect; assumptions to state or ask about | `SKILL.md` |
| Ordered workflow | `SKILL.md` |
| Short decision criteria and pointers | `SKILL.md` |
| Execution and reporting rules | `SKILL.md` |
| Verification checklist (invariants, commands) | `SKILL.md` |
| Detailed anti-patterns and failure modes | `references/` |
| Trade-off tables and alternatives | `references/` |
| Broker, database or framework specifics | `references/` |
| Bad and improved examples, tested code | `examples/` |
| Sources, version notes, review history | `references/` and frontmatter |

### Optional: `guardrails.md`

A skill may ship a guardrails snippet: up to 10 always-on rules that users paste
into `CLAUDE.md`, `AGENTS.md` or `.github/copilot-instructions.md`. It covers the
rules that matter most when the skill doesn't activate. Requirements (enforced by
the validator, see `docs/security.md` → "Guardrails snippets"):

- A `## Snippet` section holding the rules as a bullet list, at most 10 rules.
- Every rule restates `SKILL.md`; no new guidance.
- No URLs, no code blocks or commands, nothing that skips approvals or changes
  agent permissions.
- State the skill version it matches, and keep it in step with the skill.

Example: `skills/dotnet-di-lifetimes/guardrails.md`.

Keep `SKILL.md` under 500 lines. Reference each detailed file explicitly: "Read `references/kafka.md` when the consumer uses Kafka." Do not make the agent guess.

## 6. Behavior the skill must require of the consuming agent

Every skill instructs the agent to:

1. Inspect the repository and follow its conventions unless demonstrably unsafe.
2. Identify missing context before high-impact architectural assumptions.
3. Explain important choices and alternatives briefly.
4. Prefer the smallest solution; justify added infrastructure or patterns.
5. Run relevant validation when tools and permissions allow.
6. Never claim a test, scan, deployment or review succeeded unless performed and observed.
7. Report checks that were not run and why.
8. Request approval before destructive, externally visible, costly or privileged actions.

## 7. Writing the content

- Prefer decision criteria over absolutes. If you write "always" or "never", justify it.
- Name the alternatives you rejected and why. Include "do nothing" and "simplest option" where relevant.
- State failure modes: what breaks at 3 a.m., and what the operator sees.
- Cover security and operations when relevant: sensitive payloads, log redaction, least privilege, timeouts, cancellation, shutdown. Reliability skills must address every row of the domain checklist in `docs/security.md`.
- Never instruct the agent to run destructive or production-affecting operations (DLQ purge, replay, migrations, backfills) without explaining the effect and asking for approval.
- Keep examples honest: they must compile or run if you claim they do, and `tested-against` must match reality.
- Cite authoritative sources; do not copy long documentation passages.
- Separate what the agent must verify from what it may recommend.

## 8. Activation tests

Create `evals/activation/<skill-name>.md` with both sections:

```markdown
# Activation: <skill-name>

## Should activate

- Prompt: "Our consumer double-charges customers when a message is redelivered."
  Expected: activate.

## Should not activate

- Prompt: "Publish this event after the database commit."
  Expected: do not activate; producer-side publishing is out of scope.
```

Include near-misses owned by neighboring skills. Record per-agent results (automatic, explicit invocation only, or not activated) and revise the description when activation fails.

Activation files are required for non-experimental skills and checked by the validator.

## 9. Benchmark scenarios

Each skill needs all four scenario types:

| Type | Purpose |
|---|---|
| Fix / implement | Remove or avoid a seeded defect |
| Review | Find defects without inventing unsupported ones |
| Simplicity control | Simple solution is correct; measures over-engineering |
| Negative activation | Unrelated task; the skill must not fire or influence the result |

Each scenario includes a problem statement, reproducible setup, defect description kept separate from the agent-visible prompt, deterministic checks, acceptance criteria and a human rubric. See `docs/evaluation-methodology.md`.

## 10. Quality checklist (ready for review when)

- [ ] Name and description unique, valid, specific, with exclusions.
- [ ] Scope, non-scope and neighbor boundaries stated.
- [ ] Guidance technically defensible and version-aware; absolutes justified.
- [ ] Alternatives and trade-offs included.
- [ ] Examples consistent and tested where practical.
- [ ] Validation guidance actionable.
- [ ] Security and operational concerns covered where relevant; the reliability domain checklist in `docs/security.md` is addressed.
- [ ] No hidden content: validator content checks pass, and every flagged comment, blob or external link is justified.
- [ ] References authoritative.
- [ ] Benchmark scenarios and activation tests exist.
- [ ] No enforcement promised that the skill cannot provide.
- [ ] Reviewer recorded where one exists — never invented.

## 11. Validate and submit

```bash
python3 tools/validate/validate.py --root .
python3 -m unittest discover -s tools/validate -p "test_*.py"
```

Then follow `CONTRIBUTING.md`, disclose AI assistance and describe what you ran and what you could not run.
