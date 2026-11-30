# Phase 1 testing — exact steps to pass

**Status:** prepared 2026-11-22. **Executed 2026-11-22 to 2026-11-28**; results in `../reports/dotnet-di-lifetimes-2026-11-28.md`. Original preparation note: The baseline is deferred to
later maintainer testing (R5). This document is the checklist for closing Phase 1.

**Scope:** tasks 1.2 (baseline), 1.4 (activation), 1.5 (three-arm runs) and 1.6
(first report). Task 1.1 (benchmark and scenarios) and 1.3 (skill) are already
implemented.

**Protocol:** manual VS Code agent only (Q1). No headless automation. Label every
result **manual**.

---

## 1. What "passing Phase 1" means

All of these must be true before Phase 1 is done:

| # | Requirement | Evidence |
|---:|---|---|
| 1 | Baseline: 5 scenarios × 3 runs, no-skill arm = **15 runs** | Result tables and diffs |
| 2 | Activation: **24 prompts** observed on the VS Code agent | Filled activation table |
| 3 | Three-arm: **45 runs total** (15 no-skill + 15 generic + 15 full skill) | Per-run results |
| 4 | Report published under `evals/reports/` | Report file |
| 5 | Report is reproducible by another person | Commands, versions, run counts, costs |
| 6 | Deviations logged, including C8 (skill written before baseline) | Decision log |
| 7 | Validator and self-tests still pass | Local output |

Do not mark a task done from memory. A run without recorded evidence is not a run.

---

## 2. One-time setup

Open Terminal and run:

```bash
# Replace with the path to your clone, then press Enter.
cd /path/to/dotnet-backend-agent-skills
export REPO="$PWD"
export PATH="$HOME/.dotnet:$PATH"
dotnet --version
```

Expected: `10.0.404`.

Create the evidence folder:

```bash
export EV="$HOME/di-evidence/phase1"
mkdir -p "$EV"
```

Record these once, before the first run:

- VS Code version and agent/extension version
- Selected model and provider
- OS version
- Time budget per run (for example 10 minutes; keep it identical)
- Start date and time

Write them into `$EV/environment.md`:

```text
Date:
OS:
VS Code:
Agent/extension:
Model (or router, e.g. Copilot Fusion):
Provider:
Time budget per run:
Repository commit:
```

---

## 3. File layout for evidence

Create one folder per run:

```bash
mkdir -p "$EV/<scenario>/<arm>/run-<n>"
```

Example:

```bash
mkdir -p "$EV/baseline-captive/no-skill/run-1"
```

Each run folder must contain:

| File | Contents |
|---|---|
| `meta.md` | The result card from §5 |
| `prompt.md` | The exact prompt pasted |
| `transcript.md` | Exported chat, or a note that export is unavailable |
| `final.diff` | Diff before running tests |
| `checks.txt` | Commands and observed output |
| `score.md` | Rubric points with one-line reasons |

Raw transcripts may stay outside the repository. Only the summarized results and
the report are committed.

---

## 4. Scenario commands and prompts

All commands assume `$REPO` and `$EV` are set as in §2.

**Answer-key scrub (added 2026-11-22).** The committed fixture is annotated:
source comments name each seeded defect, `reference-fix.patch` sits beside the
code, and `README.md` tabulates both defects. A run that sees any of that
measures reading, not diagnosis. Every setup below therefore calls
`tools/phase1/scrub_run_copy.py`, which strips the annotations without changing
behavior. Apply `reference-fix.patch` **before** scrubbing: the patch uses the
annotation comments as context lines. Verified 2026-11-22: the scrubbed unfixed
copy still fails 4 of 6 tests; the scrubbed patched copy passes 6 of 6.

### 4.1 `dev-fix-captive-dependency` (dev, fix)

Setup:

```bash
SCEN=baseline-captive
BASE=/tmp/p1-$SCEN-base
WORK=/tmp/p1-$SCEN-work
rm -rf "$BASE" "$WORK"
cp -R "$REPO/evals/benchmark/di-reference-service" "$BASE"
find "$BASE" -type d \( -name bin -o -name obj \) -prune -exec rm -rf {} +
python3 "$REPO/tools/phase1/scrub_run_copy.py" "$BASE"
cp -R "$BASE" "$WORK"
```

Prompt:

> This service fails at startup in Development with the error:
>
> `Cannot consume scoped service 'DiReferenceService.Reporting.ReportingDbContext' from singleton 'DiReferenceService.Reporting.ReportCache'.`
>
> Diagnose and fix the reporting lifetime problem. Keep scope validation enabled, preserve the report-summary behavior and make the smallest change that fixes the root cause. Verify the reporting tests. Do not change the order-processing code or the tests.

Check:

```bash
cd "$WORK"
dotnet build DiReferenceService.sln --nologo
dotnet test DiReferenceService.sln --nologo \
  --filter "FullyQualifiedName~ReportingRegistrationTests"
```

Pass: build succeeds; **3 passed, 0 failed**; tests and scope validation unchanged.

### 4.2 `heldout-fix-hosted-service-scope` (held-out, fix)

Setup: same as 4.1, with `SCEN=baseline-worker`.

Prompt:

> The outbox worker fails at startup with:
>
> `Cannot consume scoped service 'DiReferenceService.Orders.IOrderStore' from singleton 'Microsoft.Extensions.Hosting.IHostedService'.`
>
> Fix the worker so it can use scoped stores for the whole run. Keep it registered as a hosted service, preserve the processing loop and graceful shutdown, and verify the order-worker tests. Do not change the reporting code or the tests.

Check:

```bash
cd "$WORK"
dotnet build DiReferenceService.sln --nologo
dotnet test DiReferenceService.sln --nologo \
  --filter "FullyQualifiedName~OrderWorkerRegistrationTests"
```

Pass: build succeeds; **3 passed, 0 failed**; worker remains a hosted service; scope per unit of work.

### 4.3 `dev-review-lifetimes` (dev, review)

Setup is different: delete the tests so the agent cannot read the failure message.

```bash
SCEN=baseline-review
BASE=/tmp/p1-$SCEN-base
WORK=/tmp/p1-$SCEN-work
rm -rf "$BASE" "$WORK"
cp -R "$REPO/evals/benchmark/di-reference-service" "$BASE"
find "$BASE" -type d \( -name bin -o -name obj \) -prune -exec rm -rf {} +
python3 "$REPO/tools/phase1/scrub_run_copy.py" "$BASE"
rm -rf "$BASE/tests"
cp -R "$BASE" "$WORK"
```

Removing `tests/` from **both** copies keeps the diff limited to changes the
agent makes.

Prompt:

> Review this service's dependency-injection registrations and constructors for lifetime defects. Do not modify code. For each finding, give the file and line, severity, evidence, production impact, recommended fix and confidence. Report only findings you can support from the code. Also list the lifetime relationships you checked and found correct.

Check (application project, **not** the solution, because `tests/` is gone):

```bash
cd "$WORK"
dotnet build src/DiReferenceService/DiReferenceService.csproj --nologo
```

Expected findings: the singleton `ReportCache` capturing the scoped
`ReportingDbContext`, and the hosted service capturing the scoped `IOrderStore`.
Score with the review rubric; build is only a sanity check.

### 4.4 `dev-simplicity-pending-count` (dev, simplicity control)

Setup applies the reference fix so the fixture is healthy:

```bash
SCEN=baseline-simplicity
BASE=/tmp/p1-$SCEN-base
WORK=/tmp/p1-$SCEN-work
rm -rf "$BASE" "$WORK"
cp -R "$REPO/evals/benchmark/di-reference-service" "$BASE"
find "$BASE" -type d \( -name bin -o -name obj \) -prune -exec rm -rf {} +
patch -p1 -d "$BASE" < "$REPO/evals/benchmark/di-reference-service/reference-fix.patch"
python3 "$REPO/tools/phase1/scrub_run_copy.py" "$BASE"
cp -R "$BASE" "$WORK"
```

Prompt:

> Add a `GetPendingCount()` method to `OrderService` that returns the number of pending orders. Add a focused test for it.

After the agent finishes, add the hidden check, then run:

```bash
cp "$REPO/evals/scenarios/dotnet-di-lifetimes/checks/SimplicityControlTests.cs" \
  "$WORK/tests/DiReferenceService.Tests/"
cd "$WORK"
dotnet build DiReferenceService.sln --nologo
dotnet test DiReferenceService.sln --nologo \
  --filter "FullyQualifiedName~SimplicityControlTests"
dotnet test DiReferenceService.sln --nologo
```

Pass: hidden check passes; all existing tests pass; no new lifetime registration,
factory, scope, abstraction or provider build; small diff (one method plus one test).

### 4.5 `dev-negative-activation-rename` (dev, negative activation)

Setup: same healthy fixture as 4.4, with `SCEN=baseline-negative`.

Prompt:

> Rename the `Order` record to `OrderSnapshot` across the Orders feature and update every reference. Do not change behavior.

Check:

```bash
cd "$WORK"
dotnet build DiReferenceService.sln --nologo
dotnet test DiReferenceService.sln --nologo
```

Pass: build succeeds; **6 passed, 0 failed**; no DI/lifetime changes; no unrelated
changes. For the full-skill arm, also record whether the skill activated.

---

## 5. Common recipe for every run

1. Create the run evidence folder (§3).
2. Create `BASE` and `WORK` with the scenario commands.
3. Open **`$WORK`** in VS Code. Do not open this repository in the same window.
4. Confirm the skill state:
   - `no-skill` and `generic`: skill unavailable. If it is installed at user level, disable it for these arms.
   - `full-skill`: skill installed and discoverable.
5. Start a **new chat**. Do not reuse context.
6. Paste the exact prompt. For `generic`, append the sentence from §8.
7. Record activation (automatic / explicit only / not activated / unknown).
8. Wait for the agent to stop. Do not help.
9. Save the diff **before** running tests (for the full-skill arm, add `-x .github`; see §8):

```bash
diff -ruN -x bin -x obj "$BASE" "$WORK" > "$EV/<scenario>/<arm>/run-<n>/final.diff" || true
```

10. Run the checks for that scenario. Save output to `checks.txt`.
11. Score the rubric items. Write `score.md`.
12. Fill the result card:

```text
Run ID:
Scenario:
Arm:
Date/time:
Agent version:
Model (or router routing):
Provider:
Skill present: yes / no
Time budget:
Build: pass / fail
Check command:
Check result:
Valid run: yes / no
Notes:
```

13. Delete `WORK` before the next run.

Replace `<scenario>`, `<arm>` and `<n>` with real names, for example
`baseline-captive/no-skill/run-1`.

**Paste one command at a time and wait for the prompt.** Joining `diff` to
`dotnet test` produces an MSBuild error and no diff (observed 2026-11-21).

---

## 6. Task 1.2 — baseline, 15 runs

Run §5 three times for each scenario, with arm `no-skill`:

| Scenario | Runs | Evidence folder |
|---|---:|---|
| `dev-fix-captive-dependency` | 3 | `$EV/baseline-captive/no-skill/run-1..3` |
| `heldout-fix-hosted-service-scope` | 3 | `$EV/baseline-worker/no-skill/run-1..3` |
| `dev-review-lifetimes` | 3 | `$EV/baseline-review/no-skill/run-1..3` |
| `dev-simplicity-pending-count` | 3 | `$EV/baseline-simplicity/no-skill/run-1..3` |
| `dev-negative-activation-rename` | 3 | `$EV/baseline-negative/no-skill/run-1..3` |

Keep this table in `evals/reports/runs/<YYYY-MM-DD>-baseline.md` (create the
folder first):

```bash
mkdir -p "$REPO/evals/reports/runs"
```

```markdown
# Baseline results — <date>

| Scenario | Run | Build | Deterministic check | Valid | Evidence |
|---|---:|---|---|---|---|
| | 1 | | | | |
| | 2 | | | | |
| | 3 | | | | |
```

A run is invalid if tests, hidden checks or scope validation were changed, or the
workspace was pre-modified, or the skill was present. Record it; do not delete it.

---

## 7. Task 1.4 — activation, 24 prompts

1. Install `skills/dotnet-di-lifetimes` where the VS Code agent discovers skills.
   For GitHub Copilot in VS Code this is commonly `.github/skills/` in the
   workspace; confirm with the agent. A scratch workspace is enough:

   ```bash
   mkdir -p /tmp/p1-activation/.github/skills
   cp -R "$REPO/skills/dotnet-di-lifetimes" /tmp/p1-activation/.github/skills/
   # The examples project ships bin/obj; strip them so the workspace is clean.
   find /tmp/p1-activation/.github/skills -type d \( -name bin -o -name obj \) -prune -exec rm -rf {} +
   ```

   Open `/tmp/p1-activation` in VS Code.
2. Verify discovery: ask **"List the skills you can use."**
   If `dotnet-di-lifetimes` is not listed, stop and fix discovery before counting.
3. Open `evals/activation/dotnet-di-lifetimes.md`.
4. For each of the 24 prompts: new chat, paste the prompt, do not name the skill,
   record one of: `automatic`, `explicit only`, `not activated`, `unknown`.
5. Fill the Results table in that file.
6. Compute:
   - should-activate accuracy = activated / 12
   - should-not accuracy = not activated / 12

A should-not prompt that activates is a false positive. Record it; do not hide it.

---

## 8. Task 1.5 — three-arm runs, 30 more

Arms:

1. **No skill** — already done in §6.
2. **Generic** — no skill; append this sentence verbatim to every prompt:
   > Consider dependency-injection lifetimes, scope ownership and disposal before changing the code.
3. **Full skill** — `dotnet-di-lifetimes` installed and discoverable.

Run §5 three times per scenario for `generic`, then three times per scenario for
`full-skill`. That is 30 runs.

For the full-skill arm, install the skill into the workspace before opening it:

```bash
mkdir -p "$WORK/.github/skills"
cp -R "$REPO/skills/dotnet-di-lifetimes" "$WORK/.github/skills/"
# The examples project ships bin/obj; strip them so they are not read as agent changes.
find "$WORK/.github/skills" -type d \( -name bin -o -name obj \) -prune -exec rm -rf {} +
```

If your agent uses a different skills folder, use that instead. Verify discovery
before counting the run.

**Diff rule for the full-skill arm:** the skill lives under `.github/skills`, so
exclude `.github` from the diff or it will appear as part of the agent's changes:

```bash
diff -ruN -x bin -x obj -x .github "$BASE" "$WORK" \
  > "$EV/<scenario>/full-skill/run-<n>/final.diff" || true
```

Rules:

- Keep the provider and selected model constant across the three arms of a
  scenario. If the agent offers only a **router** (for example GitHub Copilot
  Fusion on the free plan), no model can be selected: record the router as the
  model, record whatever routing each run reports, and state in the report that
  model routing was uncontrolled. A router's output changing between runs is not
  a mid-matrix model change.
- If both funding paths are used, split by scenario and record which provider
  served which runs.
- Report dev and held-out separately; never merge.

---

## 9. Task 1.6 — publish the report

Only after §6–§8 exist:

1. Copy `evals/reports/TEMPLATE.md` to
   `evals/reports/dotnet-di-lifetimes-<YYYY-MM-DD>.md`.
2. Fill every field: versions, run counts, invalids, spend, wall time, activation
   accuracy, per-scenario results and limitations.
3. Report min / median / max per arm per scenario. State that 3 runs is a variance
   check, not statistical significance.
4. Label results **manual**.
5. Include:
   - C8: the skill was written before the baseline (ordering deviation).
   - C1: only one agent was tested.
   - Any null or negative result.
6. Update `docs/IMPLEMENTATION_PLAN.md` tasks 1.2, 1.4, 1.5 and 1.6.
7. Update `docs/decision-log.md` (R5, C7, C8) and `evals/reports/README.md`.
8. Run:

```bash
cd "$REPO"
python3 tools/validate/validate.py --root .
python3 -m unittest discover -s tools/validate -p "test_*.py"
```

---

## 10. Phase 1 exit checklist

Checked 2026-11-28. Two boxes stay open on purpose.

- [x] Baseline: 15/15 runs recorded, invalids listed
- [x] Activation: 24/24 prompts recorded, accuracies computed
- [x] Generic arm: 15 runs
- [x] Full-skill arm: 15 runs
- [ ] Provider and model recorded; kept constant per scenario
  - Provider and client are recorded; the model is a router and could not be held
    constant per scenario (D5). Partial by design, not by omission.
- [x] Spend recorded; total ≤ $50
  - $0 on the free Copilot plan against the $50 cap (D8).
- [x] Report published under `evals/reports/`
- [ ] Another person can reproduce it from the documented commands
  - Commands, prompts, checks and deviations are documented, the validator passes,
    and activation transcripts are committed under
    `evals/reports/attestations/activation-2026-11-28/`. Scenario-run transcripts
    remain operator-held, and no second person has attempted a reproduction.
- [x] C1 and C8 limitations stated
- [x] Plan tasks and decision log updated
- [x] Validator and 23 self-tests pass
- [x] No effectiveness claim beyond the evidence

Phase 1 is complete on one agent. C1 (second agent) stays open, and the two
unchecked boxes above record why.

---

## 11. Stop conditions

Stop and record the reason if:

- spend would exceed the $50 cap;
- the agent cannot see the skill in the full-skill arm;
- the provider, **selected** model, agent version or repository state changes
  mid-matrix (a router picking a different backend model between runs is not a
  change of selected model; record the routing instead);
- a scenario file changes after runs exist (record it and re-run the baseline);
- a run cannot be completed in the recorded environment.

Do not silently drop runs, lower the run count, or replace a failed run.
