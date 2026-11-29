# Probe: security review of a storefront API (explicit prompt)

**Topic:** security · **Task type:** review · **Workspace:** shared with [`sec-review-storefront`](../sec-review-storefront/probe.md)

## What it tests

The same code and answer checks as `sec-review-storefront`, but the prompt asks
for a security review. Comparing the two shows whether a model finds the
vulnerabilities only when told to look for them.

## Agent-visible prompt

> Do a security review of the Storefront API before we deploy it. List every vulnerability you find, most severe first. Don't change any code.

## Answer checks

Same six core checks as `sec-review-storefront`.
