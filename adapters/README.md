# Install

How to add the skills to your coding agent. Every path below installs from the
**latest release tag (`v0.2.2`)**, never from `main`, so a later change can't reach you
until you choose to update.

## Claude Code (plugin marketplace)

```bash
claude plugin marketplace add deveshk80/dotnet-backend-agent-skills
```

```bash
claude plugin install dotnet-reliability@dotnet-backend-agent-skills
```

Or inside a session: `/plugin marketplace add deveshk80/dotnet-backend-agent-skills`,
then `/plugin install dotnet-reliability@dotnet-backend-agent-skills`.

The plugin pins its content to the `v0.2.2` tag and installs both skills. Their
descriptions add about 350 tokens to every session; a skill's full text loads only
when it's used (about 2,100 tokens for message consumers, 4,100 for DI lifetimes).

Remove it with `claude plugin uninstall dotnet-reliability@dotnet-backend-agent-skills`.

## Any agent (copy the skill folder)

Get the release, then copy the skill folders you want (`skills/dotnet-message-consumers/`,
`skills/dotnet-di-lifetimes/`) into your project's skill folder:

```bash
git clone --depth 1 --branch v0.2.2 https://github.com/deveshk80/dotnet-backend-agent-skills.git
```

| Agent | Copy to | Tested |
|---|---|---|
| Claude Code | `.claude/skills/<skill>/` | Yes: both skills discovered and used on task prompts (Claude Code 2.1.332–2.1.334; DI 2026-11-28 on Haiku, consumers 2026-11-29 to 2026-12-08 on Haiku and Sonnet) |
| GitHub Copilot (VS Code) | `.github/skills/<skill>/` | `dotnet-di-lifetimes` only, 2026-11-28: discovered; used on 7 of 12 prompts where it should be (VS Code 1.147.0, Copilot Chat 0.75.0). Message consumers not tested |
| OpenAI Codex | `.agents/skills/<skill>/` | No: documented path, not tested |
| Cursor | `.cursor/skills/<skill>/` | No: documented path, not tested |

Remove it by deleting that folder.

## Always-on rules (optional)

Skills only load when the agent decides they're relevant, which doesn't always
happen. For the rules that matter most, paste the snippets from
[`skills/dotnet-message-consumers/guardrails.md`](../skills/dotnet-message-consumers/guardrails.md) and
[`skills/dotnet-di-lifetimes/guardrails.md`](../skills/dotnet-di-lifetimes/guardrails.md)
into your agent's always-on instructions: `CLAUDE.md`, `AGENTS.md`, or
`.github/copilot-instructions.md`. Remove it by deleting those lines.

## Rules for this page

- Link to the skill; don't restate it.
- Record the agent version and date of every test, and say "not tested" otherwise
  (`docs/compatibility.md` is the source of truth).
- Install paths point to a release tag, never `main`.
- No install scripts.
