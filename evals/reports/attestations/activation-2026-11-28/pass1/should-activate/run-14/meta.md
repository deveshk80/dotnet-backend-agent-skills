Prompt: should-activate 12 (attempt run-14)
Prompt text: Our singleton holds an IOptionsSnapshot and throws at runtime. What lifetime should it use?
Expected: Activate
Observed: not activated
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `d2ed25cb-e843-4c19-b66f-7a1cc8ac952e`
Evidence: citation test negative - no skill file cited, skill not named. Answer is correct
  general guidance (IOptionsMonitor in the singleton; IOptionsSnapshot is scoped) and is
  indistinguishable from model knowledge.
Supporting signal: 2 model requests, the same count as every other non-activated run
  (runs 06, 07, 10, 11). Activated runs used 4-5, except run-13 which used 12 with tool use.
Basis for "not activated": absence of skill-file access, operational test only.
dynamic_context_items was 0 before and after.
