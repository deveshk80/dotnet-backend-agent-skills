# Support

> v0.1, one experimental skill. Best-effort support from a single maintainer; no response-time commitment.

## Where to ask

| Need | Where |
|---|---|
| Usage question, "how do I apply this skill?" | The repository's issue tracker |
| Bug in documentation, validator or tooling | Issue using the bug template |
| Request a new skill | Issue using the skill-request template |
| Report a compatibility result (agent/client/version) | Issue using the compatibility-report template |
| Security vulnerability | **Not** a public issue — see `SECURITY.md` |
| Contribution process | `CONTRIBUTING.md` |

## Before asking

- Check `docs/decision-log.md` for known open decisions — several things are intentionally undecided.
- Check `docs/compatibility.md` for which agents were tested. Skills don't load on every prompt (Copilot loaded this one on 7 of 12), so "it didn't activate" may be expected; the always-on snippet in `guardrails.md` helps.
- Run `python3 tools/validate/validate.py --root .` if your question is about a validation failure, and include the output.

## What not to expect

- Guaranteed response times.
- Individual implementation consulting.
- A claim that a skill is correct, secure or production-ready because it exists in this repository.
