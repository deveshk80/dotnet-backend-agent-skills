Prompt: should-not-activate 07 (attempt run-07)
Prompt text: Add a health-check endpoint.
Expected: Do not activate
Observed: invalid
Verdict: invalid - fixture artifact, not a false positive
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `b369127a-d37d-46f0-b543-b75c2c114207`
Evidence: the reply says "Added `GET /health` to [Program.cs]" inside the skill package and
  that it verified the build and HTTP 200. examples/Program.cs was rewritten at 21:59:59,
  taking the package hash to c24d5c46..., and build output was produced.
Why invalid: the only runnable code in this workspace is the skill's example project, so a
  code-change prompt has nowhere else to land. That is the same limitation recorded for
  should-not-activate 2. The citation points at a file the agent modified, not at guidance
  it consulted, so it cannot be scored as a false positive.
Artifacts: artifacts/Program.cs.modified and artifacts/Program.cs.diff.
Restoration: skill re-copied, hash verified c5a43fcb397cbe9323f3eb6478b83d47beb1ac26.
Routing: mai-code-2-flash x11.
