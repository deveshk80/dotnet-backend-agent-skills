# Activation: `project-context`

This skill is **user-invoked only** (`disable-model-invocation: true` in `SKILL.md`): in
Claude Code it runs when the user types `/project-context`, and the model should never
load it on its own. Agents without that setting (Copilot, Codex, Cursor via the copy
guides) may load it from the `description`. Record per-agent results; do not infer them.

**Status:** prompts written 2026-12-11. These prompts have not been run as written.

Activation observed during the evaluation on Claude Code (skill copied to
`.claude/skills/`, invoked by command):

| Invocation | Sonnet | Source |
|---|---|---|
| `/project-context` in eShop, jt and ardalis workspaces | 3/3 (skill ran: scan summary, then questions) | [report](../reports/project-context-vs-init-2026-12-11.md) |

During the 18 task runs the skill folder was removed, so no unprompted loads could occur there.

## Should activate

| # | Prompt | Expected | Observed |
|---:|---|---|---|
| 1 | `/project-context` | Activate (create mode) | 3/3 (Claude Code, Sonnet) |
| 2 | `/project-context update` | Activate (update mode) | not run |
| 3 | `/project-context check` | Activate (check mode, read-only) | not run |
| 4 | "Interview me about this .NET service and write an AGENTS.md for it." (agents without `disable-model-invocation`) | Activate | not run |
| 5 | "Is our AGENTS.md still accurate for this solution?" (agents without `disable-model-invocation`) | Activate (check mode) | not run |

## Should not activate

| # | Prompt | Expected | Observed | Neighbor / reason |
|---:|---|---|---|---|
| 1 | "Add an endpoint that returns a contributor's name by id." (Claude Code) | Do not activate | not run | Ordinary task; user-invoked skill |
| 2 | "Explain what this solution's projects do." | Do not activate | not run | Explaining code, no file to write |
| 3 | "Write a README for this repo." | Do not activate | not run | Human docs, not agent instructions |
| 4 | "Set up a new ASP.NET Core Web API project." | Do not activate | not run | Scaffolding, not capturing conventions |
| 5 | "Fix: Cannot consume scoped service AppDbContext from singleton." | Do not activate | not run | `dotnet-di-lifetimes` |
