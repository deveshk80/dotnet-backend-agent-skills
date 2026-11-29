# History rewrite, 2026-11-29

Before the repository went public, its history was rewritten to remove personal
data: a personal email address in commit metadata and two sign-off lines was
replaced with the maintainer's GitHub noreply address, and the local account name
in two evidence logs (`ls -l` output) was replaced with `user`. Commit dates and
messages are otherwise unchanged, and the final tree is identical to the original.
The original history is kept in a private archive repository.

Commit hashes changed. Reports and evidence (`result.json` → `repo_commit`) cite
the **old** hashes; use this table to find the same commit now.

| Old | New | Subject |
|---|---|---|
| `b6884a0` | `e989187` | Merge pull request #20 from deveshk80/phase-a/go-public-prep |
| `d9a916e` | `b843d36` | chore: prepare to go public (redact account name, point SECURITY.md at private r |
| `92fa895` | `19d7d34` | Merge pull request #19 from deveshk80/phase-a/readme |
| `36a901c` | `a3444ce` | docs: rewrite README for users (A5) and fix stale status text (A9) |
| `4d32712` | `d40f7f8` | Merge pull request #18 from deveshk80/phase-a/marketplace |
| `8732eee` | `c541500` | feat: Claude Code marketplace and install guide (A2, A3) |
| `c05246f` | `633abdd` | Merge pull request #17 from deveshk80/phase-a/refocus |
| `3e08277` | `13ecd4f` | docs: refocus on Phase A (D16) and review security for proportionality |
| `8c5cf76` | `e057e9d` | Merge pull request #16 from deveshk80/phase-b/security-probes |
| `e9c287e` | `d3a80d5` | eval: first security probe results on Haiku and Sonnet (D15) |
| `7cc3d7b` | `e1ed1b3` | fix(eval): score probes from a clean build |
| `96cda87` | `830bd36` | eval: security probes (D15) and review-probe support in the probe runner |
| `866c26f` | `0c02414` | Merge pull request #15 from deveshk80/phase-b/probes |
| `5ce82f1` | `92b0b0d` | ci: run probe verification only when probes change, in parallel; fix a racy prob |
| `61e7229` | `b5accbd` | docs: decide D14, the next skill covers message consumers (B3) |
| `e36306f` | `619777b` | eval: repeat consumer probes 3x per model; Haiku 3/6 fail, Sonnet 0/6 |
| `46f556c` | `1f7164e` | eval: first baseline probe results on Haiku and Sonnet (B2) |
| `bbbd4de` | `6a94f25` | eval: Phase B baseline probes across four reliability topics (B2) |
| `adb6aab` | `e7cf0e4` | Merge pull request #14 from deveshk80/docs/decide-d9-d10 |
| `d21a55a` | `8c29d15` | docs: decide D9 (distribution) and D10 (release model) |
| `3688d81` | `4f7c398` | Merge pull request #13 from deveshk80/eval/heldout-v2-addendum |
| `44ac3ab` | `217f875` | eval: held-out scenario version 2 results on Haiku (addendum, evidence) |
| `b089bae` | `226f9cd` | Merge pull request #12 from deveshk80/eval/b4-heldout-scenario |
| `ff4668f` | `7b51dcd` | eval: held-out scenario version 2 with a scope-per-iteration check (B4) |
| `4e2123d` | `5f9aa16` | Merge pull request #11 from deveshk80/eval/claude-code-haiku-report |
| `0ffc80e` | `70d5898` | eval: Claude Code Haiku report for dotnet-di-lifetimes (45 runs, evidence) |
| `1f9ac26` | `3a58cfe` | Merge pull request #10 from deveshk80/fix/runner-file-ops |
| `1ddebf7` | `8c1b2be` | fix(eval): allow git mv/rm; flag failures caused by denied file operations |
| `a0a8bf0` | `0bbd969` | Merge pull request #9 from deveshk80/phase-a/issue-template-guardrails |
| `2e08a10` | `c77c14f` | feat: "My agent got it wrong" issue template and guardrails snippet (B1, A4) |
| `8d6eba0` | `c3ce7da` | Merge pull request #8 from deveshk80/fix/runner-billing-errors |
| `8a22e5b` | `663bd27` | fix(eval): tell billing errors apart from rate limits; keep evidence on stop |
| `c541a02` | `28149e0` | Merge pull request #5 from deveshk80/dependabot/github_actions/actions/checkout- |
| `4a2a128` | `f0d91ad` | ci: bump actions/checkout from 4.4.0 to 7.0.1 |
| `38d03b5` | `cf2c3de` | Merge pull request #4 from deveshk80/dependabot/github_actions/actions/setup-pyt |
| `1b766f7` | `aacc0c9` | ci: bump actions/setup-python from 5.6.0 to 7.1.0 |
| `2e38d58` | `f22a83a` | Merge pull request #6 from deveshk80/phase-a/security-settings |
| `ad62ffc` | `210b9b7` | docs: record GitHub repository rename to dotnet-reliability-skills |
| `7ef030f` | `1c3b2e4` | Merge pull request #7 from deveshk80/ci/dco-bots-and-checkout-hardening |
| `8a6da79` | `444d5b2` | ci: exempt Dependabot from DCO check; checkout without persisted credentials |
| `bbafe02` | `6852a3a` | Merge pull request #3 from deveshk80/phase-a/security-settings |
| `6c21440` | `20c5287` | fix(ci): match DCO sign-off email as a fixed string |
| `7f3732f` | `0b2c655` | chore(security): Dependabot, CODEOWNERS, interim security contact (Phase A S3/S7 |
| `887b364` | `ae8565f` | Merge pull request #2 from deveshk80/security/plan-hardening |
| `63ed025` | `20bdfcf` | security: harden eval runner, add skill-content checks and security gates |
| `003d06b` | `1f0f3c1` | Merge pull request #1 from deveshk80/feature/phase1 |
| `5bcf802` | `a188b04` | feat: headless Claude Code eval runner, adoption roadmap, public name, DCO |
| `33abca8` | `daecc36` | chore: add MIT license, .NET CI job, and sync docs with Phase 1 report |
| `f41966b` | `111e803` | test: commit activation evidence for dotnet-di-lifetimes |
| `49f8ff1` | `22bf94c` | Phase 1 testing completed |
| `ffa4153` | `64ae6e3` | Phase 1 — Prove the Loop with One Skill |
| `1ef8219` | `41e0772` | chore: scaffold Phase 0 foundation |
