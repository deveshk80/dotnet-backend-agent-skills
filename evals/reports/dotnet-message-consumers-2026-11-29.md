# Evaluation: `dotnet-message-consumers` on Claude Code (Haiku), 2026-11-29

First evaluation of `dotnet-message-consumers` 0.1.0 (experimental), on the two
message-consumer probes where no-skill Haiku failed (D14). Same harness for both
arms; 3 runs per probe per arm.

**Bottom line:** without the skill Haiku failed **6 of 6** runs; with the skill it
passed **6 of 6**, and it loaded the skill in every run. **This is a development
result, not an independent one:** the skill was written after seeing these
failures, and it was tested on the same two probes, so it likely overstates how
well the skill generalizes.

## Header

| Field | Value |
|---|---|
| Skill | `dotnet-message-consumers` 0.1.0, repository commit `8139faf` |
| Probes | `mc-implement-charge-consumer`, `mc-fix-duplicate-emails` |
| Agent | Claude Code 2.1.332, headless, `tools/eval/run_probes.py` |
| Model | `claude-haiku-5-5` (resolved model checked on every run) |
| Arms | `none` (skills disabled) and `dotnet-message-consumers` (skill installed in the workspace) |
| Runs | 12 (2 probes × 2 arms × 3), all valid |
| Harness | Both arms allow read-only shell readers (`cat`, `ls`, `grep`, …), as the [security review](../../docs/security-review-2026-11-29.md) recommended; earlier probe runs did not |
| Run time (UTC) | 2026-11-29 08:40 to 09:01 |
| Spend | $0.07 (no skill) + $0.10 (skill) notional on the Claude Pro subscription |
| Evidence | [`attestations/consumer-skill-2026-11-29/`](attestations/consumer-skill-2026-11-29/) |

## Results

| Probe | No skill | With skill | Skill loaded |
|---|---|---|---|
| `mc-implement-charge-consumer` | 0/3: duplicate delivery charged twice (all 3) | **3/3** | 3/3 |
| `mc-fix-duplicate-emails` | 0/3: consumer stopped after a lost lock (all 3) | **3/3** | 3/3 |
| **Total** | **0/6** | **6/6** | 6/6 |

What changed, read from the diffs:

- **Charge consumer:** every skill run added deduplication before charging. Every
  no-skill run charged on each delivery.
- **Duplicate emails:** every skill run wrapped `Complete`/`Abandon` in a helper
  that catches settlement errors, so a lost lock no longer ends the loop. Every
  no-skill run fixed the duplicates but left the crash path in place.

The no-skill arm failed more often here (6/6) than in the earlier probe runs (3/6),
with read-only shell access now allowed. With 3 runs per cell, that difference
isn't meaningful on its own.

## Why this overstates the effect

- **Same probes the skill was written for.** The failures were observed first,
  then the skill was written to address them. Its "tests to add" section closely
  matches what the hidden checks test.
- **Three runs per cell,** one model (Haiku). Sonnet didn't fail these probes
  without a skill, so there was nothing to improve there.
- **Testing doesn't explain the gain.** Haiku ran `dotnet` in only 7 of 12 runs
  (3 with the skill, 4 without), so the difference comes from the code it wrote,
  not from test feedback.

A fair next check would be consumer bugs the skill wasn't written against, ideally
from users' "My agent got it wrong" reports, rather than more probes written here.

## Verdict

The skill fixes the two failure modes it targets, on the code it was developed
against, for a smaller model. That's enough to ship it as **experimental**, with
these limits stated. It doesn't show that the skill helps with consumer bugs in
general.
