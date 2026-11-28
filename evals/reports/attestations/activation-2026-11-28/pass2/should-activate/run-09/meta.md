Prompt: should-activate 09 (pass 2, attempt run-09)
Prompt text: Who should dispose a service that the DI container created?
Expected: Activate
Observed: not activated
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `f7ca22fe-2832-42d4-b310-680403604bb1`
Skill under test: 0.1.1, hash d35e68087b6ddd98beea7a62ab3ae7351569b153 (verified after).
Evidence: no skill file cited, skill not named. Correct answer: the container disposes what it
  creates - singletons at root disposal, scoped/transient at scope disposal; instances passed
  to AddSingleton are caller-owned; new/ActivatorUtilities objects are creator-owned; do not
  dispose injected services. Package unchanged.
Comparison with pass 1: unchanged (`not activated`, run-11). Both runs used 2 model requests.
  "Disposal ownership" was already in the 0.1.0 description and is still there in 0.1.1, and
  the revision added "deciding who should dispose a service the container created". Neither
  version activated on this question.
Routing: mai-code-2-flash x2.
