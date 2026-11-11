# Compatibility

> Status: **nothing has been tested.** This page records what must be verified, not what is supported. Never claim compatibility because a file is Markdown.

## Tested matrix

| Agent / environment | Client version | Discovery path used | Automatic selection tested | Explicit invocation tested | References readable | Result | Last tested |
|---|---|---|---|---|---|---|---|
| VS Code agent | — | — | No | No | No | Not tested | — |
| Claude Code | — | — | — | — | — | Not tested (no access) | — |
| OpenAI Codex | — | — | — | — | — | Not tested (no access) | — |
| Cursor | — | — | — | — | — | Not tested (no access) | — |
| GitHub Copilot | — | — | — | — | — | Not tested (no access) | — |

Only the VS Code agent is available to the maintainer at present (Q1). Rows stay empty until a dated test is run.

## Documented discovery locations (unverified)

The following locations are **documented by the respective ecosystems** and must be re-verified against official documentation and by test before every release. Behavior varies by product and version.

| Agent | Project-level skills location | Related instruction mechanism |
|---|---|---|
| OpenAI Codex | `.agents/skills/` | `AGENTS.md` |
| Cursor | `.cursor/skills/` and `.agents/skills/` | `.cursor/rules/*.mdc` |
| Claude Code | `.claude/skills/` | `CLAUDE.md`, `.claude/rules/` |
| GitHub Copilot | `.github/skills/` | `.github/copilot-instructions.md`, `.github/instructions/*.instructions.md` |
| VS Code agent | Depends on the selected agent/harness | Agent-specific |

These paths are not promises. A path appearing in a vendor document does not prove that this repository's skills activate, that frontmatter is honored, or that references can be read.

## What a compatibility test records

1. Client product, version or release channel, and OS.
2. Discovery path used, and whether it was created manually.
3. Whether the skill activated **automatically** on a relevant prompt.
4. Whether explicit invocation worked.
5. Whether the agent could read `references/` on demand.
6. Any frontmatter or metadata field ignored by the client.
7. Known limitations and the date of the test.

A test result is valid only for the recorded versions. Re-test after material client or model changes.

## Rules

- No compatibility claim without a dated test.
- No "works with every Agent Skills host" claim.
- Distinguish automatic activation from explicit invocation in every result.
- Manual tests are labeled manual; automated tests record the harness.
- If a client reads skills but ignores references, that is a limitation to document, not a bug to hide.

See `docs/decision-log.md` for the open distribution decision (D9) and the second-agent gap (C1).
