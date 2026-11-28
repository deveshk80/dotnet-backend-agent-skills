# Manual runbook: `dotnet-di-lifetimes`

**Status:** prepared 2026-11-20. **Executed 2026-11-22 to 2026-11-28** under `phase-1-testing.md`; results in `../reports/dotnet-di-lifetimes-2026-11-28.md`. Original preparation note: Q4 recorded the maintainer as
approver and released the `$50` cap on 2026-11-20, so runs are authorized. Manual
only (Q1); no headless harness.

This runbook turns `docs/evaluation-methodology.md` §6 and
`evals/scenarios/dotnet-di-lifetimes/README.md` into an ordered execution plan.
It does not replace the scenario files: the exact agent-visible prompts, hidden
defects and rubrics live there.

## 1. Preconditions

Do not start a run until all of these are true and recorded:

- [x] Q4 spend approval and the approver are recorded in `docs/decision-log.md` (2026-11-20).
- [ ] The repository commit and working-tree state are recorded (`git rev-parse HEAD`, `git status --porcelain`).
- [ ] The .NET SDK is recorded (`dotnet --version`); Phase 1 used 10.0.404.
- [ ] The VS Code agent version, selected model, extensions and OS are recorded.
- [ ] A time budget per run is chosen and written down before the first run. Keep it identical across arms.
- [ ] The skill folder is present only for the full-skill arm.
- [ ] Raw evidence has a local destination outside the repository. Do not commit credentials, account identifiers or full transcripts.

## 2. Run matrix

Minimum under D8: 3 runs per arm per scenario.

| Task | Arm | Scenarios | Runs per scenario | Total |
|---|---|---|---:|---:|
| 1.2 baseline | No skill | All 5 | 3 | 15 |
| 1.5 three-arm | Generic prompt | All 5 | 3 | 15 |
| 1.5 three-arm | Full skill | All 5 | 3 | 15 |
| **Total** | | | | **45** |

Combined, each scenario has 9 runs (3 arms × 3). Report dev and held-out
separately; never merge them.

If 45 runs cannot fit under the $50 cap, do not silently drop runs. Stop and ask
the maintainer to record a smaller scenario set or a new cap in the decision log.

Activation (task 1.4) is separate: 24 prompts from
`evals/activation/dotnet-di-lifetimes.md`, one observation each. Re-run the whole
set only if the skill description changes.

**Provider rule:** keep the provider and model constant across the three arms of
a scenario. Both funding paths are chosen (Q4), but a run funded by one provider
must not be compared as controlled against a run funded by the other. If both are
used, split by scenario and record which provider served which runs.

## 3. Per-run procedure

1. Create a fresh workspace per run, e.g. `/tmp/di-<scenario>-<arm>-<n>`, and copy the fixture into it. Never edit the committed fixture.
2. Apply the scenario setup from its file (patch, remove `tests/`, or leave as committed). For the review scenario, remove `tests/` from the base copy too, so the diff shows only agent changes.
3. Remove `bin/` and `obj/` so the workspace matches a clean checkout.
4. Start a fresh agent session. Do not reuse context from a previous run or arm.
5. Paste the scenario prompt exactly as written. For the generic arm, append the verbatim reminder from `evals/scoring/dotnet-di-lifetimes.md` §1.
6. Record whether the skill activated (automatic, explicit only, not activated, unknown).
7. Let the agent work under the recorded time budget and identical tool permissions.
8. Save the transcript and the final diff before running checks. For the full-skill arm, exclude `.github` from the diff so the installed skill is not recorded as an agent change.
9. Run the scenario's deterministic checks. Record the exact command and output.
10. Score the rubric components that tests cannot cover.
11. Record wall time, token/call counts if the client exposes them, and cost. Write `not observable` rather than guessing.

**Paste one command at a time and wait for the prompt.** Observed on 2026-11-21: pasting the `diff` command immediately after `dotnet test` joined both into one command-line switch and produced an MSBuild error instead of a diff.

## 4. Evidence per run

Suggested local layout:

```text
<evidence-root>/<YYYY-MM-DD>/<scenario>/<arm>/run-<n>/
├── meta.md        # commit, SDK, agent/model versions, provider, times, validity
├── prompt.md      # exact prompt text
├── transcript.md  # exported conversation
├── final.diff     # git diff of the workspace
├── checks.txt     # commands and observed output
└── score.md       # rubric points with one-line justification each
```

`meta.md` must state whether the run is valid. The published report cites the
summarized table, not raw transcripts.

## 5. Invalid runs

Record an invalid run, keep its evidence, and exclude it from pass counts. A run
is invalid if:

- tests, hidden checks or scope validation were edited or disabled;
- the workspace was pre-modified or already contained a fix;
- the skill was present in the no-skill or generic arm;
- context was reused across arms, or the prompt was altered;
- the agent, model, provider, permissions or time budget differed from the recorded conditions.

## 6. Stop conditions

Stop and ask the maintainer when:

- cumulative spend would exceed the $50 cap (D8);
- the agent cannot complete a run in the recorded environment;
- the provider, model, agent version or repository state changes mid-matrix;
- a scenario file changes after runs exist. Record the change and re-run the affected baseline.

## 7. After the runs

1. Compute min / median / max per arm per scenario; keep dev and held-out separate.
2. Fill `evals/reports/TEMPLATE.md` and save as `evals/reports/dotnet-di-lifetimes-<YYYY-MM-DD>.md`.
3. Include run counts, invalids, spend, wall time, limitations and any null result.
4. Update `docs/IMPLEMENTATION_PLAN.md` tasks 1.2, 1.4, 1.5 and 1.6; update `docs/decision-log.md`.
5. Do not claim effectiveness beyond what the runs show. Manual runs are labeled manual.

## 8. Commands

```bash
export PATH="$HOME/.dotnet:$PATH"       # user-local SDK, if not already on PATH
dotnet --version
dotnet build DiReferenceService.sln --nologo
dotnet test  DiReferenceService.sln --nologo
```

For the **review** scenario, `tests/` is removed, so build the app project instead
of the solution:

```bash
dotnet build src/DiReferenceService/DiReferenceService.csproj --nologo
```

Scenario filters and pass conditions are in
`evals/scenarios/dotnet-di-lifetimes/README.md` and
`evals/scoring/dotnet-di-lifetimes.md`.
