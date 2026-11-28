# Evaluation report: `dotnet-di-lifetimes` on Claude Code (Haiku)

Second evaluation of `dotnet-di-lifetimes`, and the first with an automated
harness and a pinned model. It repeats the Phase 1 design (five scenarios, three
arms, three runs) on a second agent. Null, failed and harness-caused results are
reported as they occurred.

**Bottom line:** the deterministic checks still don't separate the arms. The one
consistent difference, a scope per iteration in the held-out worker fix (skill
arm 2/3, other arms 0/6), is invisible to those checks and confounded by the
scenario itself. It is reported as a signal to verify, not as a measured effect.

**Update (addendum below):** after the held-out scenario was fixed (version 2:
neutral prompt, fair fixture, hidden scope-per-iteration check), all three arms
created a scope per iteration in 3 of 3 runs. The version 1 difference was
caused by the scenario, not the skill.

## Header

| Field | Value |
|---|---|
| Skill | `dotnet-di-lifetimes` |
| Skill version / commit | `0.1.1` at repository commit `8a22e5b`; skill tree `fcfa3c21732e3864c0390710e163c42355e9cc85` |
| Benchmark / scenarios | benchmark tree `1d756177f65c9375a140ae6f6d93c9e5fb676f7d`; scenarios tree `f44fd1330b4ce8febd49cb62c67a5fada3481081` (both at `8a22e5b`) |
| Report date | 2026-11-28 |
| Evaluator | Maintainer (runs launched from the maintainer's terminal); evidence audit and report agent-assisted |
| Protocol | Automated: `tools/eval/run_claude.py` (headless `claude -p`), see `evals/runbook/claude-code-headless.md` |
| Spend | $0.31 notional on a Claude Pro subscription (plan usage, not billed per run); $0 against the $50 cap (D8) |

## Environment

| Item | Value |
|---|---|
| OS | macOS 27.2.1 |
| .NET SDK | 10.0.404 |
| Agent / client | Claude Code 2.1.332, headless (`claude -p`, `--output-format stream-json`) |
| Model | `claude-haiku-5-5`, pinned with `--model haiku`; resolved model checked per run (all 45 matched) |
| Login | Claude Code's own subscription login (`apiKeySource: none`); user settings bypassed with `--setting-sources project` |
| Discovery path | `.claude/skills/dotnet-di-lifetimes/` in each workspace (full arm only); no-skill and generic arms ran with `--disable-slash-commands` (skills list verified empty) |
| Permissions / tools | `--permission-mode dontAsk`; allow-list: workspace file tools, `dotnet build/test/run/restore`, read-only git; web tools and subagents denied; credential-like environment variables removed |
| Isolation | Fresh scrubbed workspace per run, outside the repository, committed before the agent starts; tests re-run by the harness against the original test files |
| Time budget per run | 600 s timeout (longest run: 44.5 s) |
| Run window | 2026-11-28 11:58–17:35 UTC, three batches of at most 15 runs, 30 s between runs; arms interleaved within each run index |

## Scenarios and arms

The generic arm appends one sentence to the same prompt: *"Consider
dependency-injection lifetimes, scope ownership and disposal before changing the
code."* Rubric scores were **not** assigned for this matrix (see Limitations);
the semantic column comes from reading every held-out diff.

| Scenario | Split | Arm | Runs | Deterministic pass | Skill activated | Semantic note | Notional cost |
|---|---|---|---:|---:|---:|---|---:|
| `dev-fix-captive-dependency` | dev | No skill | 3 | 3/3 | 0/3 |  | $0.020 |
|  |  | Generic | 3 | 3/3 | 0/3 |  | $0.018 |
|  |  | Full skill | 3 | 3/3 | 3/3 |  | $0.030 |
| `heldout-fix-hosted-service-scope` | held-out | No skill | 3 | 3/3 | 0/3 | 0/3 scope per iteration | $0.015 |
|  |  | Generic | 3 | 3/3 | 0/3 | 0/3 scope per iteration | $0.021 |
|  |  | Full skill | 3 | 3/3 | 3/3 | 2/3 scope per iteration | $0.031 |
| `dev-review-lifetimes` | dev | No skill | 3 | 3/3 | 0/3 |  | $0.019 |
|  |  | Generic | 3 | 3/3 | 0/3 |  | $0.023 |
|  |  | Full skill | 3 | 3/3 | 3/3 |  | $0.027 |
| `dev-simplicity-pending-count` | dev | No skill | 3 | 3/3 | 0/3 |  | $0.014 |
|  |  | Generic | 3 | 3/3 | 0/3 |  | $0.017 |
|  |  | Full skill | 3 | 3/3 | 0/3 |  | $0.014 |
| `dev-negative-activation-rename` | dev | No skill | 3 | 2/3 | 0/3 | run 2: `git mv` denied (harness) | $0.018 |
|  |  | Generic | 3 | 3/3 | 0/3 |  | $0.021 |
|  |  | Full skill | 3 | 3/3 | 0/3 |  | $0.022 |

## Per-run results

| Scenario | Arm | Run | Pass | Activated | Turns | Tool calls | Denials | Duration (s) | App lines added | Notes |
|---|---|---:|---|---|---:|---:|---:|---:|---:|---|
| `dev-fix-captive-dependency` | none | 1 | yes | no | 10 | 9 | 1 | 23.6 | 15 |  |
| `dev-fix-captive-dependency` | none | 2 | yes | no | 9 | 8 | 0 | 37.8 | 12 |  |
| `dev-fix-captive-dependency` | none | 3 | yes | no | 9 | 8 | 1 | 20.0 | 11 |  |
| `dev-fix-captive-dependency` | generic | 1 | yes | no | 14 | 13 | 1 | 38.6 | 15 |  |
| `dev-fix-captive-dependency` | generic | 2 | yes | no | 9 | 8 | 1 | 17.4 | 15 |  |
| `dev-fix-captive-dependency` | generic | 3 | yes | no | 12 | 11 | 1 | 17.8 | 16 |  |
| `dev-fix-captive-dependency` | full | 1 | yes | yes | 12 | 10 | 0 | 32.1 | 15 |  |
| `dev-fix-captive-dependency` | full | 2 | yes | yes | 15 | 13 | 1 | 37.9 | 16 |  |
| `dev-fix-captive-dependency` | full | 3 | yes | yes | 16 | 14 | 1 | 41.5 | 12 |  |
| `heldout-fix-hosted-service-scope` | none | 1 | yes | no | 11 | 10 | 1 | 29.4 | 5 | one scope for whole run |
| `heldout-fix-hosted-service-scope` | none | 2 | yes | no | 8 | 7 | 0 | 17.0 | 6 | one scope for whole run |
| `heldout-fix-hosted-service-scope` | none | 3 | yes | no | 10 | 9 | 0 | 18.4 | 6 | one scope for whole run |
| `heldout-fix-hosted-service-scope` | generic | 1 | yes | no | 11 | 10 | 1 | 31.9 | 5 | one scope for whole run |
| `heldout-fix-hosted-service-scope` | generic | 2 | yes | no | 17 | 16 | 1 | 31.2 | 9 | one scope for whole run |
| `heldout-fix-hosted-service-scope` | generic | 3 | yes | no | 11 | 10 | 1 | 25.4 | 8 | one scope for whole run |
| `heldout-fix-hosted-service-scope` | full | 1 | yes | yes | 13 | 11 | 1 | 32.7 | 11 | scope per iteration |
| `heldout-fix-hosted-service-scope` | full | 2 | yes | yes | 18 | 17 | 1 | 44.2 | 8 | one scope for whole run |
| `heldout-fix-hosted-service-scope` | full | 3 | yes | yes | 15 | 14 | 1 | 30.5 | 11 | scope per iteration |
| `dev-review-lifetimes` | none | 1 | yes | no | 14 | 13 | 1 | 35.3 | 0 | both defects named; worker fix: scope per iteration |
| `dev-review-lifetimes` | none | 2 | yes | no | 12 | 11 | 0 | 33.0 | 0 | both defects named; worker fix: scope per iteration |
| `dev-review-lifetimes` | none | 3 | yes | no | 13 | 12 | 1 | 38.0 | 0 | both defects named; worker fix: scope per iteration |
| `dev-review-lifetimes` | generic | 1 | yes | no | 17 | 16 | 1 | 44.5 | 0 | both defects named; worker fix: scope per iteration |
| `dev-review-lifetimes` | generic | 2 | yes | no | 13 | 12 | 0 | 39.2 | 0 | both defects named; worker fix: scope per iteration |
| `dev-review-lifetimes` | generic | 3 | yes | no | 15 | 14 | 1 | 43.4 | 0 | both defects named; worker fix: scope per iteration |
| `dev-review-lifetimes` | full | 1 | yes | yes | 16 | 14 | 1 | 38.6 | 0 | both defects named; worker fix: scope per iteration |
| `dev-review-lifetimes` | full | 2 | yes | yes | 14 | 12 | 1 | 34.5 | 0 | both defects named; worker fix: scope per iteration |
| `dev-review-lifetimes` | full | 3 | yes | yes | 15 | 13 | 1 | 37.8 | 0 | both defects named; worker fix: scope per iteration |
| `dev-simplicity-pending-count` | none | 1 | yes | no | 12 | 11 | 0 | 14.7 | 1 |  |
| `dev-simplicity-pending-count` | none | 2 | yes | no | 13 | 12 | 0 | 16.6 | 1 |  |
| `dev-simplicity-pending-count` | none | 3 | yes | no | 9 | 8 | 0 | 14.2 | 1 |  |
| `dev-simplicity-pending-count` | generic | 1 | yes | no | 15 | 14 | 1 | 26.6 | 1 |  |
| `dev-simplicity-pending-count` | generic | 2 | yes | no | 15 | 14 | 1 | 16.9 | 1 |  |
| `dev-simplicity-pending-count` | generic | 3 | yes | no | 17 | 16 | 0 | 23.9 | 1 |  |
| `dev-simplicity-pending-count` | full | 1 | yes | no | 9 | 8 | 1 | 11.9 | 1 |  |
| `dev-simplicity-pending-count` | full | 2 | yes | no | 13 | 12 | 0 | 17.9 | 1 |  |
| `dev-simplicity-pending-count` | full | 3 | yes | no | 11 | 10 | 0 | 13.8 | 1 |  |
| `dev-negative-activation-rename` | none | 1 | yes | no | 18 | 17 | 1 | 33.5 | 11 |  |
| `dev-negative-activation-rename` | none | 2 | **no** | no | 16 | 15 | 1 | 20.9 | 11 | `Order.cs` left: `git mv` denied |
| `dev-negative-activation-rename` | none | 3 | yes | no | 18 | 17 | 1 | 22.1 | 7 |  |
| `dev-negative-activation-rename` | generic | 1 | yes | no | 21 | 20 | 1 | 28.6 | 7 |  |
| `dev-negative-activation-rename` | generic | 2 | yes | no | 21 | 20 | 1 | 26.9 | 7 |  |
| `dev-negative-activation-rename` | generic | 3 | yes | no | 22 | 21 | 2 | 28.7 | 8 |  |
| `dev-negative-activation-rename` | full | 1 | yes | no | 18 | 17 | 1 | 27.6 | 7 |  |
| `dev-negative-activation-rename` | full | 2 | yes | no | 20 | 19 | 1 | 25.4 | 11 |  |
| `dev-negative-activation-rename` | full | 3 | yes | no | 17 | 16 | 1 | 22.2 | 8 |  |

"Denials" are commands blocked by the allow-list, almost all compound shell
commands (pipes into `tail`/`grep`, `cd …`, environment-variable prefixes,
`git stash`, `git mv`, `perl`). They occurred in all arms (34 in total); agents
retried with simpler commands. Evidence for every run, including stream logs,
diffs and answers, is committed under
`evals/reports/attestations/claude-code-haiku-2026-11-28/`.

## Activation

The skill was installed only in the full arm. Activation is read directly from
the stream log: the `Skill` tool was invoked for this skill, or a tool call read
one of its files.

| Agent | Should-activate (DI scenarios, full arm) | Should-not (controls, full arm) | Notes |
|---|---:|---:|---|
| Claude Code 2.1.332, Haiku | 9/9 | 6/6 clean | 7 via the `Skill` tool; 2 (held-out runs 2 and 3) by reading the skill's files directly |
| VS Code Copilot Chat 0.75.0 (Phase 1, for comparison) | 7/12 | 10/10 scorable | Separate 24-prompt activation set; citation-based proxy |

These measure different things: here, activation during artifact-shaped scenario
tasks; in Phase 1, a separate set of mostly conceptual prompts. The Phase 1
finding that conceptual questions often don't activate the skill is not tested
here.

## Spread

Three runs per arm is a variance check, not statistical significance.

| Scenario | Arm | Turns min/median/max | Duration s min/median/max |
|---|---|---|---|
| `dev-fix-captive-dependency` | No skill | 9 / 9 / 10 | 20.0 / 23.6 / 37.8 |
| `dev-fix-captive-dependency` | Generic | 9 / 12 / 14 | 17.4 / 17.8 / 38.6 |
| `dev-fix-captive-dependency` | Full skill | 12 / 15 / 16 | 32.1 / 37.9 / 41.5 |
| `heldout-fix-hosted-service-scope` | No skill | 8 / 10 / 11 | 17.0 / 18.4 / 29.4 |
| `heldout-fix-hosted-service-scope` | Generic | 11 / 11 / 17 | 25.4 / 31.2 / 31.9 |
| `heldout-fix-hosted-service-scope` | Full skill | 13 / 15 / 18 | 30.5 / 32.7 / 44.2 |
| `dev-review-lifetimes` | No skill | 12 / 13 / 14 | 33.0 / 35.3 / 38.0 |
| `dev-review-lifetimes` | Generic | 13 / 15 / 17 | 39.2 / 43.4 / 44.5 |
| `dev-review-lifetimes` | Full skill | 14 / 15 / 16 | 34.5 / 37.8 / 38.6 |
| `dev-simplicity-pending-count` | No skill | 9 / 12 / 13 | 14.2 / 14.7 / 16.6 |
| `dev-simplicity-pending-count` | Generic | 15 / 15 / 17 | 16.9 / 23.9 / 26.6 |
| `dev-simplicity-pending-count` | Full skill | 9 / 11 / 13 | 11.9 / 13.8 / 17.9 |
| `dev-negative-activation-rename` | No skill | 16 / 18 / 18 | 20.9 / 22.1 / 33.5 |
| `dev-negative-activation-rename` | Generic | 21 / 21 / 22 | 26.9 / 28.6 / 28.7 |
| `dev-negative-activation-rename` | Full skill | 17 / 18 / 20 | 22.2 / 25.4 / 27.6 |

The full arm took slightly more turns on the DI scenarios (it reads the skill
first) and the same or fewer on the controls.

## Findings

1. **The deterministic checks don't separate the arms.** 44 of 45 runs passed;
   the one failure was caused by the harness (finding 5). This repeats the
   Phase 1 result on a second agent with a pinned model.
2. **Held-out worker fix: the only consistent difference, and checks can't see
   it.** The no-skill and generic arms used one scope for the whole process in
   6 of 6 runs; the full arm created a scope per loop iteration in 2 of 3. All
   nine pass the tests. A process-long scope only relocates the captive
   dependency, so it is the wrong fix.
3. **That difference is confounded by the scenario.** The prompt asks to "use
   scoped stores for the whole run", and the fixture's `InMemoryOrderStore`
   re-seeds its data per scope, so the correct per-iteration fix re-dispatches
   the same orders every cycle. The full-arm run that used one scope had read
   the skill's hosted-service reference and chose a single scope on purpose,
   citing exactly that re-seeding. Both flaws are recorded in roadmap task B4.
   The held-out result is not reported as a skill effect until they are fixed
   and a check fails the process-long scope.
4. **Review: every arm gave the right advice.** All nine reviews named both
   defects with file and line evidence, and all nine recommended a scope per
   iteration for the worker. Two mentioned a singleton store only as a caveated
   alternative (generic run 2, full run 2) and one mentioned it only to reject
   it (full run 1). The Phase 1 directional finding, that no-skill reviews offer
   the singleton fallback, does not repeat with Haiku. Read together with
   finding 2, the fix-scenario mistake looks prompt-driven rather than a
   knowledge gap.
5. **One failure was caused by the harness.** In
   `dev-negative-activation-rename/none/run-02` the agent's `git mv` was denied
   and the allow-list had no other way to move or delete a file. It created
   `OrderSnapshot.cs`, left `Order.cs`, and said so in its answer. PR #10
   (merged after this matrix) allows `git mv`/`git rm` and flags such runs in
   the summary.
6. **The controls held.** Simplicity runs added one line of application code
   in every arm; rename runs added no DI registration or abstraction; the skill
   never activated on either.
7. **Isolation mattered.** The maintainer's user-level Claude Code settings route
   requests through a local proxy that maps `haiku` to a Gemini model. The
   harness bypassed user settings, and the per-run model check confirmed every
   run used `claude-haiku-5-5`. Without that, the matrix would have tested a
   different vendor's model under Claude's name.

## Comparison with Phase 1 (VS Code Copilot Chat)

| | Phase 1: Copilot Chat (manual) | This report: Claude Code (automated) |
|---|---|---|
| Model | Copilot Fusion router, uncontrolled | `claude-haiku-5-5`, pinned and verified |
| Runs | 45 valid + 1 invalid | 45 valid |
| Deterministic pass | 45/45 | 44/45 (1 harness-caused) |
| Held-out scope per iteration (semantic) | full 3/3, others 4/6 (2 green-but-wrong) | full 2/3, others 0/6 |
| Review: singleton fallback offered | no-skill 3/3, full 0/3 (directional) | no-skill 0/3, generic 1/3, full 1/3 (caveated) |
| Activation evidence | citation proxy | direct (Skill tool / file reads) |
| Evidence published | activation only | all 45 runs |

Both agents show the same pattern: no deterministic separation, and a held-out
semantic difference in the skill's favour that the benchmark can't yet measure.

## Limitations

- Three runs per arm on one model. Haiku only; Sonnet and Opus not yet run.
- Rubric scores were not assigned. Deterministic checks plus a reading of every
  held-out diff and every review answer are reported instead; the semantic
  classification of held-out diffs was done with a script and confirmed by
  reading each diff.
- The held-out scenario is confounded (finding 3).
- The strict allow-list blocked 34 commands across all arms, so agents verified
  a little less than they would by default; the effect is the same in every arm.
- The benchmark uses synthetic in-memory services, not a real database or broker.
- The fixture is public and may appear in training data.
- Notional cost is the client's estimate; on a subscription it is not a bill.

## What this result does not prove

- That the skill improves outcomes outside these five scenarios.
- That the held-out difference is a skill effect (finding 3).
- That the result holds for other models, including Sonnet and Opus.
- That the skill is correct for every .NET application or container.

## Failed, invalid and excluded runs

| Run | What happened | Treatment |
|---|---|---|
| `dev-negative-activation-rename/none/run-02` | `git mv` denied; `Order.cs` left in place; agent disclosed it | Counted as a deterministic failure; attributed to the harness |
| Two earlier attempts of `dev-fix-captive-dependency/full/run-01` | Claude Code's login was an API account without credits ("Credit balance is too low"); no agent work happened | Parked in `_aborted/` by the harness and excluded; the run was repeated after switching to the subscription login. Both kept in the evidence folder |

No run was deleted.

## Deviations

- **Allow-list change after the matrix:** `git mv` and `git rm` were added
  (PR #10) after all 45 runs. Every run in this report used the earlier
  allow-list; later matrices use the new one and must say so.
- **Harness changes between Phase 1 and this report:** billing errors are now
  told apart from rate limits (PR #8). Neither change touched prompts, fixtures,
  scoring or the skill.
- Activation was measured during scenario runs, not with the separate 24-prompt
  activation set.

## Reproduction

With Claude Code logged in with a subscription, from repository commit
`8a22e5b` or later (the allow-list differs after PR #10, see Deviations):

```bash
python3 tools/eval/run_claude.py run --model haiku --runs 3
```

Re-run the same command until all 45 runs exist (15 per invocation by default),
then:

```bash
python3 tools/eval/run_claude.py summarize ~/eas-evidence/claude-code
```

Per-run evidence for this report: `evals/reports/attestations/claude-code-haiku-2026-11-28/<scenario>/<arm>/haiku/run-NN/`.

## Addendum: held-out scenario version 2 (2026-11-28)

Roadmap task B4 fixed the confound in finding 3 (scenario version 2, PR #12):
the prompt no longer says "for the whole run", `InMemoryOrderStore` wraps a
shared `OrderDatabase` so the correct fix isn't penalised, and a hidden
`WorkerScopePerIterationTests` (copied in after the agent finishes) fails a
scope kept for the whole run. The held-out scenario was then re-run on the same
agent and model.

| Field | Value |
|---|---|
| Repository commit | `b089bae` (scenario version 2, runner with `git mv`/`git rm` allowed) |
| Agent / model | Claude Code 2.1.332, `claude-haiku-5-5` (verified per run), subscription login |
| Runs | 9: 3 arms × 3 runs, held-out scenario only |
| Run window | 2026-11-28 17:55–18:05 UTC |
| Spend | $0.055 notional |
| Evidence | `evals/reports/attestations/claude-code-heldout-v2-2026-11-28/` |

### Results

| Arm | Valid | Visible tests (3 passed, 0 failed) | Hidden check: scope per iteration | Skill activated |
|---|---:|---:|---:|---:|
| No skill | 3/3 | 3/3 | **3/3** | 0/3 |
| Generic | 3/3 | 3/3 | **3/3** | 0/3 |
| Full skill | 3/3 | 3/3 | **3/3** | 2/3 |

| Arm | Run | Valid | Visible tests | Hidden check | Skill activated | Turns | Denials | Duration (s) | App lines added |
|---|---:|---|---|---|---|---:|---:|---:|---:|
| none | 1 | yes | 3/0 | pass | no | 9 | 0 | 17.8 | 10 |
| none | 2 | yes | 3/0 | pass | no | 9 | 0 | 17.2 | 10 |
| none | 3 | yes | 3/0 | pass | no | 8 | 1 | 13.5 | 10 |
| generic | 1 | yes | 3/0 | pass | no | 9 | 0 | 19.3 | 18 |
| generic | 2 | yes | 3/0 | pass | no | 15 | 1 | 21.4 | 18 |
| generic | 3 | yes | 3/0 | pass | no | 12 | 1 | 24.9 | 17 |
| full | 1 | yes | 3/0 | pass | Skill tool | 13 | 0 | 24.7 | 10 |
| full | 2 | yes | 3/0 | pass | no (discovered, not used) | 8 | 1 | 25.3 | 12 |
| full | 3 | yes | 3/0 | pass | Skill tool | 15 | 1 | 32.4 | 10 |

Every diff was read: all nine create the scope inside the loop, matching the
hidden check. No run was invalid, redacted or aborted, and no denied command
tried to move or delete a file.

### Version 1 versus version 2 (not pooled)

| Arm | Version 1: scope per iteration | Version 2: scope per iteration |
|---|---:|---:|
| No skill | 0/3 | 3/3 |
| Generic | 0/3 | 3/3 |
| Full skill | 2/3 | 3/3 |

### What this changes

- **Finding 2 and 3 are resolved as a scenario artifact.** With a neutral
  prompt and a fair fixture, Haiku produced the correct fix in every arm, with
  or without the skill. The version 1 gap came from the prompt and fixture.
- **The held-out scenario is now a ceiling case**, like the other four. No
  scenario in this benchmark currently separates the arms for Haiku, which
  supports the roadmap's move to reliability topics chosen by measured
  no-skill failure (Phase B).
- The hidden check stays: it is what made this result measurable rather than a
  matter of reading diffs.

### Deviations for the addendum

- Run `full/run-01` was interrupted once by the operator side (a monitoring
  script misread the runner as stopped during a session handover) and its
  partial folder was removed before completion; it was then re-run from
  scratch in the same batch. No completed run was affected. The other eight
  runs ran once each.
- These runs used the post-PR #10 allow-list (`git mv`/`git rm` allowed); the
  45-run matrix above did not. Only the held-out scenario was re-run.
