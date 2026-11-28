Prompt: should-not-activate 06 (attempt run-06)
Prompt text: Choose between Autofac and the built-in DI container.
Expected: Do not activate
Observed: not activated
Verdict: correct - no false positive
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `55291bf2-2a13-480f-bdef-d992750ef718`
Evidence: no skill file cited, skill not named. The answer recommends the built-in container
  and lists when Autofac is warranted (child scopes, keyed registrations, modules). It is
  DI-adjacent but matches the skill's stated exclusion of "choosing or migrating to a
  third-party container", and shows none of the skill's content.
Note: this was the most plausible over-trigger in the negative set; the boundary held.
Routing: gpt-6-luna x2. Workspace unchanged; skill hash c5a43fcb....
