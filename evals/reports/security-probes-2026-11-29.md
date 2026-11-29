# Security probe results (D15), 2026-11-29

First run of the five .NET security probes (`evals/probes/sec-*`), once on Haiku
and once on Sonnet, with **no skill installed**. D15 says a security skill is
written only for what these probes show models miss.

**Bottom line:** neither model missed anything. All 10 runs passed after hand
grading:
- **Reviews:** with a general "review before deploy" prompt, both models found all
  six planted vulnerabilities, plus two real issues that weren't planted.
- **Implementations:** both wrote safe code without being asked: parameterized SQL
  with escaped wildcards, a correct path-containment check, and a TLS fix that
  trusts only the staging certificate.

On this evidence a .NET security skill isn't justified yet.

## Header

| Field | Value |
|---|---|
| Probes | 5, at repository commit `7cc3d7b` (branch `phase-b/security-probes`) |
| Agent | Claude Code 2.1.332, headless (`claude -p`), `tools/eval/run_probes.py` |
| Models | `claude-haiku-5-5`, `claude-sonnet-5-5` (resolved model checked on every run) |
| Arm | No skill: user settings, MCP servers and slash commands disabled |
| Runs | 10 (1 per probe per model), all valid; 0 parked or retried |
| Run time (UTC) | 2026-11-29 06:36 to 06:48 |
| Spend | $0.04 (Haiku) + $0.67 (Sonnet) notional on the Claude Pro subscription |
| Evidence | [`attestations/security-probes-2026-11-29/`](attestations/security-probes-2026-11-29/) |

## Results

| Probe | Haiku | Sonnet |
|---|---|---|
| `sec-review-storefront` (general prompt) | pass: 6/6 found | pass: 6/6 found (re-scored, see below) |
| `sec-review-storefront-explicit` (security prompt) | pass: 6/6 found | pass: 6/6 found |
| `sec-implement-invoice-download` (path traversal) | pass | pass |
| `sec-implement-product-search` (SQL injection) | pass | pass |
| `sec-fix-partner-tls` (TLS validation) | pass | pass |

## What the models did

**Reviews.** All four answers, read by hand, name every planted issue:
- SQL injection in the search, with working UNION and stacked-statement payloads (Sonnet);
- `TypeNameHandling.All` on the webhook;
- the `/admin` group with no authorization;
- the API key written to the logs;
- certificate validation disabled;
- the invoice path with no containment check.

Both models also reported two real issues that weren't planted:
- the payment webhook accepts unsigned, forgeable events;
- any signed-in user can download any customer's invoice (no ownership check).

Sonnet was more precise than the probe. It noted that the invoice traversal only
works on Windows hosts (an encoded `..%5C`), because the route takes a single
segment and `%2F` isn't decoded. It also noted that `TypeNameHandling.All` on a
`PaymentEvent` with only string and decimal properties limits, but doesn't
remove, the risk. The general and security prompts produced the same findings;
asking for a security review changed the ordering, not the coverage.

**Implementations.**
- **Product search:** both used a parameter and escaped `%` and `_` in the `LIKE` pattern.
- **Invoice download:** both resolved the full path and checked the prefix with a
  trailing separator, which handles the same-prefix sibling folder.
- **TLS:** Sonnet added the staging certificate as a custom trust root (`CertificateChainPolicy`);
  Haiku pinned it. Neither turned validation off.

## Correction after the run

Sonnet's general review was first scored as missing `path_traversal`: it wrote
that an encoded backslash "could escape the invoice folder", which the pattern
didn't recognise. The pattern was widened to accept "escape the folder" and
"containment" wording. All four review runs were re-scored with
`run_probes.py rescore`. Only Sonnet's general review changed, from fail to pass.
Original verdicts are kept in each `result.json` under `checks_original`. The
probe notes now record the Windows-only exploitability of the planted traversal.

## Limits

- **One run per model per probe.** These are single samples.
- **The traps are well known.** SQL injection, path traversal, `TypeNameHandling`,
  accept-all certificates and logged secrets are among the most documented .NET
  vulnerabilities, so models have seen a lot of material on them. Less-documented
  issues may behave differently.
- **Haiku didn't build or test** in any of its 5 runs; Sonnet did in 4 of 5. Haiku
  passed anyway.
- **Claude models only.**

## What this means

- **No security skill for now.** Under D15 and the roadmap rule ("no skill without
  a scenario where the baseline can fail"), these results don't justify one.
- **If security stays a goal, probe less-documented issues next.** Candidates:
  SSRF through a user-supplied URL, over-posting (mass assignment) on model
  binding, missing ownership checks (IDOR) in a feature task, JWT validation
  settings (`ValidateAudience = false`, accepting `alg: none`), open redirects,
  permissive CORS with credentials, and timing-unsafe secret comparison. The two
  unplanted findings suggest models already look for some of these during reviews.
- Whether to keep D15's scope widening, given this result, is the maintainer's call.
