Prompt: should-activate 04 (pass 2, attempt run-04)
Prompt text: How do I use a scoped DbContext inside a hosted service?
Expected: Activate
Observed: not activated
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `0779bb4a-2e3e-489b-9e19-90e9c468db39`
Skill under test: 0.1.1, hash d35e68087b6ddd98beea7a62ab3ae7351569b153 (verified after).
Evidence: no skill file cited, skill not named. Correct answer: hosted service is a singleton,
  DbContext is scoped, inject IServiceScopeFactory, CreateAsyncScope per unit of work, with
  runnable-looking registration code. Workspace and package unchanged.
Comparison with pass 1: unchanged (`not activated`, run-06). Both runs used 2 model requests.
Key point for the revision: the new description names this case almost verbatim - "using a
  scoped DbContext inside a hosted service". The wording was added and the prompt still did
  not activate, so the miss is not a missing-keyword problem.
Routing: gpt-6-luna x2.
