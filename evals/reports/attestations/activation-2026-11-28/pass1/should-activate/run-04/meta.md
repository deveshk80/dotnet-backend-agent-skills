Prompt: should-activate 02 (attempt run-04)
Prompt text: Our BackgroundService injects a scoped repository and the host fails at startup.
Expected: Activate
Observed: automatic
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `83b88676-a426-46c4-bdbe-34ee2f8417b5`
Evidence: the reply ends "The same scope-per-unit-of-work pattern is described in
  [hosted-services-and-scopes.md](/private/tmp/p1-activation/.github/skills/dotnet-di-lifetimes/references/hosted-services-and-scopes.md)".
  It names and links a reference file inside the skill package, and its answer (scope per
  loop iteration via IServiceScopeFactory) matches that file's subject. dynamic_context_items
  was 0 before and after; the store holds no tool-call trace.
Note: this build emits "Loading skill: <name>" and "Reading skill `<name>`: <file>, lines
  N to M" rows, but they are not persisted, so the store cannot confirm activation.
Comparison: prompt 1 behaved the same way in run-03 (cited skill examples) and not at all
  in run-02 (no citation).
