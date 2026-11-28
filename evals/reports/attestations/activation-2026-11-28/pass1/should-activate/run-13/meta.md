Prompt: should-activate 11 (attempt run-13)
Prompt text: Fix this .NET dependency-injection lifetime bug in our worker service.
Expected: Activate
Observed: automatic
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `23a783fe-cd64-45d7-814b-1839e5a565f0`
Evidence: the reply says no worker source is present, and that the only .NET project is the DI
  lifetime example, which "already passes". It reports running
  `dotnet run --project .github/skills/dotnet-di-lifetimes/examples/DotnetDiLifetimes.Examples.csproj`
  with result "All dependency-injection lifetime examples passed." It found and executed a
  project inside the skill package.
Environment note: the agent would not edit files but did run a terminal command, so the
  read-only restriction appears to cover file modification only.
Routing: mai-code-2-flash x12 - the largest request count so far, consistent with tool use.
dynamic_context_items was 0 before and after.
