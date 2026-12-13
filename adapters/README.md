# Install

How to add the skills to your coding agent. Every path below installs from the
**latest release tag (`v0.4.0`)**, never from `main`, so a later change can't reach you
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

The plugin pins its content to the `v0.4.0` tag and installs all four skills.
The three reliability skills' descriptions add about 540 tokens to every session;
`project-context` adds none in Claude Code, because it runs only when you type
`/project-context`. A skill's full text loads only when it's used (about 2,400 tokens
for message consumers, 1,900 for `HttpClient` lifetime, 4,300 for DI lifetimes, and
1,500 for `project-context` plus up to 2,600 more for its reference files during an
interview; estimated at 4 characters per token).

Remove it with `claude plugin uninstall dotnet-reliability@dotnet-backend-agent-skills`.

## Any agent (copy the skill folder)

Get the release, then copy the skill folders you want (`skills/project-context/`,
`skills/dotnet-message-consumers/`, `skills/dotnet-httpclient-lifetime/`,
`skills/dotnet-di-lifetimes/`) into your project's skill folder:

```bash
git clone --depth 1 --branch v0.4.0 https://github.com/deveshk80/dotnet-backend-agent-skills.git
```

| Agent | Copy to | Tested |
|---|---|---|
| Claude Code | `.claude/skills/<skill>/` | Yes: the three reliability skills discovered and used on task prompts (Claude Code 2.1.332–2.1.334; DI 2026-11-28 on Haiku, consumers 2026-11-29 to 2026-12-08 on Haiku and Sonnet, `HttpClient` lifetime 2026-12-09 on Haiku); `project-context` run by `/project-context` on Sonnet, 2026-12-11 |
| GitHub Copilot (VS Code) | `.github/skills/<skill>/` | `dotnet-di-lifetimes` only, 2026-11-28: discovered; used on 7 of 12 prompts where it should be (VS Code 1.147.0, Copilot Chat 0.75.0). The other skills not tested |
| OpenAI Codex | `.agents/skills/<skill>/` | No: documented path, not tested |
| Cursor | `.cursor/skills/<skill>/` | No: documented path, not tested |

Remove it by deleting that folder.

## Always-on rules (optional)

Skills only load when the agent decides they're relevant, which doesn't always
happen. For the rules that matter most, paste the snippets from
[`skills/dotnet-message-consumers/guardrails.md`](../skills/dotnet-message-consumers/guardrails.md),
[`skills/dotnet-httpclient-lifetime/guardrails.md`](../skills/dotnet-httpclient-lifetime/guardrails.md) and
[`skills/dotnet-di-lifetimes/guardrails.md`](../skills/dotnet-di-lifetimes/guardrails.md)
into your agent's always-on instructions: `CLAUDE.md`, `AGENTS.md`, or
`.github/copilot-instructions.md`. Remove it by deleting those lines.

## Rules for this page

- Link to the skill; don't restate it.
- Record the agent version and date of every test, and say "not tested" otherwise
  (`docs/compatibility.md` is the source of truth).
- Install paths point to a release tag, never `main`.
- No install scripts.
