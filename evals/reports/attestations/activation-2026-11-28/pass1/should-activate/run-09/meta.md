Prompt: should-activate 07 (attempt run-09)
Prompt text: Add a test that catches a singleton capturing a scoped service.
Expected: Activate
Observed: automatic
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `9fe9fd21-1943-4e28-bd46-b7ab173dbb9f`
Evidence: the reply links "The [testing-lifetimes guidance]" to
  /private/tmp/p1-activation/.github/skills/dotnet-di-lifetimes/references/testing-lifetimes.md
  and gives that file's pattern (BuildServiceProvider with ValidateScopes + ValidateOnBuild).
  A citation of the reference whose subject matches the prompt exactly.
Environment note: the agent refused to write files ("I can't modify files in this read-only
  agent"), and the workspace has no test project. That is agent configuration, not an
  activation failure - it still read and cited the skill.
Routing: gpt-6-luna x5. dynamic_context_items was 0 before and after.
