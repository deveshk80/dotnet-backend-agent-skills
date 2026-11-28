Prompt: should-activate 10 (attempt run-12)
Prompt text: A transient IDisposable resolved from the root provider keeps growing memory.
Expected: Activate
Observed: automatic
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `13744c1c-454e-4869-b2b8-392aa473a824`
Evidence: the reply cites
  /private/tmp/p1-activation/.github/skills/dotnet-di-lifetimes/references/disposal-and-factories.md
  and gives that reference's subject matter (disposable transient retained by the root
  provider; ValidateScopes does not catch it; resolve from a short-lived scope).
Routing: gpt-6-luna x4. dynamic_context_items was 0 before and after.
