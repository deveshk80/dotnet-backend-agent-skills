# Architecture

> Status: Phase 0 draft. The specification pin is **proposed**, not confirmed (D4). One experimental skill and a Phase 1 benchmark exist; there are no evaluation results.

## Purpose

This document describes how the repository is organized, which format it targets, and where the boundaries are between guidance, validation and enforcement.

## Agent Skills format

The canonical format is the open [Agent Skills](https://agentskills.io/) directory format:

```text
skill-name/
├── SKILL.md          # required
├── references/       # optional, loaded on demand
├── examples/         # optional
└── assets/           # optional
```

`SKILL.md` is YAML frontmatter plus Markdown. The specification currently publishes **no version number and no tags**, so the project pins it by URL, retrieval date and repository commit.

| Property | Value | Status |
|---|---|---|
| Specification source | `https://agentskills.io/specification` | Verified 2026-11-11 |
| Repository reference | `agentskills/agentskills@83021e2be457a9b6679148719c1f6074f0ad975e` (2026-11-04) | Verified via GitHub API |
| Pinning method | URL + retrieval date + commit reference | **Proposed (D4)** |
| `name` limit | 1–64 chars; `a-z0-9-`; no leading/trailing/consecutive hyphens; equals directory name | Verified |
| `description` limit | 1–1024 chars | Verified |
| `compatibility` limit | 500 chars | Verified |
| `metadata` shape | String keys to string values | Verified |
| `SKILL.md` size guidance | Under 500 lines; body under ~5000 tokens | Verified |

Re-verify before every release and record the retrieval date. If the specification gains versioning, switch the pin to that version and log the change.

## Repository layout

```text
.
├── skills/                 # canonical source: flat, one directory per skill
├── packs/                  # JSON manifests listing skill names (not folders)
├── evals/
│   ├── benchmark/          # deliberately flawed reference service + verification log
│   ├── scenarios/          # per-skill dev and held-out scenarios
│   ├── activation/         # <skill>.md: should / should not activate prompts
│   ├── scoring/            # deterministic checks and rubrics
│   ├── runbook/            # ordered manual run plan and evidence layout
│   └── reports/            # published evaluation reports (none yet)
├── examples/               # tested, version-declared examples
├── adapters/               # thin per-agent installation guidance
├── tools/validate/         # repository validator (CI-only; never shipped in skills)
├── docs/
└── .github/                # workflows, issue/PR templates, CODEOWNERS
```

Folders are created when needed. Empty taxonomy categories are not scaffolded; a low-quality placeholder skill is worse than an absent one.

## Key decisions

### Flat skills, domain as metadata

Agents typically scan only the top level of a skills directory. A nested `skills/<domain>/<skill>/` layout forces installers to flatten it and makes manual installation error-prone. Domain therefore lives in `metadata.domain`, and the README catalog is generated from metadata.

### Progressive disclosure

`SKILL.md` carries scope, workflow, decision criteria, reporting rules and verification. Detail (anti-patterns, trade-off tables, broker/technology notes) lives in `references/`, one level deep, and `SKILL.md` says exactly which file to read and when. The validator warns when `SKILL.md` exceeds 500 lines.

### Packs are manifests, not folders

A pack is a JSON file in `packs/`:

```json
{
  "name": "core-reliability",
  "description": "Short human description of the pack.",
  "skills": ["skill-name-one", "skill-name-two"]
}
```

Rules enforced by the validator: file name equals `name`; `skills` is a non-empty list of existing skill directory names; no duplicates. No packs exist (D18: the plugin is the bundle).

### Adapters are thin and generated from one source

`adapters/` contains short, per-agent installation guidance only. Adapter files must not duplicate skill content, and any generated file names its source. No adapter exists yet.

### Activation tests

Every non-experimental skill requires `evals/activation/<skill-name>.md` containing both a `## Should activate` and a `## Should not activate` section. This is a repository convention, chosen because activation is driven by the `description`. The format is intentionally plain Markdown so it can be reviewed without tooling.

### Phase 1 benchmark (implemented)

`evals/benchmark/di-reference-service/` is a container-free .NET 10 reference
service with two deliberate DI lifetime defects: a singleton cache capturing a
scoped reporting context (dev scenario) and a hosted-service singleton capturing
a scoped store (held-out scenario). xUnit tests encode the expected invariants
and fail against the fixture; `reference-fix.patch` demonstrates a correct fix.
No broker, database or container is used. Evidence is recorded in
`evals/benchmark/VERIFICATION.md`; D7 records the decision.

The scenarios, hidden checks, scoring rules and activation prompts live under
`evals/`. They are evaluation artifacts, not part of any installed skill.

### No scripts inside skills (first release)

Skills are supply-chain artifacts and a prompt-injection vector. Executable scripts raise risk without being necessary to deliver guidance. Repository validators live in `tools/` and run in CI.

## Three validation layers

| Layer | Provides | Does not provide |
|---|---|---|
| 1. Skills (Markdown) | Knowledge, workflow, decision criteria, verification steps | Any guarantee the agent complies |
| 2. Automated validation | Structural checks, tests, analyzers, scanners, CI | Architectural judgment |
| 3. Governance | Required reviews, protected branches, approvals, release policy | Correctness by itself |

Skills help an agent use layers 2 and 3 where they exist. No instruction file enforces policy.

## Repository validator

`tools/validate/validate.py` is a dependency-free Python 3 script (stdlib only) that runs locally and in CI.

| Check | Severity |
|---|---|
| `skills/` exists; each skill directory has `SKILL.md` | Error |
| Frontmatter parses within the constrained YAML subset; `name`/`description` present | Error |
| Name format, length, directory match, uniqueness | Error |
| `metadata.domain`, `maturity`, `version`, `last-reviewed` present and valid | Error |
| `tested-against` present for non-experimental skills | Error |
| `last-reviewed` in the future | Error |
| `last-reviewed` older than the configured window | Warning |
| `SKILL.md` above the line threshold | Warning |
| `scripts/` inside a skill | Error |
| Local Markdown links resolve and stay inside the repository | Error |
| Activation file and required sections for non-experimental skills | Error |
| Pack manifests reference existing skills | Error |
| Adapter files non-empty | Error |
| Secret patterns in repository text files | Error |

The validator uses a deliberately constrained YAML subset (plain scalars, quoted strings, `>`/`|` block scalars and one level of nesting for `metadata`). Unsupported YAML constructs fail loudly rather than being misparsed. PyYAML is not used, so the validator runs without installing dependencies.

Reuse of the specification's reference validator (`skills-ref`) is **deferred**: its version and behavior are unverified, and project-specific checks are still required. Recorded as an assumption in `docs/decision-log.md`; revisit if the dependency becomes acceptable.

## Trust boundaries

- Content in `skills/` is loaded by third-party agents. Treat every file a skill can reach as code-adjacent.
- `evals/` and `tools/` are not loaded by consuming agents during normal use.
- Benchmark fixtures are synthetic and must contain no secrets or personal data.
- The validator scans for common secret patterns but is not a security guarantee.

## Open architecture decisions

| ID | Question |
|---|---|
| D2 | License model (affects `LICENSE` and `metadata.license`) |
| D4 | Confirm the specification pinning method and limits |
| D9 | Distribution approach (manual vs installer/marketplace) |
| D10 | Release model and experimental labeling |

D7 (benchmark stack) was decided for Phase 1: container-free .NET 10 + xUnit.
Containers, broker/DB and fault injection are deferred to Phase 2.

See `docs/decision-log.md` for status.
