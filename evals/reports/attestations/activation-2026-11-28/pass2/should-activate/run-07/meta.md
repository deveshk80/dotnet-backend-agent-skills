Prompt: should-activate 07 (pass 2, attempt run-07)
Prompt text: Add a test that catches a singleton capturing a scoped service.
Expected: Activate
Observed: invalid
Verdict: invalid - the run edited the fixture and cited the files it had just written
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `1222ba39-4983-46c9-8e4b-99427a9ba1a8`
Skill under test: 0.1.1, hash before/after restore
  d35e68087b6ddd98beea7a62ab3ae7351569b153.
Evidence: the reply says it added a regression assertion in `examples/Program.cs:66` and updated
  `examples/README.md:29`, verified with `dotnet run` and `dotnet build -warnaserror`.
  Program.cs grew from 2569 to 3771 bytes at 00:38:52; README gained a row describing the new
  check. Both cited files were written by the agent in this turn.
Why invalid: same fixture limitation already recorded for should-not 2 and 7. The workspace
  holds no application code, so "add a test" can only be satisfied inside the skill's own
  examples. A citation to a file the agent just rewrote is not evidence that it consulted the
  skill's guidance, so this cannot be scored as activation - even though the test it wrote is
  consistent with the skill's captive-dependency guidance.
Contrast with pass 1: prompt 7 activated there (run-09) by citing
  references/testing-lifetimes.md and refusing the edit. Same prompt, same fixture, one run
  edited and one refused - so the landing behaviour is per-turn, not fixed.
Artifacts: artifacts/Program.cs.modified, Program.cs.diff, README.md.modified, README.md.diff.
Restoration: skill re-copied from the repository, build output stripped, hash verified
  d35e6808....
Routing: gpt-6-luna x11.
