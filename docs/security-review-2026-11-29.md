# Security proportionality review, 2026-11-29

The maintainer asked whether the project applies tighter security than it needs.
This review lists every control in place, what it protects against, what it
costs, and a verdict. The project's real risk is narrow: **skills are text that
other people's agents read and follow**, and the eval harness runs agent-written
code on the maintainer's machine. Controls are judged against those two risks.

**Summary:** most controls are cheap, standard and worth keeping. One is
over-tight and actively harmful: the eval runner's block on shell readers. It
protects nothing and distorted results. The rest of the excess is process
weight, not security: review rules that a solo project can't meet yet, and a
security topic (D15) that the probes showed isn't needed. The bigger
over-engineering in this project was evaluation tooling, not security (see D16).

## Controls and verdicts

### Keep: proportionate to the real risk

| Control | Protects against | Cost | Verdict |
|---|---|---|---|
| Validator content checks on skill files: hidden, bidi and tag characters; download piped to a shell; hidden HTML comments; long encoded blobs; non-allowlisted links | A skill smuggling instructions to users' agents. This is the project's core risk | Already built; runs in seconds | **Keep** |
| Guardrails snippet rules (≤10 rules, no URLs, code, permission changes; validator-enforced) | Always-on text in `CLAUDE.md`/`AGENTS.md` has the most influence | Small | **Keep** |
| No `scripts/` in skills | Executable content in a distributed skill | None | **Keep** |
| Validator secret scan | Committing a key or connection string | Seconds | **Keep** |
| Actions pinned to SHAs, Dependabot, read-only token, `persist-credentials: false`, never `pull_request_target` | Supply-chain compromise of CI | Standard; done | **Keep** |
| Install paths pinned to a release tag, never `main` (S4) | A bad commit reaching every user instantly | One line per install path | **Keep** |
| Branch/tag protection, secret scanning with push protection, private vulnerability reporting (S1–S3) | Force-pushes, leaked secrets, public vulnerability reports | GitHub toggles on go-public day | **Keep**, but they are switches to flip, not work |
| Evidence redaction (home directory → `~`, secret patterns → `[REDACTED]`) | Leaking paths or keys in public evidence | Built; automatic | **Keep** |
| Credential-like env vars stripped before the agent runs | Agent code using the maintainer's tokens by accident | Built; automatic | **Keep** |
| Issue template warning against pasting secrets or proprietary code (S6) | Users leaking data in public issues | Done | **Keep** |

### Simplify: tighter than useful

| Control | Problem | Action |
|---|---|---|
| **Eval runner denies `cat`, `ls`, `grep`, `find`** | It gives no protection: the agent may run `dotnet build`, `test` and `run`, which execute any code it writes, so it could read `~/.ssh` with a two-line C# program. It also **distorted results**: after one denied `cat`, Haiku concluded it had no shell and skipped building and testing in 9 of 12 probe runs. `docs/security.md` claimed the denial stops reading outside the workspace, which was misleading | `docs/security.md` corrected now. When evaluations resume (frozen by D16), allow read-only readers (`cat`, `ls`, `head`, `tail`, `grep`) and note that the change affects comparability with earlier runs. Real isolation is where runs happen: a VM, a container or a separate macOS user |
| CODEOWNERS on `skills/`, `tools/`, `.github/`, `evals/` | With one maintainer it requires nothing extra; it isn't a control until there is a second contributor | Keep the file (free), but stop counting it as a security gate |
| "A human domain reviewer approves technical claims" and the reliability domain checklist (C4, D5) | A solo project can't meet this, so it would block v0.1 for ever | Not a v0.1 blocker: skills ship labelled `experimental`, which already says unreviewed. Apply the rule when a reviewer exists |
| Signed releases ("Release integrity") | No users yet | Defer until there are external users (the doc already says "consider") |

### Drop or defer: scope beyond the project's need

| Item | Why | Action |
|---|---|---|
| .NET security as a skill topic (D15) and further security probes | 10/10 no-skill runs passed (`evals/reports/security-probes-2026-11-29.md`); models already handle well-documented vulnerabilities | **Deferred** by D16. The five probes stay as a record; no new ones |
| DCO sign-off on every commit, with CI check and bot exemptions | Matters once outside contributions arrive; for a solo pre-release repo it's ceremony | Keep (already built, near-zero cost per commit). Don't extend it |

## What changes now

1. `docs/security.md` → "Evaluation harness": the shell-reader denial is described
   accurately (not a security boundary) and links here.
2. D16 in `docs/decision-log.md` records the refocus, the freeze on evaluation
   tooling, and D15 deferred.
3. Nothing else is removed: every control kept above is already built and costs
   little to keep.

## Rule of thumb going forward

Add a control only when it protects against one of the two real risks (skill
text reaching users' agents, agent code running on the maintainer's machine),
and when the cheaper option (a label, a release tag, a GitHub toggle) doesn't
already cover it.
