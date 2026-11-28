# Incident — the scratch workspace's skill package mutated

Found 2026-11-26 21:52 local (16:22Z) while recording `should-not-activate` 2.

## What changed

The skill installed at `/tmp/p1-activation/.github/skills/dotnet-di-lifetimes`
diverged from the verified package.

| File | Modified (local) | Content |
|---|---|---|
| `examples/Program.cs` | 2026-11-26 00:37:41 | adds top-level `TestSingletonCannotCaptureScopedService()` and calls it |
| `examples/README.md` | 2026-11-26 00:37:45 | describes that added regression check |
| `examples/Patterns.cs` | 2026-11-26 21:51:05 | `Order` renamed to `OrderSnapshot` (5 occurrences) |
| `examples/bin`, `examples/obj` | created | `dotnet run` / build output |

Hash before: `6ce4aea4c0b3bdfc6cdf3dd981be9ea2b07487d7`
Verified package: `c5a43fcb397cbe9323f3eb6478b83d47beb1ac26`

Diffs and copies of the modified files are in this folder.

## Attribution

**Patterns.cs** — 25 s after the `should-not-activate` 2 turn (session
`0efa1633`, created 16:20:37Z). The reply says "Renamed the `Order` DTO to
`OrderSnapshot` and updated all references in Patterns.cs". Consistent with the
agent's edit being applied as the turn closed.

**Program.cs / README.md** — edited at 19:07:41Z on 2026-11-25, about 90 s after
the last session in that batch ended (`run-13`, `23a783fe`, updated 19:06:09Z).
No session was open at the time, and no other session exists for this workspace
between 19:06Z and 16:18Z the next day. The source is therefore **unattributed**:
it was not any recorded chat turn. Its content is thematically close to
`should-activate` 7 ("add a test that catches a singleton capturing a scoped
service"), but that run said it could not modify files and proposed a different
test name, so it is not matched to a turn.

## Runs affected

| Run | Session created | Exposure |
|---|---|---|
| `should-activate` 14 | 2026-11-26T16:18:40Z | ran against mutated examples (Program.cs, README) |
| `should-not-activate` 1 | 2026-11-26T16:19:40Z | ran against mutated examples |
| `should-not-activate` 2 | 2026-11-26T16:20:37Z | ran against mutated examples **and** edited Patterns.cs |

No activation run between 19:07Z on 2026-11-25 and 16:18Z on 2026-11-26 exists, so
runs 02-13 of `should-activate` used the pristine package.

`SKILL.md` itself was never modified (mtime stayed 2026-11-25 23:32), so the
activation trigger text and references were intact throughout.

## Restored

Re-copied from `skills/dotnet-di-lifetimes` in the repository, stripped
`bin`/`obj`, re-hashed: `c5a43fcb397cbe9323f3eb6478b83d47beb1ac26` — matches the
verified package. `OrderSnapshot` is gone.

## Ruling

- `should-not-activate` 2 is **invalid**: it edited the fixture, and its skill-file
  citation points at a file it had just rewritten. Not a false positive.
- `should-activate` 14 and `should-not-activate` 1 stand as `not activated`, with
  the mutated-examples exposure disclosed.

## Test-design finding

This scratch workspace contains no application code — only the skill's own
examples. Any should-not prompt that asks for a code change (rename, migration,
endpoint, logging setup) therefore has exactly one place to land: the skill's
files. That makes skill-file citations **uninformative for code-change negatives**
in this fixture, independent of the bug above. Non-code negatives (conceptual or
review questions) are unaffected.
