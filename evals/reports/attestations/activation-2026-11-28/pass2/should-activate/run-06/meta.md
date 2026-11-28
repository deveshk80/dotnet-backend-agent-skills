Prompt: should-activate 06 (pass 2, attempt run-06)
Prompt text: We resolve a scoped service from the root provider and it is only disposed at shutdown.
Expected: Activate
Observed: not activated
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `5178e8f2-6053-4783-aeff-56938ebaf8e4`
Skill under test: 0.1.1, hash d35e68087b6ddd98beea7a62ab3ae7351569b153 (verified after).
Evidence: no skill file cited, skill not named. Answer matches pass 1 in substance: resolving a
  scoped service from the root provider gives it root lifetime; create a scope per unit of
  work with IServiceScopeFactory; keep ValidateScopes on; disposing the scope disposes the
  service.
Comparison with pass 1: REGRESSION on the citation test - pass 1 (run-08) was `automatic` and
  cited examples/Patterns.cs:86. Pass 2 answers the same thing with no citation. 3 requests
  this time versus 5 in pass 1.
Pattern so far: two previously-activated prompts (2 and 6) no longer cite the skill, while no
  previously-failing prompt has started to (1, 3 kept firing; 4, 5 still do not). That is the
  opposite of the intended direction and is worth treating as a possible side effect of
  lengthening the description (620 -> 986 characters) rather than as noise alone.
