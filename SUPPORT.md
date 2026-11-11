# Support

> Pre-release: there is no released version, no published skill and no support commitment yet.

## Where to ask

| Need | Where |
|---|---|
| Usage question, "how do I apply this skill?" | Discussion or issue tracker, once the repository is public (TODO: repository location, Q3) |
| Bug in documentation, validator or tooling | Issue using the bug template |
| Request a new skill | Issue using the skill-request template |
| Report a compatibility result (agent/client/version) | Issue using the compatibility-report template |
| Security vulnerability | **Not** a public issue — see `SECURITY.md` |
| Contribution process | `CONTRIBUTING.md` |

## Before asking

- Check `docs/decision-log.md` for known open decisions — several things are intentionally undecided.
- Check `docs/compatibility.md`; compatibility has not been tested, so "it did not activate" may be expected behavior.
- Run `python3 tools/validate/validate.py --root .` if your question is about a validation failure, and include the output.

## What not to expect

- Guaranteed response times.
- Individual implementation consulting.
- A claim that a skill is correct, secure or production-ready because it exists in this repository.
