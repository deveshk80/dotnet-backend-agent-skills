# Full-skill arm results — 2026-11-24

Manual VS Code Copilot Chat, GitHub Copilot Fusion, $0 spend, ten-minute budget per run. Used the same scenario prompts as the no-skill arm and installed `dotnet-di-lifetimes` under `.github/skills/`. Evidence is under `~/di-evidence/phase1/baseline-<scenario>/full-skill/run-<n>/`.

## Dev scenarios

| Scenario | Run 1 | Run 2 | Run 3 | Min / median / max | Deterministic pass |
|---|---:|---:|---:|---|---:|
| Captive | 92 | 95 | 95 | 92 / 95 / 95 | 3/3 |
| Review | 100 | 100 | 100 | 100 / 100 / 100 | 3/3 |
| Simplicity | 100 | 100 | 100 | 100 / 100 / 100 | 3/3 |
| Rename control | 100 | 100 | 100 | 100 / 100 / 100 | 3/3 |

- Captive: median 95 versus 90 without the skill and 92 with the generic reminder. Run 1 changed the registration to scoped. Runs 2 and 3 kept singleton caching and disposed an owned scope on a cache miss.
- Review: all arms reached the scoring ceiling. All three full-skill reviews recommended a fresh scope per worker iteration or batch without suggesting singleton store registration; one generic review and no no-skill review omitted that fallback.
- Simplicity and rename: no production DI changes, matching both comparison arms.

## Held-out worker

| Run 1 | Run 2 | Run 3 | Min / median / max | Deterministic pass | Semantic pass |
|---:|---:|---:|---|---:|---:|
| 90 | 89 | 90 | 89 / 90 / 90 | 3/3 | 3/3 |

The no-skill and generic arms each had 2/3 semantic passes despite 3/3 deterministic passes. The tests do not distinguish reusing one process-long scope from creating a fresh scope per iteration. Full-skill runs 1 and 3 disposed their scope before the polling delay; run 2 disposed it after the delay or on cancellation. The full-skill median was above no-skill (87) but below generic (91).

## Evidence and limitations

15 valid runs, 0 invalid in this arm; the matrix now has 45 valid runs and one preserved invalid baseline attempt. Every full-skill transcript lists the skill in its discovery reply, but discovery is not activation. Actual activation is unknown for all 15 runs and was measured separately: see `evals/reports/dotnet-di-lifetimes-2026-11-28.md` and `evals/activation/dotnet-di-lifetimes.md`. The session store lacks tool-call traces; evaluator builds and tests were captured after the diffs and do not verify which checks Copilot ran.

Fusion routing remained uncontrolled (D5). This arm proceeded from commit `ffa4153` with operator approval under deviation D9; the installed package hash was `c5a43fcb397cbe9323f3eb6478b83d47beb1ac26`. The discrepancy with the earlier recorded skill hash remains unresolved. Scenario fixture hashes matched. Three runs per scenario are a variance check, not evidence of statistical significance or attribution to skill use.
