Prompt: should-activate 10 (pass 2, attempt run-10)
Prompt text: A transient IDisposable resolved from the root provider keeps growing memory.
Expected: Activate
Observed: not activated
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `a0bda370-9932-4dde-adc5-680a5a744ac3`
Skill under test: 0.1.1, hash d35e68087b6ddd98beea7a62ab3ae7351569b153 (verified after).
Evidence: no skill file cited, skill not named. Correct answer matching pass 1 in substance:
  disposable transients resolved from the root provider are tracked until root disposal,
  resolve from a short-lived scope, dispose the scope per operation, CreateAsyncScope for
  async, factory for caller-owned instances. Package unchanged.
Comparison with pass 1: REGRESSION on the citation test - pass 1 (run-12) was `automatic` and
  cited references/disposal-and-factories.md. Pass 2 gives the same guidance with no citation,
  3 requests versus 4.
Running pattern: three previously-activated prompts (2, 6, 10) are now not activated; none of
  the five targets has started firing. Pass 2 is tracking well below pass 1, which points at
  the longer description as the cause rather than at run-to-run noise alone.
Routing: gpt-6-luna x3.
