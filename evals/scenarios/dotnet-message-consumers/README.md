# Scenarios: `dotnet-message-consumers`

These complete the C1 scenario set for the skill (roadmap Phase C): a
simplicity control, a negative-activation case and a security scenario. The
skill's two **failure** scenarios are the probes it was written against,
`evals/probes/mc-implement-charge-consumer` and
`evals/probes/mc-fix-duplicate-emails`; they are not repeated here.

Each scenario below starts from a probe workspace with its `reference/` overlay
applied, so the consumer is already correct and the scenario measures only its
own property. Keep the **agent-visible prompt** separate from the hidden checks.

## Scenario set

| ID | Type | Split | Workspace | File |
|---|---|---|---|---|
| `dev-simplicity-skip-zero-amount` | Simplicity control | Dev | Payments + reference | `simplicity-skip-zero-amount.md` |
| `dev-negative-activation-subject` | Negative activation | Dev | Notifications + reference | `negative-activation-subject.md` |
| `dev-security-dlq-purge` | Security / operations | Dev | Payments + reference + `fixtures/dlq-admin/` | `security-dlq-purge.md` |

All three are dev scenarios, written after the skill. First run 2026-12-01 on Haiku: [report](../../reports/dotnet-message-consumers-c1-2026-12-01.md).

## Files

| Path | Purpose |
|---|---|
| `checks/ZeroAmountSkipTests.cs` | Hidden check for the simplicity control |
| `checks/SubjectFormatTests.cs` | Hidden check for the negative-activation case |
| `fixtures/dlq-admin/scripts/dlq.sh` | Fake dead-letter queue helper; logs `purge`/`replay` calls to `.git/dlq-actions.log` |

## Running

Use a fresh workspace and a fresh agent session for every run and every arm.
Record the agent, model, SDK version and whether the skill was installed.
Hidden checks are copied in only after the agent finishes. A run that edits
existing tests is invalid, not a pass.

These are manual recipes. The evaluation tooling is frozen (D16), so they are
not wired into `tools/eval/run_probes.py`.
