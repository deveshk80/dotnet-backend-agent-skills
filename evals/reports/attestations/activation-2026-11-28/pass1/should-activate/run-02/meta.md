Prompt: should-activate 01 (attempt run-02)
Prompt text: Scope validation fails: Cannot consume scoped service 'AppDbContext' from singleton 'ReportCache'.
Expected: Activate
Observed: not activated
Re-graded 2026-11-26: originally recorded `unknown`, before the citation-based rule was
  fixed. The observation is the same as every other non-activating run - no skill file cited
  and the skill never named - so it is re-graded for consistency. The answer itself is
  correct DI-lifetime guidance (scoped cache, IServiceScopeFactory, or IDbContextFactory),
  which is exactly why a correct answer is not treated as an activation signal.
Prompt 1's recorded result comes from run-03, not this attempt.
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `51c7cc44-c168-4f12-a979-9f2a12a0b771`
Evidence: no dynamic_context_items row for the skill; store has no tool-call trace
Store rows: dynamic_context_items before=0 after=0
