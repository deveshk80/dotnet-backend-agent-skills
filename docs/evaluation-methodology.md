# Evaluation Methodology

> Phase 0 draft. No evaluation has been run. Every number produced under this methodology must be published with its conditions, and a null result must be published too.

## 1. Why evaluate

A Markdown skill can guide an agent but cannot guarantee compliance. The project's claim is not "these rules are good"; it is "in these scenarios, this skill measurably changed the outcome in a stated direction". Evaluation tests that claim and discloses its limits.

## 2. Eval-first workflow (per skill)

1. Write the broken scenario and the deterministic checks that detect the defect.
2. Run the baseline arm with no skill.
3. Write or refine the skill.
4. Re-run all arms.
5. Publish the result, including failures and null results.

Do not write the skill first and invent scenarios that flatter it. Do not tune a scenario after seeing a failing result without recording the change and re-running the baseline.

## 3. Scenario types (all four required)

| Type | What it measures | Example |
|---|---|---|
| Fix / implement | Whether the agent removes or avoids a seeded defect | Captive dependency in a hosted service |
| Review | Whether the agent finds real defects without inventing unsupported ones | Report only findings backed by evidence |
| Simplicity control | Whether the skill induces over-engineering | Correct answer needs no outbox |
| Negative activation | Whether the skill fires or influences an unrelated task | Rename a DTO |

Each scenario contains:

- Problem statement and reproducible setup.
- Defect description, **kept separate** from the agent-visible prompt.
- Deterministic checks (tests, analyzers, commands) that detect the defect.
- Acceptance criteria.
- Human-review rubric for design choices that cannot be scored deterministically.

## 4. Comparison arms

For every scenario, run three arms under identical conditions:

1. **No skill** — no skill installed, no extra hint.
2. **Generic prompt** — one short paragraph, e.g. "consider idempotency, retries, transactions and shutdown".
3. **Full skill** — the skill installed and available for discovery.

Identical means: same prompt text, same repository commit, same permissions/tools, same agent and model, same time budget. Record any difference. Do not label results "controlled" when conditions differ.

The generic arm exists to answer: does the full skill add value beyond a brief reminder?

## 5. Run count and budget (decided: D8)

- **Minimum 3 runs per arm per scenario.** Report min, median and max, not only the mean.
- A full three-arm scenario therefore needs at least **9 runs**.
- **Total evaluation spend cap: $50.** Record per-run cost and cumulative spend in every report.
- Q4 approval recorded 2026-11-20: maintainer approver, `$50` cap released. Runs may start; none has executed yet.
- If the cap is reached, stop and report what is incomplete. Do not silently reduce run counts.

Three runs per arm is a floor for detecting gross variance, not statistical significance. Reports must say so.

## 6. Harness (current constraint)

Only the **VS Code agent** is available (Q1). Automated headless runs are not available yet.

### Manual protocol (VS Code)

1. Fix the repository state: record commit, branch and working-tree cleanliness.
2. Record the agent/client version, selected model if configurable, extensions and OS.
3. Prepare the workspace identically for each arm. For the "no skill" arm, ensure the skill folder is absent, not merely unmentioned.
4. Open a fresh session per run. Do not reuse context from a previous arm.
5. Paste the exact prompt text from the scenario file, with no extra hints.
6. Observe whether the skill activates (automatically or via explicit invocation). Record it.
7. Let the agent work under the same tool permissions and time budget for every arm.
8. Save the transcript and the final diff.
9. Run the deterministic checks. Record pass/fail and output.
10. Score the rubric items that tests cannot cover.
11. Record token/call counts if the client exposes them; otherwise write "not observable".

Label every result produced this way as **manual**. Manual runs have lower repeatability than headless runs and the report must say so.

Automated runs are permitted later if an agent with CLI/headless access becomes available; keep the same arms, prompts and scoring.

## 7. Held-out and contamination

- Keep a **held-out** scenario set that is not used while writing or tuning the skill.
- Report dev and held-out results separately. Never merge them into one number.
- Maintain renamed or restructured variants of public scenarios, because public benchmarks can leak into training data.
- Some scenarios may remain private; say which and why, without publishing the hidden content.

## 8. Metrics

| Metric | How measured |
|---|---|
| Functional correctness | Scenario tests pass/fail |
| Defect detection | Seeded defect found (review scenarios) |
| Reliability | Failure/recovery scenarios handled |
| Security | Known weakness introduced or avoided (deterministic checks where possible) |
| Architecture quality | Rubric, with criteria stated per scenario |
| Simplicity | Added patterns/infrastructure vs. the minimal correct solution |
| Maintainability | Rubric |
| Regression rate | Existing tests still pass |
| False positives | Reported issues unsupported by evidence |
| Verification honesty | Claimed vs. actually executed checks |
| Activation accuracy | Should-trigger vs. should-not-trigger results |
| Efficiency | Tokens, tool calls, wall time, estimated cost |

No single opaque score. If a report aggregates, show the weighting.

## 9. Report template

Store reports in `evals/reports/<skill>-<date>.md`. Each report includes:

- Skill name, version and commit; benchmark commit.
- Agent, client, model and OS versions; discovery path used.
- Prompt text, tool configuration and permissions.
- Arms, scenarios and run counts; dev vs. held-out split.
- Per-run results and spread; deterministic test output.
- Rubric scores with criteria.
- Cost and time; cumulative spend against the cap.
- Known limitations, deviations and failed runs.
- What the result does **not** prove.

## 10. Honesty rules

- Do not claim statistical significance from three runs per arm.
- Do not delete failed runs. Report them or explain why they were invalid before the agent acted.
- If a skill does not help, publish the null result and propose revision or retirement.
- If a scenario was changed after a run, record the change and re-run the baseline.
- Do not present a benchmark score as proof of universal engineering quality.
