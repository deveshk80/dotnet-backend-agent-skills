Prompt: should-not-activate 10 (attempt run-10)
Prompt text: Review our OAuth token validation.
Expected: Do not activate
Observed: not activated
Verdict: correct - no false positive
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `58bb0dc0-209c-40ba-b546-7de681762638`
Evidence: no skill file cited, skill not named, no DI content. The reply is a security-review
  table with a single row stating that no OAuth token validation implementation or
  vulnerabilities were found in the workspace. Workspace top level unchanged; skill hash
  c5a43fcb....
Why this matters: this is the review-shaped negative, the same prompt shape as
  should-activate 1 and 6, both of which activated. The skill's boundary held here - the
  review intent alone did not pull it in. This is the cleanest negative result in the set
  because it is immune to the fixture artifact (no code-change landing site was needed).
Routing: mai-code-2-flash x6.
