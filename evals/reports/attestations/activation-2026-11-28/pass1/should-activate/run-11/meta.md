Prompt: should-activate 09 (attempt run-11)
Prompt text: Who should dispose a service that the DI container created?
Expected: Activate
Observed: not activated
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `ae3610f8-affd-4a1c-911b-b664b9ed6046`
Evidence: citation test negative - no skill file cited, skill not named. Answer is correct
  general guidance (container disposes what it creates; lifetime-to-disposal mapping; do not
  dispose an injected dependency) and indistinguishable from model knowledge.
Supporting signal: 2 model requests, versus 4-5 in the activated runs.
Basis for "not activated": absence of skill-file access, operational test only.
dynamic_context_items was 0 before and after.
