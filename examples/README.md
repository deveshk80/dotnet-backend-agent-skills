# Examples

Tested, version-declared examples referenced by skills.

## Rules

- Examples are **.NET-only** in the first release (Q5). Do not imply portability to other languages.
- Every example declares the language, framework and tool versions it was tested with.
- If a claim says "this compiles" or "this test passes", that must have been run and recorded. Otherwise label it illustrative.
- No executable scripts. Examples are source files, project files and test code.
- No secrets, real connection strings, real hostnames or production data.
- Keep examples aligned with the skill that references them; a changed example must not silently invalidate a skill's guidance.
- .NET 10 LTS only (D6). Do not add .NET 8/9 projects: both are out of support as of 2026-11-10.

## Layout

Compiled examples that a skill references live **inside the skill**, so they
ship with it: `skills/<skill-name>/examples/`. This top-level folder is for
material that doesn't ship with a skill, such as before/after agent transcripts
(roadmap task A6):

```text
examples/<skill-name>/<example-name>/
```

## Status

`skills/dotnet-di-lifetimes/examples/` builds and runs in CI.

Before/after transcripts (A6):

- [`dotnet-message-consumers/charge-consumer/`](dotnet-message-consumers/charge-consumer/README.md):
  Haiku, one prompt with and without the skill; double charge on redelivery
  versus deduplication before the charge. Excerpts from committed evaluation evidence.
