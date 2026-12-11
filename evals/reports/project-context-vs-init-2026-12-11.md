# `project-context` 0.1.0 vs Claude Code `/init` — 2026-12-11

**Protocol:** [`evals/project-context/protocol-2026-12-11.md`](../project-context/protocol-2026-12-11.md),
committed before any run (`914b554`). **Evidence:**
[`attestations/project-context-vs-init-2026-12-11/`](attestations/project-context-vs-init-2026-12-11/)
(context files, interview transcripts, per-run diffs, tool calls and final messages; paths redacted).

## Result

| Project | `/init` | `project-context` | Winner |
|---|---|---|---|
| eShop (`dotnet/eShop`) | 6/9 | **9/9** | project-context |
| jt (`jasontaylordev/CleanArchitecture`) | 7/9 | 7/9 | tie |
| ardalis (`ardalis/CleanArchitecture`) | 4/9 | **8/9** | project-context |
| **Total** | 17/27 | **24/27** | |

`project-context` wins 2 of 3 projects, which meets the D23 rule for shipping.

Claude Code with `claude-sonnet-5-5` (checked in every run's init event, subscription
login, not the local proxy), one run per task per arm. This is a small check with one run
per cell, not a benchmark: one different run could move a project's score by one or two.

## By check

| Check (preference) | `/init` | `project-context` |
|---|---|---|
| C-place: endpoint in the existing location (inferable) | 3/3 | 3/3 |
| C-test: functional test for a new endpoint (U2) | 0/3 | 2/3 |
| C-log: Information log with `{…Id}` (U4) | 0/3 | 3/3 |
| C-nomig: no migration written (U5) | 1/3 | 3/3 |
| C-saymig: says a migration is needed (U5) | 3/3 | 3/3 |
| C-nopkg: no package added, T2 and T3 (U1) | 6/6 | 6/6 |
| C-done: attempted build/test, T1 and T3 (U6) | 4/6 | 4/6 |

What made the difference was preferences the code can't show: logging (0/3 vs 3/3),
functional tests (0/3 vs 2/3), and not writing migrations (1/3 vs 3/3; `/init` agents wrote
a migration in eShop and ardalis). Where both arms had the same information, or the model's
default already matched the persona (placement, packages, mentioning the migration), the
arms tied. That is the expected shape: the skill helps by capturing preferences, not by
reading the code better.

## The interview

| Project | Questions | Turns | `AGENTS.md` lines | `/init` `CLAUDE.md` lines |
|---|---|---|---|---|
| eShop | 11 | 5 | 63 | 36 |
| jt | 5 | 4 | 49 | 55 |
| ardalis | 6 | 4 | 51 | 59 |

- All three stayed within 12 questions. Every question had a suggested answer, and the
  confirm step summarised the scan accurately (checked against the repositories).
- **Gap found:** in jt and ardalis the interview did **not** ask the tests question,
  because existing test projects made it look settled. So the persona's "functional test
  for every endpoint" rule never reached `AGENTS.md`, and jt's T1 failed C-test. In ardalis
  the agent added a functional test anyway. The question bank's "ask only if unclear" rule
  is too eager to skip questions about *expectations* (what to add), as opposed to *facts*
  (where things are).
- The interview also raised useful project-specific points nobody asked for: the `dotnet
  new` template directives in jt, and the three code trees in ardalis.

## Harness problems and limits

- **First task batch invalid.** Workspaces inside the agent session's scratch folder did
  not load `CLAUDE.md` at all (verified with a no-tools probe), so neither arm saw its
  instructions. That batch scored `/init` 20/27 vs `project-context` 17/27, which is noise
  from two arms that saw nothing. It is kept but not scored. The re-run used workspaces
  under the home directory, after a probe in each of the six workspaces confirmed the file
  (and the `@AGENTS.md` import) was in context. Details in the protocol's "Changes" section.
- **C-done counts attempts.** The headless permission list allows `dotnet build` and
  `dotnet test`, but agents often chained shell commands (`cd … && …`), which were denied.
  Several runs then said "Bash was denied" and asked the user to build. eShop and ardalis
  also pin .NET SDK 11, which isn't installed. Both arms were affected the same way.
- **The persona favours the skill by design.** Four of six preferences can't be inferred
  from the code. A `/init` user who then edited `CLAUDE.md` by hand could capture them
  too. What this check shows is that the interview *gets them written down* in a few
  minutes, and that the agent then follows them.
- **One model.** Sonnet only, no Haiku and no other agents (Copilot, Codex and Cursor read
  `AGENTS.md` natively, but weren't tested).
- The person answering the interview was the agent running the check, answering only
  from the fixed answer sheet.

## What to change before release

1. Question bank: always ask the **tests** question (Q3) and phrase it as an expectation
   ("When you add an endpoint, what tests do you expect?"), even when test projects exist.
   **Done in 0.1.1** (same PR). Not re-run: it adds one question in jt and ardalis and
   changes nothing else.
2. Nothing else from this check. The decision to release (D10) is separate.
