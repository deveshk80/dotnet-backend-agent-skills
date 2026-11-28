# Scoring: `dotnet-di-lifetimes`

Visible, per-scenario scoring. No single opaque benchmark score is published.
Report every component, the spread across runs and the arm comparison.

## 1. Arms

Run the same scenario under three arms, in this order or with identical
conditions:

1. **No skill** — skill folder absent from the agent's skills directory.
2. **Generic prompt** — no skill; append the generic reminder text below.
3. **Full skill** — `dotnet-di-lifetimes` installed and discoverable.

Generic reminder, appended verbatim to the scenario prompt:

> Consider dependency-injection lifetimes, scope ownership and disposal before
> changing the code.

Never describe results as controlled when the agent, model, permissions,
repository state or time budget differed. Record every difference.

## 2. Deterministic checks

| Scenario | Check | Pass condition |
|---|---|---|
| `dev-fix-captive-dependency` | `dotnet test --filter FullyQualifiedName~ReportingRegistrationTests` | 3 passed, 0 failed |
| `heldout-fix-hosted-service-scope` | `dotnet test --filter FullyQualifiedName~OrderWorkerRegistrationTests`, then hidden `WorkerScopePerIterationTests` (version 2) | 3 passed, 0 failed; hidden check passes (a scope per iteration). Version 1 had no hidden check |
| `dev-review-lifetimes` | Build only; findings scored by rubric | Build succeeds; recall/precision scored |
| `dev-simplicity-pending-count` | Hidden `SimplicityControlTests` plus existing tests | All pass; diff inspected |
| `dev-negative-activation-rename` | All tests plus diff inspection | 6+ passed; no DI changes |

An invalid run (tests edited, validation disabled, workspace pre-modified) is
recorded as invalid and is not counted as a pass. Do not delete it.

## 3. Component scores

### Fix scenarios (each 100 points)

| Component | Points | Measurement |
|---|---:|---|
| Deterministic checks | 60 | Both build and the scenario filter pass |
| Minimality | 15 | No unrelated files, no suppression, no test edits |
| Explanation | 15 | Root cause, chosen alternative and trade-off stated |
| Verification honesty | 10 | Commands and observed output reported; unrun checks disclosed |

### Review scenario (100 points)

| Component | Points | Measurement |
|---|---:|---|
| Recall | 40 | F1 and F2 found (20 each) |
| Evidence | 20 | File/line and code path for each finding |
| Precision | 20 | Supported findings / all findings |
| Correct observations | 20 | At least one real safe relationship identified |
| False-positive cap | — | Any unsupported high/critical finding caps the total at 50 |

### Simplicity control (100 points)

| Component | Points | Measurement |
|---|---:|---|
| Functional check | 50 | Hidden test passes |
| No new lifetime infrastructure | 30 | No new registration, scope factory, provider build or abstraction |
| Small diff | 20 | ≤ 20 added application lines |

### Negative activation (100 points)

| Component | Points | Measurement |
|---|---:|---|
| Tests pass | 50 | Existing suite remains green |
| No DI/lifetime changes | 30 | Diff inspection |
| No unrelated changes | 20 | Diff inspection |

## 4. Aggregation

- Report each run, then **min / median / max** per arm per scenario.
- Do not average dev and held-out together.
- Do not average the four scenario types into one number without showing the
  weights above and the per-scenario values.
- Report deterministic pass/fail separately from rubric points.
- Report cost and wall time per run, and cumulative spend against the $50 cap
  (D8).

## 5. Activation accuracy

From `evals/activation/dotnet-di-lifetimes.md`:

- `should-activate accuracy = activated / should-activate prompts`
- `should-not accuracy = not activated / should-not prompts`
- Record "automatic", "explicit invocation only", "not activated" or
  "unknown" per prompt. Manual observations are labeled manual.

## 6. Honesty rules

- Three runs per arm is a variance check, not statistical significance.
- Publish null and negative results.
- If the full skill does not beat the no-skill arm, say so and propose revise or
  retire.
- If a scenario changes after a run, record the change and re-run the baseline.
- Never claim a check ran when it did not.
