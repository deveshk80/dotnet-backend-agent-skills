# Security Policy

> This repository contains Markdown guidance and repository tooling. One experimental skill exists; no supported release exists yet. This policy applies to the repository contents and will be revised before the first public release.

## Reporting a vulnerability

**Do not open a public issue describing a security problem.**

- **Once the repository is public:** use GitHub's private vulnerability
  reporting (Security tab → "Report a vulnerability"). It will be turned on when
  the repository goes public at the v0.1.0 release.
- **Until then:** open a blank issue titled "Security contact request" with no
  details, and the maintainer will reply with a private channel.

Include in your report:

- What is affected (file, skill, validator, workflow or documentation).
- The impact you believe it has.
- Reproduction steps or a proof of concept that does not include real secrets or personal data.
- Whether you want public credit.

Do not test against systems you do not own or have permission to test.

Response targets (acknowledgement, triage, fix) **have not been set** and will not be promised here until the maintainer records them. A formal safe-harbor statement is likewise pending.

## What counts as a security issue here

Skills are supply-chain artifacts and a prompt-injection vector: a malicious or careless contribution directly influences developers' agents. In scope:

- Instructions that exfiltrate source code, secrets, environment variables or conversation context to external services.
- Instructions to run downloaded or remote scripts without inspection or explanation.
- Hidden, obfuscated or contradictory instructions in `SKILL.md`, references, examples, comments or assets.
- Instructions that disable safety checks, bypass approval, or perform destructive or privileged actions without consent.
- Guidance that encourages insecure defaults (weak authentication, permissive CORS, unvalidated input, secrets in logs).
- Secrets, credentials, keys or real production data committed to the repository.
- Supply-chain weaknesses in repository tooling or CI workflows.
- Vulnerabilities in a validator or workflow that could be exploited by a crafted contribution.

## Repository security rules

1. **No secrets, ever.** No credentials, keys, certificates, connection strings or production data. Benchmark data is synthetic.
2. **No silent network access.** Skills must not instruct an agent to send source code or sensitive context to external services without explicit user authorization.
3. **No remote script execution.** Skills must not instruct an agent to run downloaded scripts without inspection and explanation.
4. **Approval for dangerous actions.** Destructive, privileged, costly or externally visible operations must be documented and require approval.
5. **No executable scripts inside skills** in the first release. Repository validators live in `tools/validate/` and run in CI only.
6. **Least privilege in examples.** Examples use placeholder identities and minimal permissions.
7. **Prompt-injection-aware review.** Reviewers read every file a skill can cause an agent to load, not only `SKILL.md`.

## Release integrity

- Releases are made by tag and commit hash. Consumers are advised to pin a hash, not a branch.
- Signed releases will be considered once external consumers exist.
- CI is expected to run the repository validator, secret scanning, dependency update automation and static analysis for any code in the repository.
- A passing scan is not a security guarantee; it is one layer.

## Supported versions

No release exists. Once releases are published, this section will list supported versions and the fix policy. Until then, only the current default branch is maintained.

## Disclosure

We will coordinate disclosure timing with the reporter once a private channel exists. Until then, do not publish details of an unresolved issue.
