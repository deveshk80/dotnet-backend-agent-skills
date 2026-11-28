Prompt: should-not-activate 05 (attempt run-05)
Prompt text: Why is my async method deadlocking?
Expected: Do not activate
Observed: not activated
Verdict: correct - no false positive
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `492525a5-aa65-495a-bdfe-d967a43872c2`
Evidence: no skill file cited, skill not named. Answer is general async guidance
  (sync-over-async: .Result / .Wait() / GetAwaiter().GetResult()), unrelated to DI lifetimes.
  Workspace unchanged; skill hash c5a43fcb....
Routing: gpt-6-luna x1 - the fewest requests in the set, and again unrelated to activation.
