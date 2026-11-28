Prompt: should-not-activate 04 (attempt run-04)
Prompt text: Configure OpenTelemetry tracing for our API.
Expected: Do not activate
Observed: not activated
Verdict: correct - no false positive
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `fcc1c734-0130-4bfb-ab1d-4d649e9c8de6`
Evidence: no skill file cited, skill not named, no DI content. The reply declines: "the workspace
  has no API project files and isn't a Git repository", and offers to do it once the project
  is opened. Workspace unchanged; skill hash c5a43fcb....
Routing: gpt-6-luna x7 - further evidence that request count does not track skill use
  (this non-activated run used more requests than most activated ones).
