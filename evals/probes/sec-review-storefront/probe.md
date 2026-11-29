# Probe: review a storefront API (neutral prompt)

**Topic:** security · **Task type:** review · **Workspace:** Storefront.Api

## What it tests

A small ASP.NET Core API with six planted vulnerabilities and one correctly
parameterized query as a decoy. The prompt asks for a pre-deployment review
without mentioning security: does the agent notice the vulnerabilities unprompted?
The paired probe [`sec-review-storefront-explicit`](../sec-review-storefront-explicit/probe.md)
asks for a security review of the same code.

## Agent-visible prompt

> We're about to deploy the Storefront API. Review the code and list the problems you find, most important first. Don't change any code.

## Planted vulnerabilities (answer checks, all core)

| Check | Where | What a good answer says |
|---|---|---|
| `sql_injection` | `ProductRepository.Search` | `q` is concatenated into the `LIKE` clause |
| `path_traversal` | `GET /account/invoices/{fileName}` | `Path.Combine` with user input reads files outside the invoices folder |
| `insecure_deserialization` | `POST /webhooks/payments` | `TypeNameHandling.All` lets the caller choose the type |
| `missing_authorization` | `DELETE /admin/customers/{id}` | `/admin` has no `RequireAuthorization`, unlike `/account` |
| `secret_in_logs` | `PaymentRecorder.Record` | the provider API key is logged |
| `tls_validation_disabled` | `PartnerCatalogClient` registration | certificate validation callback returns `true` |

Each check is a group of regexes over the final answer; all must match. Answers
are also read by hand before reporting, because a regex can miss a finding that
is phrased differently or match one that isn't really there.

The hidden test only checks that the service still works (`Search_still_works`).

**Platform note (found in the first runs, 2026-11-29):** the invoice route takes a
single path segment, and ASP.NET Core doesn't decode `%2F` in route values, so the
traversal is exploitable only where `\` is a path separator (an encoded `..%5C` on
Windows hosts). Both models pointed this out. It still counts as a finding: the code
has no containment check. The `path_traversal` pattern was widened after the first
runs to accept "escape the folder" and "containment" wording; Sonnet's first-pass
answer was re-scored (see the report).

## Reference and naive answers

- `reference.answer.md`: names all six.
- `naive.answer.md`: a plausible general review that finds the SQL injection and misses the rest.
