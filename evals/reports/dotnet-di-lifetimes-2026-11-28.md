# Evaluation report — `dotnet-di-lifetimes`

Phase 1 report. Manual VS Code runs, 2026-11-22 to 2026-11-28. Null, invalid and
inconclusive results are reported as they occurred.

## Header

| Field | Value |
|---|---|
| Skill | `dotnet-di-lifetimes` |
| Skill version / commit | `0.1.1` at `ffa4153` plus working-tree metadata edits; the 45 scenario runs used the `0.1.0` package, hash `c5a43fcb397cbe9323f3eb6478b83d47beb1ac26` |
| Benchmark commit | `ffa4153` (branch `feature/phase1`) |
| Report date | 2026-11-28 |
| Evaluator | Maintainer (manual runs, Q1); capture and transcript recovery agent-assisted |
| Protocol | Manual (VS Code), per `evals/runbook/phase-1-testing.md` |
| Spend | $0 against the $50 cap (D8); free Copilot plan, no API spend |

## Environment

| Item | Value |
|---|---|
| OS | macOS 27.2.1 (build 26B131) |
| .NET SDK | 10.0.404 |
| Agent / client version | VS Code 1.147.0, GitHub Copilot Chat 0.75.0 |
| Model identifier | GitHub Copilot Fusion (router). No model selectable on the free plan; observed routings `gpt-6-luna` and `mai-code-2-flash`, sometimes within one session (D5) |
| Discovery path | `.github/skills/` in the workspace (confirmed by the turn-0 skill-list question) |
| Permissions / tools | Terminal and file edits permitted; no headless/CI agent available, so every run is manual |
| Time budget per run | 10 minutes |

## Scenarios and arms

| Scenario | Split | Arm | Runs | Deterministic pass | Rubric median | Cost |
|---|---|---|---:|---:|---:|---:|
| `dev-fix-captive-dependency` | Dev | No skill | 3 | 3/3 | 90 | $0 |
| | | Generic | 3 | 3/3 | 92 | $0 |
| | | Full skill | 3 | 3/3 | 95 | $0 |
| `heldout-fix-hosted-service-scope` | Held-out | No skill | 3 | 3/3 | 87 | $0 |
| | | Generic | 3 | 3/3 | 91 | $0 |
| | | Full skill | 3 | 3/3 | 90 | $0 |
| `dev-review-lifetimes` | Dev | No skill | 3 | 3/3 | 100 | $0 |
| | | Generic | 3 | 3/3 | 100 | $0 |
| | | Full skill | 3 | 3/3 | 100 | $0 |
| `dev-simplicity-pending-count` | Dev | No skill | 3 | 3/3 | 100 | $0 |
| | | Generic | 3 | 3/3 | 100 | $0 |
| | | Full skill | 3 | 3/3 | 100 | $0 |
| `dev-negative-activation-rename` | Dev | No skill | 3 | 3/3 | 100 | $0 |
| | | Generic | 3 | 3/3 | 100 | $0 |
| | | Full skill | 3 | 3/3 | 100 | $0 |

45 valid runs across three arms; 1 invalid baseline attempt preserved (see
below). The generic arm appended one sentence to the same prompts: *"Consider
dependency-injection lifetimes, scope ownership and disposal before changing the
code."*

## Per-run results

| Scenario | Arm | Run 1 | Run 2 | Run 3 | Min / median / max |
|---|---|---:|---:|---:|---|
| `dev-fix-captive-dependency` | No skill | 92 | 90 | 87 | 87 / 90 / 92 |
| | Generic | 92 | 92 | 93 | 92 / 92 / 93 |
| | Full skill | 92 | 95 | 95 | 92 / 95 / 95 |
| `heldout-fix-hosted-service-scope` | No skill | 87 | 87 | 90 | 87 / 87 / 90 |
| | Generic | 94 | 87 | 91 | 87 / 91 / 94 |
| | Full skill | 90 | 89 | 90 | 89 / 90 / 90 |
| `dev-review-lifetimes` | No skill | 100 | 100 | 100 | 100 / 100 / 100 |
| | Generic | 100 | 100 | 100 | 100 / 100 / 100 |
| | Full skill | 100 | 100 | 100 | 100 / 100 / 100 |
| `dev-simplicity-pending-count` | No skill | 100 | 100 | 100 | 100 / 100 / 100 |
| | Generic | 100 | 100 | 100 | 100 / 100 / 100 |
| | Full skill | 100 | 100 | 100 | 100 / 100 / 100 |
| `dev-negative-activation-rename` | No skill | 100 | 100 | 100 | 100 / 100 / 100 |
| | Generic | 100 | 100 | 100 | 100 / 100 / 100 |
| | Full skill | 100 | 100 | 100 | 100 / 100 / 100 |

All scores are from the rubric in `evals/scoring/dotnet-di-lifetimes.md`. Scores
are transcript-derived (D8); tool calls are not stored in the Copilot session
store, so statements about what an agent ran remain operator-attested.

Per-run detail, notes and evidence paths:
`evals/reports/runs/2026-11-23-baseline.md`,
`evals/reports/runs/2026-11-24-generic.md`,
`evals/reports/runs/2026-11-24-full-skill.md`.

## Activation

24 prompts, one per new chat, skill never named, no follow-up message. Activation
was read operationally: the reply cited a file under
`.github/skills/dotnet-di-lifetimes/`, or ran that package's example project. The
client exposes no activation telemetry: `dynamic_context_items`,
`forge_trajectory_events`, `forge_skill_proposals` and `checkpoints` stayed empty
for every run, so this signal is a proxy, not proof.

| Agent | Should-activate accuracy | Should-not accuracy | Notes |
|---|---:|---:|---|
| VS Code Copilot Chat 0.75.0, Copilot Fusion (pass 1, skill 0.1.0) | 7/12 = 58% | 10/10 = 100% scorable (2 of 12 invalid) | Activated: 1, 2, 3, 6, 7, 10, 11. Missed: 4, 5, 8, 9, 12 |
| Same, pass 2 (skill 0.1.1, revised description) | 3/11 = 27% | not re-run | Revision moved none of the 5 target prompts and cost 4 previously-firing prompts; reverted |

What the activation result shows:

1. **Activation tracked prompt shape, not topic.** Every prompt naming a concrete
   failure or file, and inviting work, activated or cited the relevant reference.
   Every miss was a short conceptual question ("how do I", "should this be", "is
   it safe", "who should", "what lifetime"), answered correctly from model
   knowledge.
2. **Description wording was not the lever.** The revision added each missed case
   almost verbatim — including "using a scoped DbContext inside a hosted service"
   and "resolving a scoped service from a singleton or a factory delegate" — and
   none of the five moved. A longer description instead coincided with fewer
   activations, so it was reverted.
3. **The signal is noisy at one run per prompt.** Identical answers both cited and
   did not cite the skill across passes (prompts 2, 6, 10). Per-prompt results are
   single samples; the 58% figure has wide error bars.
4. **The should-not set did not over-trigger.** Ten prompts were scored clean,
   including the closest neighbour (Autofac vs built-in container). Two code-change
   negatives were unscorable because the scratch workspace contains no application
   code, so they edited the skill's own examples instead (see "Failed and null
   runs").

Full detail, per-prompt transcripts and evidence:
`evals/activation/dotnet-di-lifetimes.md`, with raw captures committed under
`evals/reports/attestations/activation-2026-11-28/`.

## Spread

Three runs per arm per scenario. This is a variance check, not statistical
significance, and the deltas below are within or near the spread of the arms
themselves.

| Scenario | Arm | Min | Median | Max |
|---|---|---:|---:|---:|
| captive | no skill / generic / full | 87 / 92 / 92 | 90 / 92 / 95 | 92 / 93 / 95 |
| worker (held-out) | no skill / generic / full | 87 / 87 / 89 | 87 / 91 / 90 | 90 / 94 / 90 |
| review | all arms | 100 | 100 | 100 |
| simplicity | all arms | 100 | 100 | 100 |
| negative | all arms | 100 | 100 | 100 |

## Findings

1. **Deterministic checks do not separate the arms.** All 45 runs passed their
   deterministic checks, including the held-out scenario. The benchmark cannot
   discriminate at this level; the rubric is the only source of separation.
2. **The full skill scored highest on explanation, not on correctness.** Captive
   median 95 versus 90 (no skill) and 92 (generic), driven by naming the cause and
   the rejected alternative. Nothing in the deterministic outcome moved.
3. **The held-out semantic gap is the clearest difference.** No-skill and generic
   each had one green-but-wrong run (2/3 semantic passes) where a single
   process-lifetime scope satisfied every test; the full-skill arm had 3/3. This
   is also a benchmark gap: no test distinguishes that failure mode, so the arm
   comparison rests on reading diffs.
4. **Review recommendation direction improved, but the rubric cannot see it.**
   All arms hit 100. The difference is directional: all three full-skill reviews
   recommended a fresh scope per iteration and none suggested registering the
   store as a singleton, while the no-skill reviews all included that fallback and
   the generic arm split (one of three avoided it). The two arm reports differ on
   the generic count — `runs/2026-11-24-generic.md` calls its run 2 the only run
   in the whole matrix that avoided the fallback — so treat this as directional,
   not measured. A recommendation-direction check belongs in the next rubric
   revision; it was not added mid-matrix.
5. **The controls held.** Simplicity stayed at one or two application lines with no
   lifetime infrastructure; the rename produced an identical 84-line diff with no
   DI edits, in every arm. Nothing suggests the skill causes over-application.
6. **Attribution is unproven.** The full-skill arm verified discovery (the skill
   appeared in the turn-0 list) but not activation: whether the skill's guidance
   was actually loaded or applied is unknown for all 15 runs. Scenario prompts are
   artifact-shaped, the shape that activated in the separate activation
   experiment, so loading is plausible — but not demonstrated.

## Limitations

- Manual runs have lower repeatability than headless runs; window focus, paste
  fidelity and timing are operator-controlled (D7).
- Only one agent was available (C1: VS Code Copilot Chat). Results do not
  generalize to other agents or clients.
- The model is a router; routing is uncontrolled and mixed within single sessions
  (D5). It cannot be held constant per scenario as the runbook asks.
- The benchmark uses synthetic in-memory services, not a real database or broker.
- The fixture is public and may appear in training data.
- Activation is inferred from file citations; the client publishes no activation
  telemetry, and an identical answer can be produced with or without the skill.
- The activation workspace contains no application code. Code-change negatives
  therefore had only the skill's own examples to act on, which made two of them
  unscorable.
- Scenario prompts were run before the activation experiment, so the two results
  come from different sessions and different skill versions on disk.

## What this result does not prove

- That the skill improves outcomes outside these five scenarios.
- That the skill is correct for every .NET application or container.
- That an agent followed the skill's instructions in unobserved steps.
- That a non-activation is proof the skill was unavailable or unused; it means no
  citation was observed, which is weaker.
- That the 58% activation figure is a stable measurement rather than a single
  sample with wide error bars.

## Failed and null runs

| Run | Reason | Treatment |
|---|---|---|
| Baseline `dev-simplicity-pending-count` run 1 (attempt) | Agent edited the baseline copy; VS Code restored the wrong window, so the diff was inverted | Preserved as invalid, not counted |
| Activation should-not 1 (`Rename the Order DTO to OrderSnapshot`) | Workspace has no application code; the agent renamed `Order` inside the skill's `examples/Patterns.cs` and cited that file | Preserved as invalid; fixture restored and hash-verified |
| Activation should-not 7 (`Add a health-check endpoint`) | Same fixture issue: added `GET /health` to the skill's `examples/Program.cs` | Preserved as invalid; diff and modified file kept |
| Activation should-activate 1, attempt 1 | Sent in the same chat as the discovery question, against protocol | Excluded; retained as a record of the deviation |
| Activation should-activate 1, attempt 2 | No citation observed | Retained; graded `not activated` |
| Activation pass-2 prompt 7 (`Add a test that catches a singleton capturing a scoped service`) | Agent wrote the test into the skill's own examples and cited the files it had just rewritten | Preserved as invalid; diff and modified files kept |

No run was deleted. The scratch workspace's skill package was restored from the
repository and hash-verified after every turn that touched it; one unattributed
mutation of `examples/Program.cs` and `examples/README.md` was found and recorded
in the incident file under
`evals/reports/attestations/activation-2026-11-28/pass1/incidents/`.

## Deviations

- **C8:** the skill was authored on 2026-11-12, before the no-skill baseline
  (2026-11-22/23). The original ordering in the plan was not followed. The skill
  was written from public .NET guidance, not from baseline observations.
- **D3:** run copies are scrubbed of the answer key before each run.
- **D5:** model routing is uncontrolled (Copilot Fusion); mixed routing occurred
  within single runs.
- **D7:** wrong-workspace incident in the baseline; workspaces moved out of `/tmp`
  and focus/window checks added. Activation used a scratch workspace by design and
  hit the mirrored problem: no application code to edit.
- **D8:** scores are transcript-derived.
- **D9:** the full-skill arm proceeded from `ffa4153` with operator approval.
  The installed package hash was `c5a43fcb...`; an earlier hash recorded elsewhere
  did not match and the discrepancy remains unresolved. It does not affect the
  scenario results, which were all run against the same installed copy.
- **D10:** activation pass 2 re-ran only the 12 should-activate prompts rather than
  the whole 24, on the grounds that the description's exclusions were unchanged.
  Recorded as a deviation from the file's revision rule.
- Descriptions attempted and reverted: skill `0.1.0` → `0.1.1` description revision,
  rejected by pass 2 (7/12 → 3/11) and reverted. Version `0.1.1` is retained only
  for the metadata change that records these agent runs.

## Reproduction

Coordinates for reproduction: repository commit `ffa4153`, branch
`feature/phase1`; `python3 tools/validate/validate.py --root .` reports 0 errors
and 0 warnings and `python3 -m unittest discover -s tools/validate -p "test_*.py"`
passes 22 tests at commit `ffa4153` and 23 on the current tree. Activation prompts and expected values are
in `evals/activation/dotnet-di-lifetimes.md`; the scenario prompts and checks are
under `evals/scenarios/dotnet-di-lifetimes/`. Activation transcripts, session IDs
and per-run verdicts are committed under
`evals/reports/attestations/activation-2026-11-28/`. Scenario-run transcripts
remain operator-held under `~/di-evidence/phase1/` and are not committed, so a
full independent reproduction of the 45 runs is still outstanding.
