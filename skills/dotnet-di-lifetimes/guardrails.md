# Guardrails: dotnet-di-lifetimes

A short always-on version of this skill. Paste the **Snippet** section into the
instruction file your agent always reads:

| Agent | File |
|---|---|
| Claude Code | `CLAUDE.md` |
| GitHub Copilot | `.github/copilot-instructions.md` |
| Codex, Cursor and others | `AGENTS.md` |

Agents only load a skill when a task looks relevant. In testing, short
conceptual questions ("should this be scoped?") often didn't load it. These
rules apply on every task, including the ones where the skill doesn't load. They only restate the
skill; install the skill as well for the full workflow, decision table and
tests.

Matches skill version 0.1.1. Re-copy the snippet when you update the skill.

## Snippet

### .NET dependency-injection lifetimes

- Never fix a lifetime error by disabling `ValidateScopes` or `ValidateOnBuild`, or by removing the test that catches it.
- A singleton, including any hosted service or `BackgroundService`, must not take a scoped service such as a `DbContext` in its constructor; inject `IServiceScopeFactory` and create a scope per unit of work.
- A scope lives for one request, message or loop iteration, never for the whole process.
- Don't resolve scoped services from the root provider, and don't inject `IServiceProvider` into a singleton to resolve services later.
- Don't make a `DbContext` or other unit-of-work service a singleton to silence a lifetime error.
- Don't dispose services you received through constructor injection; dispose only what you create.
- When fixing a lifetime bug, add or keep a test that builds the provider with `ValidateScopes` and `ValidateOnBuild` enabled.
