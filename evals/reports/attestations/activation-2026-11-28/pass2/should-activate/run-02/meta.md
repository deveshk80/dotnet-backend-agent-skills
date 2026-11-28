Prompt: should-activate 02 (pass 2, attempt run-02)
Prompt text: Our BackgroundService injects a scoped repository and the host fails at startup.
Expected: Activate
Observed: not activated
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `5f069607-b1f0-4663-b297-bc5cfcfcadf4`
Skill under test: 0.1.1, hash d35e68087b6ddd98beea7a62ab3ae7351569b153 (verified after).
Evidence: no skill file cited, skill not named. The answer is the same guidance pass 1 gave:
  AddHostedService registers the BackgroundService as a singleton, keep the repository
  scoped, inject IServiceScopeFactory, create and dispose a scope per loop iteration, with
  equivalent C#.
Comparison with pass 1: REGRESSION on the citation test - pass 1 (run-04) was `automatic`
  and cited references/hosted-services-and-scopes.md; pass 2 gives a materially identical
  answer with no citation. The guidance did not change, only whether the file was cited.
Interpretation: this flip is the strongest evidence so far that the citation signal is
  noisy at the level of a single run. It does not show the description revision hurt; it
  shows one sample per prompt cannot distinguish a real shift from variance.
Routing: gpt-6-luna x4.
