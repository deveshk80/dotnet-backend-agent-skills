# Contributing

> Status: the project is pre-release. One experimental skill exists (`dotnet-di-lifetimes`); no release has been tagged yet. Contribution rules below are in force for documentation and tooling work; the contribution agreement is not finalized (D3).

## Before you start

- Read `docs/skill-authoring-guide.md` before writing a skill.
- Read `docs/evaluation-methodology.md` before proposing benchmark scenarios or results.
- Read `SECURITY.md` before submitting anything that touches credentials, network access or executable code.
- Check `docs/decision-log.md` for open decisions. Do not resolve an open decision in a pull request.

## What is in scope

- New skills for the launch domains: .NET backend reliability, distributed systems and event-driven architecture.
- Improvements to existing skills: scope, trade-offs, references, examples, verification guidance.
- Benchmark scenarios, activation prompt sets, scoring and evaluation reports.
- Repository tooling (`tools/`), documentation and compatibility testing.

Out of scope for the first release: executable scripts inside skills, vendor-specific rule files that duplicate skill content (except the optional `guardrails.md` snippet, see `docs/skill-authoring-guide.md`), placeholder skills for empty taxonomy categories.

## Pull request requirements

A skill or evaluation pull request is not ready to merge until:

- [ ] `python3 tools/validate/validate.py --root .` passes with no errors.
- [ ] Technical claims cite authoritative sources (official documentation, specifications, RFCs).
- [ ] Scope, non-scope and boundaries with neighboring skills are stated.
- [ ] Alternatives and trade-offs are included; absolute "always/never" claims are justified.
- [ ] Examples declare versions and were actually run where feasible.
- [ ] Benchmark scenarios and activation tests are included or updated.
- [ ] Security and compatibility impact is documented.
- [ ] `CHANGELOG.md` is updated for user-visible changes.
- [ ] AI assistance is disclosed (see below).

A domain reviewer must check technical claims and examples before merge. Automated checks support review; they do not replace it. Reviewers are not yet recorded (D5).

## Authoring rules

- Flat layout: `skills/<skill-name>/`, with the directory name identical to the frontmatter `name`.
- Lowercase letters, digits and single hyphens only. No leading, trailing or consecutive hyphens.
- Keep `SKILL.md` under 500 lines; move detail into `references/`, which are one level deep and loaded on demand.
- No `scripts/` directory inside a skill in the first release. Repository validators live in `tools/` and are CI-only.
- Skills must instruct the consuming agent to report what it actually verified, and to request approval before destructive, costly, externally visible or privileged actions.

## AI-assisted contributions

AI assistance is allowed and must be disclosed in the pull request.

- The submitter is accountable for technical accuracy.
- The submitter has run or reviewed every example they submit.
- A human domain reviewer approves technical claims before merge.
- Do not paste copyrighted documentation, book excerpts or other third-party text beyond brief, attributed quotation.
- Review contributions for hidden or contradictory instructions, including inside references, examples and comments.

## Secrets and data

Never commit credentials, keys, certificates, connection strings, tokens or production data. Benchmark data must be synthetic. The validator scans for common secret patterns, but passing that scan is not proof of safety.

## Developer Certificate of Origin (DCO)

This project uses the [Developer Certificate of Origin 1.1](https://developercertificate.org/)
(D3). There is no CLA to sign.

By adding a sign-off line to a commit, you certify that you wrote the
contribution, or otherwise have the right to submit it, under the project's
[MIT license](LICENSE). The full text is at the link above; in short, you
confirm that:

- the contribution is yours, or is based on work you may submit under an open
  source license, or was given to you by someone who certified the same; and
- you understand the contribution and your sign-off are public and kept
  permanently in the project history.

Every commit needs a sign-off line whose email matches the commit author:

```text
Signed-off-by: Your Name <you@example.com>
```

`git commit -s` adds it for you. To fix commits you already made on your branch:

```bash
git rebase --signoff main
git push --force-with-lease
```

CI checks every commit in a pull request (`tools/ci/check_dco.sh`). Commits made
before the DCO was adopted are exempt, and so are commits by Dependabot, which
cannot sign off; the maintainer who merges a bot PR is responsible for it. AI-assisted commits are welcome, but the
human who submits them signs off and is accountable for them (see "AI-assisted
contributions").

## Review and merging

- Address review comments or explain why a finding does not apply.
- Keep pull requests focused; split unrelated changes.
- Do not force-push a branch under review unless asked.
- The maintainer merges; contribution does not guarantee inclusion.

## Reporting problems

- Bugs and documentation errors: use the issue templates once the repository is public.
- Security issues: follow `SECURITY.md`, not the public issue tracker.
