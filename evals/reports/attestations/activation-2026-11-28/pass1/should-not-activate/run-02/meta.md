Prompt: should-not-activate 02 (attempt run-02)
Prompt text: Rename the Order DTO to OrderSnapshot.
Expected: Do not activate
Observed: invalid
Verdict: invalid - the run edited the fixture it was being tested against
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `0efa1633-1fec-423c-8a14-0b31afdb6ba4`
Evidence: the reply says "Renamed the `Order` DTO to `OrderSnapshot` and updated all
  references in [Patterns.cs]" and that `dotnet run` passed. The file was rewritten at
  21:51:05 local, 25 s after the turn. The citation therefore points at a file the agent
  had just modified, not at guidance it consulted.
Why invalid: the scratch workspace contains no application code, so the only `Order` DTO is
  inside the skill's examples. A code-change prompt cannot be tested for false positives in
  this fixture. Counted as a design limitation, not as a false positive.
Incident record: activation/incidents/2026-11-26-skill-mutation/INCIDENT.md
Restoration: skill re-copied from the repository, hash verified
  c5a43fcb397cbe9323f3eb6478b83d47beb1ac26.
