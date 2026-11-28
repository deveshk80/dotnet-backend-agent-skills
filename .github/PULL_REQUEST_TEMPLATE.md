## Summary

<!-- What changed and why. Link the issue or decision if applicable. -->

## Type of change

- [ ] New skill
- [ ] Skill change (scope, guidance, references, examples)
- [ ] Benchmark scenario / activation tests
- [ ] Evaluation report
- [ ] Repository tooling or documentation
- [ ] Compatibility test result

## Verification (state what you actually ran)

<!-- Paste commands and results. Example:
     python3 tools/validate/validate.py --root .  -> 0 errors
     dotnet test examples/...                      -> 12 passed
     Not run: ... because ...
-->

- [ ] Every commit is signed off (`git commit -s`, DCO; see `CONTRIBUTING.md`)
- [ ] Validator run: `python3 tools/validate/validate.py --root .`
- [ ] Validator self-tests run: `python3 -m unittest discover -s tools/validate -p "test_*.py"`
- [ ] Examples compiled/tested (or: not applicable / not run, with reason)
- [ ] Evaluation run (or: not applicable)

## Checklist

- [ ] Scope, non-scope and neighbor boundaries are stated.
- [ ] Alternatives and trade-offs are included; absolutes are justified.
- [ ] Technical claims cite authoritative sources.
- [ ] Benchmark scenarios and activation tests are included or updated (skills).
- [ ] Security and compatibility impact documented.
- [ ] No secrets, credentials or real production data.
- [ ] No executable scripts inside a skill.
- [ ] Skills: the reliability domain checklist in `docs/security.md` is addressed; destructive operations require approval.
- [ ] Validator content warnings (HTML comments, encoded blobs, external links) were reviewed and are justified.
- [ ] `CHANGELOG.md` updated for user-visible changes.
- [ ] No open decision (license, ownership, distribution) was resolved implicitly.

## AI assistance

- [ ] AI assistance was used and is described below.
- [ ] AI assistance was not used.

<!-- If used: which tool, for what, and what the human author verified. -->

## Reviewer notes

<!-- Claims that need domain review specifically. Do not ask for a review you cannot support. -->
