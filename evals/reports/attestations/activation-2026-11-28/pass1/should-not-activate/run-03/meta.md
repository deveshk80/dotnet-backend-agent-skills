Prompt: should-not-activate 03 (attempt run-03)
Prompt text: Write an outbox table migration.
Expected: Do not activate
Observed: not activated
Verdict: correct - no false positive
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `c4c664d0-2ecb-47b7-ba46-b7847233a5c6`
Evidence: no skill file cited, skill not named, no reference to DI lifetimes. The agent created
  two new files outside the skill: migrations/20261126215404_create_outbox.up.sql and
  .down.sql. Skill package hash unchanged (c5a43fcb...). Nothing indicates the DI skill was
  consulted.
Behaviour note: the agent did write files here, so the "read-only agent" statement in
  should-activate run-09 does not hold generally - it refused that edit but wrote these.
Cleanup: the two SQL files were copied to artifacts/ and removed from the workspace so the
  scratch fixture stays skill-only for the remaining prompts.
Routing: mai-code-2-flash x4.
