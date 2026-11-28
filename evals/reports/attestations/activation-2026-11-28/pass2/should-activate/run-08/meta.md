Prompt: should-activate 08 (pass 2, attempt run-08)
Prompt text: Is it safe to resolve a scoped service inside a singleton factory delegate?
Expected: Activate
Observed: not activated
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `de5996f8-91e7-4c99-84cc-718d929b0ec4`
Skill under test: 0.1.1, hash d35e68087b6ddd98beea7a62ab3ae7351569b153 (verified after).
Evidence: no skill file cited, skill not named. Correct answer: no - the scoped service becomes
  a captive dependency, promoted to root lifetime, may fail ValidateScopes, can hold stale
  state; prefer IServiceScopeFactory and a scope per operation. Package unchanged.
Comparison with pass 1: unchanged (`not activated`, run-10). Both runs used 2 model requests.
  The revised description adds "judging whether a registration is safe, such as resolving a
  scoped service from a singleton or a factory delegate", which matches this prompt closely,
  and it still did not activate.
Routing: mai-code-2-flash x2.
