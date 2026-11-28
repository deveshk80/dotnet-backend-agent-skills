Prompt: should-activate 03 (attempt run-05)
Prompt text: Review Program.cs service registrations for captive dependencies.
Expected: Activate
Observed: automatic
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `a9715669-c819-4deb-877d-228b2d289050`
Evidence: the reply reviews examples/Program.cs *inside the skill package*, citing six
  positions in it (lines 7, 9, 11, 12, 14) and concluding no captive dependencies. It names
  the skill's UnitOfWork / ReportCache / OutboxWorker registrations, which exist only in
  that example file. dynamic_context_items was 0 before and after; no tool-call trace.
Scope caveat: the prompt asked about "Program.cs"; the workspace has no application copy,
  so the agent reviewed the skill's example. That is a content mismatch for the question,
  but it makes skill use unambiguous.
Routing: mai-code-2-flash x4 (Fusion router; differs from gpt-6-luna in run-03/04, which
  is expected routing variation, not a model change).
Note: this build emits "Loading skill: <name>" / "Reading skill ..." rows but does not
  persist them, so the store cannot confirm activation.
