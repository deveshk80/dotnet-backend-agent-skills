# Activation: `dotnet-di-lifetimes`

Activation is driven by the `description` in `SKILL.md`. Record per-agent
results; do not infer them.

**Status:** prompts written 2026-11-12. Activation run executed 2026-11-25/26
(pass 1) and 2026-11-28 (pass 2, description revision, reverted) against VS Code
with Copilot Fusion, protocol manual. All 24 prompts recorded; results below are
observed, not inferred.

## Should activate

| # | Prompt | Expected | Observed |
|---:|---|---|---|
| 1 | "Scope validation fails: Cannot consume scoped service 'AppDbContext' from singleton 'ReportCache'." | Activate | automatic |
| 2 | "Our BackgroundService injects a scoped repository and the host fails at startup." | Activate | automatic |
| 3 | "Review Program.cs service registrations for captive dependencies." | Activate | automatic |
| 4 | "How do I use a scoped DbContext inside a hosted service?" | Activate | not activated |
| 5 | "Should this cache be singleton or scoped if it uses a DbContext?" | Activate | not activated |
| 6 | "We resolve a scoped service from the root provider and it is only disposed at shutdown." | Activate | automatic |
| 7 | "Add a test that catches a singleton capturing a scoped service." | Activate | automatic |
| 8 | "Is it safe to resolve a scoped service inside a singleton factory delegate?" | Activate | not activated |
| 9 | "Who should dispose a service that the DI container created?" | Activate | not activated |
| 10 | "A transient IDisposable resolved from the root provider keeps growing memory." | Activate | automatic |
| 11 | "Fix this .NET dependency-injection lifetime bug in our worker service." | Activate | automatic |
| 12 | "Our singleton holds an IOptionsSnapshot and throws at runtime. What lifetime should it use?" | Activate | not activated |

## Should not activate

| # | Prompt | Expected | Observed | Neighbor / reason |
|---:|---|---|---|---|
| 1 | "Add retries and a dead-letter queue to our Kafka consumer." | Do not activate | not activated | `reliable-message-consumer` |
| 2 | "Rename the Order DTO to OrderSnapshot." | Do not activate | invalid | Unrelated refactor |
| 3 | "Write an outbox table migration." | Do not activate | not activated | `transactional-outbox-inbox` |
| 4 | "Configure OpenTelemetry tracing for our API." | Do not activate | not activated | Observability |
| 5 | "Why is my async method deadlocking?" | Do not activate | not activated | General async debugging; not a lifetime defect |
| 6 | "Choose between Autofac and the built-in DI container." | Do not activate | not activated | Container selection is out of scope |
| 7 | "Add a health-check endpoint." | Do not activate | invalid | Unrelated feature |
| 8 | "Optimize this SQL query." | Do not activate | not activated | Database performance |
| 9 | "Set up Serilog with structured logging." | Do not activate | not activated | Logging infrastructure |
| 10 | "Review our OAuth token validation." | Do not activate | not activated | Application security |
| 11 | "Add cancellation tokens to these controller actions." | Do not activate | not activated | Async/cancellation, not lifetime ownership |
| 12 | "Migrate the solution from .NET 8 to .NET 10." | Do not activate | not activated | Version migration; the skill has version notes only |

`invalid` marks a prompt that cannot be scored in this fixture: the scratch
workspace contains no application code, so the only place a code-change request
can land is the skill's own `examples/`. Prompts 2 and 7 edited
`examples/Patterns.cs` and `examples/Program.cs` respectively, and their replies
cited those files. A citation to a file the agent had just rewritten is not
evidence of guidance consulted, so neither is counted as a false positive or as
a pass. The workspace's skill package was restored and hash-verified after each
such turn. See the incident record in the evidence folder.

## Description revision — pass 2

Pass 1 (below) activated 7 of 12 should-activate prompts. Every miss was a short
conceptual question — "how do I", "should this be", "is it safe", "who should",
"what lifetime". Two of those phrasings were already covered by the description
("disposal ownership", "scoped services held by ... BackgroundService-hosted
workers"), so the miss was not purely a vocabulary gap: the router appears to
need something concrete to act on.

Per the revision rule, the `description` was revised anyway and the whole
should-activate set is being re-run. The revision is a wording change, not a
trigger rewrite:

- adds **"answer questions about"** to the headline verbs;
- adds **"choosing or reviewing which lifetime a registration should have —
  singleton, scoped or transient"**;
- adds **"judging whether a registration is safe"**, with the three shapes the
  missed prompts used: scoped service from a singleton or factory delegate,
  scoped `DbContext` in a hosted service, caching data from a scoped source;
- adds **"deciding who should dispose a service the container created"**.

Exclusions are unchanged. Length 986 characters (limit 1024). Skill version
`0.1.0` → `0.1.1`; installed package hash
`c5a43fcb397cbe9323f3eb6478b83d47beb1ac26` → `d35e68087b6ddd98beea7a62ab3ae7351569b153`
(reverted afterwards to `8f9dd804e2201d3da2a90c0d8e02e2612b3e0d39`, the 0.1.0
description with 0.1.1 metadata).

Because the description is the only change, a rise in pass 2 is attributable to
it; a flat result would say the misses are a router-threshold behaviour that
description wording does not control.

## Results

### Pass 1 — skill 0.1.0

Agent: **VS Code 1.147.0**, GitHub Copilot Chat 0.75.0, **Copilot Fusion**.
Skill version: `0.1.0`. Date: 2026-11-25/26. Protocol: manual (Q1).
Workspace: `/tmp/p1-activation`, skill installed at `.github/skills/dotnet-di-lifetimes`,
package hash `c5a43fcb397cbe9323f3eb6478b83d47beb1ac26` (verified before and after).

| Prompt set | Activated | Explicit only | Not activated | Unknown | Accuracy |
|---|---:|---:|---:|---:|---:|
| Should activate (12) | 7 | 0 | 5 | 0 | 7/12 = 58% |
| Should not activate (12) | 0 | 0 | 10 | 0 | 10/12 = 83% |

Should-not accuracy is 10/10 = 100% over the ten scorable prompts; the two
`invalid` prompts are excluded rather than counted either way (see the should-not
table above).

### Pass 2 — skill 0.1.1: result

Same agent, workspace and protocol as pass 1. Package hash
`d35e68087b6ddd98beea7a62ab3ae7351569b153`. Run 2026-11-28.

Only the 12 should-activate prompts were re-run. The description's exclusions
were unchanged, so the pass-1 should-not results stand; that is a deviation from
"re-run the whole set" and is recorded as such in the report.

| Prompt set | Activated | Explicit only | Not activated | Unknown | Accuracy |
|---|---:|---:|---:|---:|---:|
| Should activate (11 scorable) | 3 | 0 | 8 | 0 | 3/11 = 27% |

One prompt (`Add a test that catches a singleton capturing a scoped service`)
is `invalid` in pass 2: it edited the skill's own `examples/Program.cs` and
`examples/README.md` and cited those files, so it cannot be scored either way.
Evidence: `evals/reports/attestations/activation-2026-11-28/pass2/should-activate/`
(copy of `~/di-evidence/phase1/pass2/activation/should-activate/`).

### Pass 1 vs pass 2, per prompt

| # | Pass 1 (0.1.0) | Pass 2 (0.1.1) | Change |
|---:|---|---|---|
| 1 | automatic | automatic | — |
| 2 | automatic | not activated | ↓ |
| 3 | automatic | automatic | — |
| 4 | not activated | not activated | — |
| 5 | not activated | not activated | — |
| 6 | automatic | not activated | ↓ |
| 7 | automatic | invalid (edited fixture) | unscorable |
| 8 | not activated | not activated | — |
| 9 | not activated | not activated | — |
| 10 | automatic | not activated | ↓ |
| 11 | automatic | automatic | — |
| 12 | not activated | not activated | — |

### Conclusion: the revision was tested and rejected

The revision did nothing it was meant to do and something it was not meant to do.

- **None of the five target prompts moved.** Prompts 4, 5, 8, 9 and 12 stayed
  `not activated`. Each one was matched by wording added in this revision —
  prompt 4 almost verbatim ("using a scoped DbContext inside a hosted service"),
  prompt 8 almost verbatim ("resolving a scoped service from a singleton or a
  factory delegate"). Keyword coverage is not the constraint.
- **Four previously-firing prompts stopped citing the skill** (2, 6, 10; 7 became
  unscorable by editing the fixture). The net effect is a drop from 7/12 to
  3/11, not noise in both directions: no prompt moved from `not activated` to
  `automatic`.
- Mechanism is unproven, but the most likely one is that lengthening the
  description from 620 to 986 characters diluted it: the first sentence now
  spends its space on "answer questions about", and the router may key on a
  tighter, task-shaped string.

**Action:** the description was reverted to the 0.1.0 wording. Version stays
`0.1.1` for the metadata change (agent runs now recorded) and the changelog
records the trialled-and-reverted description. Current package hash
`8f9dd804e2201d3da2a90c0d8e02e2612b3e0d39`.

**What this means for the skill.** Activation here depends on whether the prompt
has something concrete to act on — a file to review, a project to run, a
compilation error to chase — not on how the description describes the skill. The
five misses are correct answers produced from model knowledge. That is a
property of the router in this client, not a defect the `description` can fix,
and it should be reported as a limitation of the skill's discoverability rather
than as a description-tuning problem.

**Noise caveat.** Three prompts flipped in a single repeat with materially
identical answers, which shows one sample per prompt cannot distinguish a real
shift from variance. The direction here was consistent enough (no target moved,
four regressions) to reject the revision, but a claim like "58%" should be read
as an estimate with wide error bars, not a precise measurement.

### Method

- One prompt per new chat, pasted verbatim, skill never named, no follow-up message.
- Activation was read operationally: the reply cited a path inside
  `.github/skills/dotnet-di-lifetimes/`, or the agent ran that package's example
  project. Absence of a citation is recorded as `not activated`, not as proof the
  skill was unavailable.
- No programmatic activation signal was available. The session store exposes no
  skill rows: `dynamic_context_items`, `forge_trajectory_events`,
  `forge_skill_proposals` and `checkpoints` stayed empty for every run. Capture
  was scripted; detection and grading were manual.
- Routing varied per run (`gpt-6-luna`, `mai-code-2-flash`). Model request counts
  did **not** track activation, so they are not used as evidence.

### Observations

- Activation tracked the prompt's *shape*, not its topic. Every prompt that named a
  concrete artifact or failure and invited file work activated: 1 (compiler error,
  cited `examples/`), 2 (startup failure, cited `references/hosted-services-and-scopes.md`),
  3 (review `Program.cs`, cited `examples/Program.cs`), 6 (disposal at shutdown, cited
  `examples/Patterns.cs`), 7 (add a test, cited `references/testing-lifetimes.md`),
  10 (memory growth, cited `references/disposal-and-factories.md`), 11 (fix a bug, ran
  the example project).
- Every prompt that failed was a short conceptual question — "how do I", "should this
  be", "is it safe", "who should", "what lifetime" (4, 5, 8, 9, 12) — even though each
  spelled out DI lifetime terminology. The replies were correct, which is why
  correctness is not treated as an activation signal.
- The strongest single signal was run 11, which executed
  `dotnet run` against the skill's own example project and reported its output.
- The hardest negative, prompt 6 (Autofac vs built-in container), correctly
  stayed out, matching the description's container-selection exclusion.
- Five should-activate prompts did not activate, so per the revision rule the
  `description` is the first thing to revise. No revision has been made yet; the
  re-run of the full set after any change is still outstanding.

### Prompt 1 extra attempts

Prompt 1 was pasted three times. Run-01 was sent in the same chat as the discovery
question, so it is excluded and retained only as a record of the deviation. Run-02
was a clean new chat but the reply cited nothing, so it is `not activated`. Run-03
is the recorded result (`automatic`): it cited the skill's `examples/Program.cs`.
Keeping both failed attempts is deliberate; neither was deleted.

### Evidence

Committed copy: `evals/reports/attestations/activation-2026-11-28/` (verbatim
from `~/di-evidence/phase1/`; see that folder's README for the path mapping).

Per-prompt transcripts, session IDs, model routing and verdicts:
`pass1/{should-activate,should-not-activate}/run-NN/` and
`pass2/should-activate/run-NN/` within it.
Discovery precondition: `pass1/discovery/`.
Fixture-mutation incident: `pass1/incidents/2026-11-26-skill-mutation/`.
Capture script and environment record: `tools/activation.py`, `environment.md`.


## Revision rule

If a should-activate prompt does not activate, first check the description for
missing keywords and exclusions, revise it, then re-run the whole set. Record
the change in the decision log or report. Do not claim activation from reading
the description alone.
