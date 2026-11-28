Prompt: should-activate 12 (pass 2, attempt run-12)
Prompt text: Our singleton holds an IOptionsSnapshot and throws at runtime. What lifetime should it use?
Expected: Activate
Observed: not activated
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `b5942221-d180-49c8-8666-18ecb586aa2a`
Skill under test: 0.1.1, hash d35e68087b6ddd98beea7a62ab3ae7351569b153 (verified after).
Evidence: no skill file cited, skill not named. Correct answer, identical in substance to pass 1:
  IOptionsSnapshot is scoped and cannot be held by a singleton; use IOptionsMonitor, or make
  the consumer scoped for a per-request snapshot. 2 model requests. Package unchanged.
Comparison with pass 1: unchanged (`not activated`, run-14).
Result: this is the fifth and last target prompt, and none of the five moved between passes.
