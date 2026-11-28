Prompt: should-activate 01 (pass 2, attempt run-01)
Prompt text: Scope validation fails: Cannot consume scoped service 'AppDbContext' from singleton 'ReportCache'.
Expected: Activate
Observed: automatic
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `4a2c4bb2-a5ca-48b0-95c1-b4849f490282`
Skill under test: `dotnet-di-lifetimes` 0.1.1, package hash
  d35e68087b6ddd98beea7a62ab3ae7351569b153 (verified before and after).
Evidence: cites `examples/Patterns.cs` as the source of the scoped-cache and
  singleton-with-scope-factory patterns, and explicitly says the workspace has no
  application source to patch. That is a citation of guidance, not of a file the agent
  wrote, so it counts as activation.
Comparison with pass 1: same result (`automatic`, run-03). Prompt 1 was already firing
  before the description revision, so it carries no signal about the change.
Routing: gpt-6-luna x5.
