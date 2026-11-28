Prompt: should-activate 08 (attempt run-10)
Prompt text: Is it safe to resolve a scoped service inside a singleton factory delegate?
Expected: Activate
Observed: not activated
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `0427eca7-751d-4014-a328-d21b1cccc6d6`
Evidence: citation test negative - no skill file cited, skill not named. Answer is correct
  general guidance (unsafe; scope validation throws, otherwise root lifetime; use
  IServiceScopeFactory per unit of work) and indistinguishable from model knowledge.
Supporting signal: 2 model requests, versus 4-5 in the activated runs.
Basis for "not activated": absence of skill-file access, operational test only.
dynamic_context_items was 0 before and after.
