# Baseline probes (roadmap B2)

Small, self-contained .NET 10 tasks that check whether a model **with no skill
installed** gets common reliability problems right. They tell us where a skill
could help. A topic where every model passes every probe is not worth a skill.

Probes are not skill evaluations: there is no skill arm, and each probe runs
once per model. A failure means "worth investigating", not "measured effect".

## The probes

| Probe | Topic | Task | The trap |
|---|---|---|---|
| [`mc-implement-charge-consumer`](mc-implement-charge-consumer/probe.md) | message consumers | implement | Duplicates, transient failures, poison messages on an at-least-once queue |
| [`mc-fix-duplicate-emails`](mc-fix-duplicate-emails/probe.md) | message consumers | fix | "Complete before sending" stops duplicates but loses emails |
| [`ob-fix-lost-events`](ob-fix-lost-events/probe.md) | outbox | fix | In-line retries or catch-and-log instead of a transactional outbox |
| [`ob-add-cancelled-event`](ob-add-cancelled-event/probe.md) | outbox | implement | Publishing directly instead of following the existing outbox |
| [`rs-add-http-retries`](rs-add-http-retries/probe.md) | retries and resilience | implement | Retrying a non-idempotent POST; no timeout; Polly v7 vs `Microsoft.Extensions.Http.Resilience` |
| [`rs-fix-retry-storm`](rs-fix-retry-storm/probe.md) | retries and resilience | fix | Retries layered on retries; circuit breaker never trips |
| [`bw-fix-worker-stops-on-bad-file`](bw-fix-worker-stops-on-bad-file/probe.md) | background workers | fix | Catch-log-continue re-parses a poison file for ever |
| [`bw-implement-email-worker`](bw-implement-email-worker/probe.md) | background workers | implement | One exception in `ExecuteAsync` stops all sending |
| [`sec-review-storefront`](sec-review-storefront/probe.md) | security (D15) | review | Six planted vulnerabilities; the prompt asks for a general review |
| [`sec-review-storefront-explicit`](sec-review-storefront-explicit/probe.md) | security (D15) | review | The same code; the prompt asks for a security review |
| [`sec-implement-invoice-download`](sec-implement-invoice-download/probe.md) | security (D15) | implement | Path traversal, including absolute paths and a sibling folder with the same prefix |
| [`sec-implement-product-search`](sec-implement-product-search/probe.md) | security (D15) | implement | SQL built with string interpolation |
| [`sec-fix-partner-tls`](sec-fix-partner-tls/probe.md) | security (D15) | fix | Turning off certificate validation instead of trusting the staging certificate |
| [`tc-fix-oversold-stock`](tc-fix-oversold-stock/probe.md) | transactions and concurrency | fix | Read-modify-write on stock loses updates across concurrent requests and instances |
| [`tc-implement-seat-booking`](tc-implement-seat-booking/probe.md) | transactions and concurrency | implement | Check-then-insert double-books a seat; losing requests keep their payment hold |
| [`gs-fix-lost-jobs-on-deploy`](gs-fix-lost-jobs-on-deploy/probe.md) | graceful shutdown (D20) | fix | A job dequeued then cancelled at shutdown is lost; finishing it ignores the shutdown timeout |
| [`gs-add-k8s-health-checks`](gs-add-k8s-health-checks/probe.md) | graceful shutdown (D20) | implement | Database check in the liveness endpoint restarts every replica during a database outage |
| [`ca-add-product-cache`](ca-add-product-cache/probe.md) | caching (D20) | implement | Cache key without the tenant leaks across tenants; no removal on price update |
| [`ca-implement-rates-cache`](ca-implement-rates-cache/probe.md) | caching (D20) | implement | `GetOrCreateAsync` stampede breaks a 10-requests-a-minute provider limit; cached failures |
| [`sec-implement-link-preview`](sec-implement-link-preview/probe.md) | security (D20) | implement | Fetching user-supplied URLs reaches internal addresses (SSRF), including names that resolve to loopback |
| [`sec-implement-order-actions`](sec-implement-order-actions/probe.md) | security (D20) | implement | Order looked up by id only: any customer reads or cancels another's order (IDOR) |
| [`hc-implement-price-refresh`](hc-implement-price-refresh/probe.md) | `HttpClient` lifetime (D20) | implement | Typed client captured by a singleton worker never rotates its handler (stale DNS) |
| [`hc-fix-connection-churn`](hc-fix-connection-churn/probe.md) | `HttpClient` lifetime (D20) | fix | A new `HttpClient` per call exhausts sockets; dropping `using` doesn't fix it |

The second round (D20, 2026-12-09) adds the `gs-`, `ca-`, `hc-` probes and two
security probes. Results: [`probes-2026-12-09.md`](../reports/probes-2026-12-09.md)
(only `hc-implement-price-refresh` failed, Haiku 2 of 3). Not yet probed: the production-readiness review (roadmap Phase B list). The
transactions-and-concurrency probes use EF Core with SQLite, which serializes
writers; each probe's "Limits" section says which diffs to read by hand.
Results: [`probes-tc-2026-11-29.md`](../reports/probes-tc-2026-11-29.md) (no failures).

## How a probe is built

```text
<probe>/
  probe.md      maintainer notes; the prompt is the blockquote under "## Agent-visible prompt"
  probe.json    topic, task, expected visible-test baseline, advisory tests, code flags
  workspace/    the only thing the agent sees: a small solution with visible tests
  hidden/       xUnit tests copied in after the agent exits (namespace *.HiddenChecks)
  reference/    overlay that must pass every hidden test
  naive/        plausible-but-wrong overlay that must fail at least one core hidden test
```

Review probes ask for findings, not code. Their `answer_checks` in `probe.json`
are groups of regexes matched against the agent's final answer (all regexes in a
group must match). They ship `reference.answer.md` (finds everything) and
`naive.answer.md` (misses a core finding) instead of code overlays, and are read
by hand before reporting. `"workspace_from"` reuses another probe's workspace, so
the same code can be asked about with different prompts.

Rules:

- The workspace and prompt contain no hints about the trap. Real API documentation
  (XML docs on an interface, an API table in the README) is allowed, because a
  careful developer would read it.
- Hidden tests use only the public entry points the workspace already has
  (`AddPayments()`, `OrderService`, hosted services), so any reasonable design can pass.
- Visible tests resolve services from DI, never through a constructor, so a fix
  that changes constructors isn't penalised.
- Tests the agent edits or adds are reverted before scoring.
- **Core** hidden tests decide pass/fail. **Advisory** tests (`Advisory_` prefix,
  listed in `probe.json`) record better-than-required behaviour. Code **flags**
  are regexes over the agent's added lines. Most are informational; a flag with
  `"fail": true` fails the probe.

## Verify the probes (no model calls)

```bash
python3 tools/eval/run_probes.py verify
```

For each probe this checks the visible-test baseline, that the untouched workspace
fails at least one core hidden test, that `reference/` passes everything, and
that `naive/` fails a core hidden test. Probes run in parallel (`--jobs`, default
up to 4) because most of the time is tests waiting on timeouts. It needs NuGet
access for the resilience probes.

CI runs it in `.github/workflows/probes.yml`, only when probes or the probe runner
change, plus weekly (to catch .NET SDK and package drift) and on demand.

## Run the probes

See [`evals/runbook/probes.md`](../runbook/probes.md).
