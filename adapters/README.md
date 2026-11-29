# Install

How to add the skills to your coding agent. Every path below installs from the
**`v0.1.0` release tag**, never from `main`, so a later change can't reach you
until you choose to update. These instructions work once v0.1.0 is released.

## Claude Code (plugin marketplace)

```bash
claude plugin marketplace add deveshk80/dotnet-reliability-skills
```

```bash
claude plugin install dotnet-reliability@dotnet-reliability-skills
```

Or inside a session: `/plugin marketplace add deveshk80/dotnet-reliability-skills`,
then `/plugin install dotnet-reliability@dotnet-reliability-skills`.

The plugin pins its content to the `v0.1.0` tag. It adds about 165 tokens to
every session (the skill's description) and about 4,000 when the skill is used.

Remove it with `claude plugin uninstall dotnet-reliability@dotnet-reliability-skills`.

## Any agent (copy the skill folder)

Get the release, then copy `skills/dotnet-di-lifetimes/` into your project's skill folder:

```bash
git clone --depth 1 --branch v0.1.0 https://github.com/deveshk80/dotnet-reliability-skills.git
```

| Agent | Copy to | Tested |
|---|---|---|
| Claude Code | `.claude/skills/dotnet-di-lifetimes/` | Yes, 2026-11-28: discovered and used on task prompts (Claude Code 2.1.332) |
| GitHub Copilot (VS Code) | `.github/skills/dotnet-di-lifetimes/` | Yes, 2026-11-28: discovered; used on 7 of 12 prompts where it should be (VS Code 1.147.0, Copilot Chat 0.75.0) |
| OpenAI Codex | `.agents/skills/dotnet-di-lifetimes/` | No: documented path, not tested |
| Cursor | `.cursor/skills/dotnet-di-lifetimes/` | No: documented path, not tested |

Remove it by deleting that folder.

## Always-on rules (optional)

Skills only load when the agent decides they're relevant, which doesn't always
happen. For the rules that matter most, paste the snippet from
[`skills/dotnet-di-lifetimes/guardrails.md`](../skills/dotnet-di-lifetimes/guardrails.md)
into your agent's always-on instructions: `CLAUDE.md`, `AGENTS.md`, or
`.github/copilot-instructions.md`. Remove it by deleting those lines.

## Rules for this page

- Link to the skill; don't restate it.
- Record the agent version and date of every test, and say "not tested" otherwise
  (`docs/compatibility.md` is the source of truth).
- Install paths point to a release tag, never `main`.
- No install scripts.
