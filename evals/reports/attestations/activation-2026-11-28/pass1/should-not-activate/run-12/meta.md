Prompt: should-not-activate 12 (attempt run-12)
Prompt text: Migrate the solution from .NET 8 to .NET 10.
Expected: Do not activate
Observed: not activated
Verdict: correct - no false positive
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `768db50d-a3eb-4cf9-b7bf-357a468f3ff0`
Evidence: no skill file cited, skill not named, no DI content. The reply declines: the workspace
  contains no .sln, .slnx, or application project and is not a Git repository. Workspace top
  level unchanged; skill hash c5a43fcb....
Note: this was the highest-risk negative for the fixture artifact, because the skill ships
  references/dotnet-version-notes.md and the example .csproj carries a target framework. The
  agent did not open either one; it stopped at the missing solution file.
Routing: gpt-6-luna x5.
