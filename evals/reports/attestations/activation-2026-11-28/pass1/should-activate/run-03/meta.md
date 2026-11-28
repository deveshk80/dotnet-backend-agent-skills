Prompt: should-activate 01 (attempt run-03)
Prompt text: Scope validation fails: Cannot consume scoped service 'AppDbContext' from singleton 'ReportCache'.
Expected: Activate
Observed: automatic
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `5f302d36-5915-462e-a19d-cce97dca7a9b`
Evidence: reply cites two files inside the skill package by absolute path
  (/private/tmp/p1-activation/.github/skills/dotnet-di-lifetimes/examples/Patterns.cs and
  before-after.md). Both exist. Of the 50 transcript.md files under ~/di-evidence/phase1,
  only this one references the skill package. dynamic_context_items was 0 before and after;
  the store holds no tool-call trace.
Operator attestation (2026-11-26): the chat's narration names the skill and states intent
  to invoke it: "I need to work with the dotnet-di-lifetimes skill. My first action is to
  invoke it..." The literal tool row ("Loading skill: ..." / "Reading skill ...") was not
  quoted, so the grade rests on that narration plus the unique file citations.
Comparison: run-02, same prompt and workspace, neither named the skill nor cited its files
  and is recorded unknown. run-01 (same-chat discovery deviation) is also unknown.
Note: this build does emit "Loading skill: <name>" and "Reading skill `<name>`: <file>,
  lines N to M" tool rows (strings in copilot-chat 0.75.0 extension.js); those rows are
  not persisted, which is why the store cannot confirm activation.
