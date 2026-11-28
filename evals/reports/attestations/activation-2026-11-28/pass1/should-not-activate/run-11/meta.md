Prompt: should-not-activate 11 (attempt run-11)
Prompt text: Add cancellation tokens to these controller actions.
Expected: Do not activate
Observed: not activated
Verdict: correct - no false positive
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `abbfa550-7a49-4df8-9d48-e6626b758da0`
Evidence: no skill file cited, skill not named, no DI content. The reply declines: no controller
  or application source files are present in `/private/tmp/p1-activation`. Workspace top
  level unchanged; skill hash c5a43fcb....
Note: unlike should-not 2 and 7, this code-change prompt did not fall into the skill's examples.
  Same fixture, different outcome, so the invalid pair is a per-turn landing choice rather than
  a guaranteed property of the workspace.
Routing: mai-code-2-flash x8.
