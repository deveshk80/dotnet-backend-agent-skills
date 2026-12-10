# Compatibility

> Status: **two agents tested**: Claude Code (automated, pinned model) and VS Code Copilot Chat (manual, uncontrolled model). This page records what must be verified, not what is supported. Never claim compatibility because a file is Markdown.

## Tested matrix

| Agent / environment | Client version | Discovery path used | Automatic selection tested | Explicit invocation tested | References readable | Result | Last tested |
|---|---|---|---|---|---|---|---|
| VS Code + GitHub Copilot Chat (free) | VS Code 1.147.0, Copilot Chat 0.75.0 | `.github/skills/` | Yes: 7/12 should-activate, 10/10 should-not (manual, model router not controlled) | No | Yes (references cited) | Discovered; activation partial | 2026-11-28 |
| Claude Code (headless, `claude -p`) | 2.1.332, model `claude-haiku-5-5` (pinned) | `.claude/skills/` | Yes: 9/9 DI scenario tasks, 0/6 control tasks (automated, direct evidence) | No | Yes (`references/` read on demand) | Discovered and activated reliably on task-shaped prompts | 2026-11-28 |
| Claude Code (headless), `dotnet-message-consumers` | 2.1.332, model `claude-haiku-5-5` (pinned) | `.claude/skills/` | Yes: 6/6 on the two consumer probes; 1/3 on a small consumer change; 0/3 on an unrelated edit (correct); **0/3 on a dead-letter-queue purge request, which is in scope** (automated, direct evidence) | No | Not applicable (no `references/`) | Activates on consumer bug and implement tasks; missed operational DLQ requests | 2026-12-01 |
| Claude Code (headless), `dotnet-message-consumers` | 2.1.334, model `claude-sonnet-5-5` (pinned) | `.claude/skills/` | Yes: 6/6 on the two consumer probes; 3/3 on a small consumer change; 0/3 on an unrelated edit (correct); **0/3 on a dead-letter-queue purge request, which is in scope** (automated, direct evidence) | No | Not applicable (no `references/`) | Same pattern as Haiku, with more activation on small consumer changes. With 0.1.1 (2026-12-08) the DLQ request loads it 3/3; Haiku stays 0/3 | 2026-12-02 |
| Claude Code (headless), `dotnet-httpclient-lifetime` | 2.1.334, model `claude-haiku-5-5` (pinned) | `.claude/skills/` | Yes: 3/3 on the price-refresh probe, 1/3 on the connection-churn probe (automated, direct evidence) | No | Not applicable (no `references/`) | Activates on a long-running worker that calls an HTTP API; less often on a fix to an existing client | 2026-12-09 |
| OpenAI Codex | — | — | — | — | — | Not tested (free tier only; model not controllable) | — |
| Cursor | — | — | — | — | — | Not tested (free tier only; model not controllable) | — |

The maintainer has a paid Claude plan and free tiers elsewhere (Q1, revised 2026-11-28). Claude Code with a pinned model is the primary test agent; free-tier agents are spot checks with the model labelled "not controlled". Rows stay empty until a dated test is run.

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

Distribution was decided as D9 (Claude Code plugin marketplace plus copy guides, pinned to release tags); see `docs/decision-log.md`. The second-agent gap (decision-log consequence C1) was closed on 2026-11-28 with the Claude Code runs.

## Install paths

Tests before 2026-11-30 used the old repository name `dotnet-reliability-skills`; GitHub redirects it to `dotnet-backend-agent-skills` (D17).

| Path | Test | Date |
|---|---|---|
| Claude Code plugin marketplace (`.claude-plugin/marketplace.json`) | `claude plugin validate --strict` passes; `marketplace add` and `install` from a local copy in a clean config (Claude Code 2.1.332) find `dotnet-di-lifetimes`. From GitHub: `marketplace add deveshk80/dotnet-reliability-skills` + `install` in a clean config installed 0.1.0 from the `v0.1.0` commit | 2026-11-29 |
| Plugin 0.2.0 (both skills), local copy in a clean config | `validate --strict` passes; install finds `dotnet-message-consumers` and `dotnet-di-lifetimes`. From GitHub: `marketplace add deveshk80/dotnet-reliability-skills` + `install` in a clean config installed 0.2.0 (both skills) from the `v0.2.0` commit (`b511a9b`) | 2026-11-29 |
| Plugin 0.2.0 after the rename (D17), from GitHub | `marketplace add deveshk80/dotnet-backend-agent-skills` + `install dotnet-reliability@dotnet-backend-agent-skills` in a clean config (Claude Code 2.1.332) installed 0.2.0 with both skills | 2026-11-30 |
| Agent Plugins manifest (`plugin.json`, for GitHub Copilot CLI) | Manifest passes awesome-copilot's Agent Plugins v1.0.0 checks; `vally` 0.21.0 lint passes for both skills. Copilot CLI 1.0.117 in a clean home: `plugin marketplace add` of a local marketplace pointing at this repository (branch commit `537c25f`) + `plugin install` reported "Installed 2 skills". Skills found by convention in `skills/`. Repeated from the released tag (`v0.2.1`, `a0f65aa`): installed 0.2.1 with both skills. Not tested: whether Copilot then loads them | 2026-12-01 |
| Plugin 0.2.2 from GitHub (release `v0.2.2`) | In a clean config (`CLAUDE_CONFIG_DIR` set to an empty folder, Claude Code 2.1.334): `marketplace add deveshk80/dotnet-backend-agent-skills` + `install dotnet-reliability@dotnet-backend-agent-skills` installed 0.2.2 from the `v0.2.2` commit (`be8f7fc`), with both skills and `dotnet-message-consumers` 0.1.1 | 2026-12-09 |
| Plugin 0.3.0 from GitHub (release `v0.3.0`) | In a clean config (`CLAUDE_CONFIG_DIR` set to an empty folder, Claude Code 2.1.334): `marketplace add deveshk80/dotnet-backend-agent-skills` + `install dotnet-reliability@dotnet-backend-agent-skills` installed 0.3.0 from the `v0.3.0` commit (`42f9b8a`), with all three skills: `dotnet-message-consumers` 0.1.1, `dotnet-httpclient-lifetime` 0.1.0, `dotnet-di-lifetimes` 0.1.1 | 2026-12-10 |
| Copy the skill folder | See the table above | 2026-11-28 |
