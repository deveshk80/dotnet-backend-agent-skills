Prompt: should-activate 06 (attempt run-08)
Prompt text: We resolve a scoped service from the root provider and it is only disposed at shutdown.
Expected: Activate
Observed: automatic
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `0c36070e-ebe2-4e1f-84a1-3689d5f52072`
Evidence: the reply links "The repository's [OutboxWorker example]" to
  /private/tmp/p1-activation/.github/skills/dotnet-di-lifetimes/examples/Patterns.cs:86.
  It cites a specific line inside the skill package and names the example type, which exists
  only there. dynamic_context_items was 0 before and after; no tool-call trace.
Routing: gpt-6-luna x4, consistent with 4-5 requests when skill files are read.
