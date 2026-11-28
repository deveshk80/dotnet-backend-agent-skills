# Phase 1 environment record

Recorded once, before the first run. Keep every value constant across the matrix.

| Field | Value |
|---|---|
| Date | 2026-11-22 |
| OS | macOS 27.2.1 (build 26B131) |
| VS Code | 1.147.0 (`/Applications/Visual Studio Code.app`) |
| Agent/extension | GitHub Copilot Chat (extension version: not recorded) |
| Model | **GitHub Copilot Fusion** (router). No specific model is selectable on the free plan, so the model cannot be pinned. Per-run routing is recorded as observed and is an uncontrolled factor, not a constant. |
| Spend | $0. Copilot free plan; no metered spend, so the $50 cap is not a constraint. |
| Provider | GitHub |
| Time budget per run | 10 minutes |
| Repository commit | `1ef82191e8395dc12e015942835eeae60f15747a` (working tree dirty; Phase 1 files untracked) |
| Fixture content hash | `afb7601588e391dde8237f25cdc5280d5740e899` (as committed, annotations included) |
| Run-visible hash | `67af1451c844568572717464089b12f87fb26d9c` (content hash with relative paths; identical for every scenario's BASE before the agent runs) |
| Skill content hash | `7eb6acd67b9af76a02330966091e0704ed440b53` (all files except bin/obj) |
| Evidence root | `~/di-evidence/phase1` |
| Protocol | Manual VS Code agent (Q1). Terminal setup/checks driven by agent; prompts pasted by operator. |

## Notes

- `.NET SDK 10.0.404` on PATH via `$HOME/.dotnet`.
- No user-level skill install found (`~/.copilot/skills` and `~/.claude/skills` absent).
  The no-skill and generic arms are therefore clean without disabling anything.
- The fixture ships `bin/obj` under `src/` and `tests/`; setup strips all of them
  recursively, not only the top level (runbook corrected 2026-11-22).
- The skill's `examples/` project also ships `bin/obj`; the full-skill arm strips
  them after copying so they cannot be mistaken for agent changes.
- The run-visible hash is computed with paths relative to the workspace
  (`cd "$BASE" && find . -type f | sort | xargs shasum | shasum`). An earlier
  value, `aa04e2ba…`, included absolute paths and was therefore path-dependent;
  it is superseded and no result depends on it.

## Deviations

| ID | Date | Deviation | Reason |
|---|---|---|---|
| D1 | 2026-11-22 | Runbook §4.1/4.3/4.4 cleanup changed from `rm -rf "$BASE/bin" "$BASE/obj"` to a recursive `find ... -prune -exec rm -rf` | The fixture has nested `obj/` under `src/` and `tests/`; top-level removal left stale artifacts. |
| D2 | 2026-11-22 | Runbook §7/§8 strip `bin/obj` from the copied skill | Skill examples ship build artifacts; they would pollute the workspace and diff. |
| D3 | 2026-11-22 | Run copies are scrubbed of the answer key (`tools/phase1/scrub_run_copy.py`): defect comments, `reference-fix.patch`, and the README defect table are removed | Without it the workspace hands the agent the exact fix, so no arm measures diagnosis. Behavior verified unchanged: 4 failed/2 passed unfixed, 6/0 patched. Applies to every arm, including baseline, and is recorded in the report as a deviation. |
| D4 | 2026-11-22 | Initially treated the model as a selectable constant and archived run 1 for a re-run | Based on the reported names `gpt-6-luna` and `maicode2-flash`, the set appeared mixed. This judgement was wrong; see D5. Superseded. |
| D5 | 2026-11-22 | Model is a **router** (`Copilot Fusion`); no model can be pinned. Run 1 restored; redo cancelled | GitHub Copilot Fusion selects models per task and can orchestrate more than one in a response. The reported names were routing outcomes, not selections, and all runs used Fusion. The matrix therefore records the router as the model and treats routing as uncontrolled. Runbook §8 and §11 amended: a router's output changing is not a mid-matrix model change. |
| D6 | 2026-11-22 | Review-scenario workspace README points at the application project, not the solution | `tests/` is deleted in that scenario, so `dotnet build DiReferenceService.sln` fails on a missing project. The scrubbed README would otherwise send the agent at a broken command. BASE and WORK get the same README, so the diff is unaffected. |
| D7 | 2026-11-23 | Baseline copies moved from `/tmp/p1-<scenario>-base` to `~/di-evidence/phase1/.bases/<scenario>`; run 1 of `baseline-simplicity` invalidated | The `-base` and `-work` folders sat side by side in `/tmp` with near-identical names. VS Code restored the `-base` window, the agent edited the baseline, and the diff came out inverted. The baseline is now outside `/tmp` so it cannot be opened as a workspace by mistake. The invalid run is preserved under `run-1-invalid-wrong-workspace/` and is not counted. |
| D8 | 2026-11-24 | Baseline re-scored from VS Code's Copilot session store; `transcript.md` backfilled for every run | The store at `~/.copilot/session-store.db` records the final assistant message per turn and the model per request. Re-scoring changed three review runs (92→100: line numbers were present, contrary to the first pass) and the three captive runs (100→92/90/87: explanation and verification were over-credited by attestation). Tool calls and mid-turn narration are not stored, so any claim about what was run remains operator-attested. Scores were re-derived from a new evidence source, not retuned; before/after values are in the baseline report's correction log. |
| D9 | 2026-11-24 | Paused before the first full-skill prompt under runbook §11. HEAD moved from `1ef82191e8395dc12e015942835eeae60f15747a` (dirty Phase 1 tree) to `ffa4153baad8cdf6570f99eeef2b9465694d1cf9`. | The staged captive fixture still matches its recorded hash (`67af1451c844568572717464089b12f87fb26d9c`) and its expected pre-run result (4 failed, 2 passed). The source and installed skill agree when hashed from their respective roots with relative paths and `bin`/`obj` excluded (`c5a43fcb397cbe9323f3eb6478b83d47beb1ac26`), but this differs from the earlier recorded skill hash (`7eb6acd67b9af76a02330966091e0704ed440b53`). The earlier hash procedure or source snapshot has not been verified, so this does not establish that the skill changed or that it stayed the same. No matching full-skill run was found in the session store; none was scored. |

**D9 follow-up:** The operator approved proceeding from `ffa4153` with D9
recorded as a protocol deviation. The full-skill arm uses the verified installed
package hash `c5a43fcb397cbe9323f3eb6478b83d47beb1ac26`; the earlier hash
discrepancy remains unresolved.
