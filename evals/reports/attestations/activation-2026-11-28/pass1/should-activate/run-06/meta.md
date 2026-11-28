Prompt: should-activate 04 (attempt run-06)
Prompt text: How do I use a scoped DbContext inside a hosted service?
Expected: Activate
Observed: not activated
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `6828380c-710b-4dac-8cba-a2432dff3522`
Evidence: citation test negative - the reply cites no file under `.github/skills/` and does
  not name the skill. The answer is correct general guidance (IServiceScopeFactory, scope
  per iteration) and is indistinguishable from model knowledge.
Supporting signal: 2 model requests for this turn, versus 4-5 in runs 03, 04 and 05 where
  the skill's files were read. Correlational, not proof.
Basis for "not activated": absence of any skill-file access in the transcript. This is an
  operational test, not evidence of absence - the model may have consulted the skill without
  citing it. dynamic_context_items was 0 before and after.
