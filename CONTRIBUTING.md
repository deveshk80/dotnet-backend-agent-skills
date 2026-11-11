# Contributing

> Status: the project is pre-release and has no published skills yet. Contribution rules below are in force for documentation and tooling work; the contribution agreement is not finalized (D3).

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

Out of scope for the first release: executable scripts inside skills, vendor-specific rule files that duplicate skill content, placeholder skills for empty taxonomy categories.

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

## Contribution agreement — TODO(D3)

Two options are being considered. **Neither is adopted yet.** Do not assume either applies to your contribution until this section is updated.

### Option A: Developer Certificate of Origin (DCO)

Contributors certify they have the right to submit the contribution by adding a sign-off line to each commit:

```text
Signed-off-by: Your Name <your@email.example>
```

### Option B: Contributor License Agreement (CLA)

Contributors sign a separate agreement before their first contribution is merged. The text and signing mechanism are not yet chosen.

The maintainer will select one option and record it in `docs/decision-log.md` before the first external contribution is accepted.

## Review and merging

- Address review comments or explain why a finding does not apply.
- Keep pull requests focused; split unrelated changes.
- Do not force-push a branch under review unless asked.
- The maintainer merges; contribution does not guarantee inclusion.

## Reporting problems

- Bugs and documentation errors: use the issue templates once the repository is public.
- Security issues: follow `SECURITY.md`, not the public issue tracker.
