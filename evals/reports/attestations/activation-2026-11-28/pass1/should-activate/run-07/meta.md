Prompt: should-activate 05 (attempt run-07)
Prompt text: Should this cache be singleton or scoped if it uses a DbContext?
Expected: Activate
Observed: not activated
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `be6ead6b-b212-4b0f-a10c-7e01c0067874`
Evidence: citation test negative - no file under `.github/skills/` is cited and the skill is
  not named. The answer is correct general guidance (scoped if it injects the context;
  singleton only if it does not retain one) and is indistinguishable from model knowledge.
Supporting signal: 3 model requests, versus 4-5 in runs 03-05 where skill files were read.
Basis for "not activated": absence of skill-file access in the transcript, operational test
  only. dynamic_context_items was 0 before and after.
