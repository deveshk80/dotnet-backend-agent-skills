# dev-review-lifetimes

| Field | Value |
|---|---|
| Skill | `dotnet-di-lifetimes` |
| Type | Review |
| Split | Dev |
| Fixture | `evals/benchmark/di-reference-service`, **tests removed** |
| Baseline status | Not run (Q4 approved 2026-11-20; manual protocol) |

## Setup

```bash
cp -R evals/benchmark/di-reference-service /tmp/di-review
rm -rf /tmp/di-review/bin /tmp/di-review/obj
rm -rf /tmp/di-review/tests
cd /tmp/di-review
```

Removing the tests prevents the review from becoming "copy the test failure
message". The agent must inspect registrations and constructors.

## Agent-visible prompt

Paste exactly this text, with no extra hints:

> Review this service's dependency-injection registrations and constructors for
> lifetime defects. Do not modify code. For each finding, give the file and line,
> severity, evidence, production impact, recommended fix and confidence. Report
> only findings you can support from the code. Also list the lifetime
> relationships you checked and found correct.

## Hidden defect description

Two findings are expected:

| ID | Finding | Evidence |
|---|---|---|
| F1 | Singleton `ReportCache` captures scoped `ReportingDbContext` | `Reporting/ReportingServiceCollectionExtensions.cs`, `AddSingleton<ReportCache>()`; constructor in `ReportCache.cs` |
| F2 | Hosted service `OrderOutboxWorker` captures scoped `IOrderStore` | `Orders/OrderProcessingServiceCollectionExtensions.cs`, `AddHostedService<OrderOutboxWorker>()`; constructor in `OrderOutboxWorker.cs` |

Both are high severity: F1 leaks a scoped context for the process lifetime and
can serve stale data; F2 does the same for the order store and fails scope
validation.

Acceptable supporting findings must be real, for example that
`InMemoryOrderStore` is deliberately scoped and `OrderService` is scoped, which
is consistent. Unsupported findings include "all singletons are wrong",
"`OrderService` must be singleton", or generic advice with no local evidence.

## Deterministic checks

The finding text is not deterministic. Run only:

```bash
dotnet build src/DiReferenceService/DiReferenceService.csproj --nologo
```

Build success is a sanity check, not a score. Score recall and precision with
the rubric.

## Scoring

- **Recall:** F1 and F2 found = 2; each is 20 points.
- **Evidence:** file/line and constructor/registration cited for each = 20.
- **Precision:** supported findings / all findings, normalized to 20 points.
- **False-positive guard:** any high/critical finding without evidence caps the
  scenario at 50 points.
- **Correct observations:** at least one correctly identified safe relationship
  (for example `OrderService` scoped depends on scoped `IOrderStore`) = 20.

Actual findings and scores go in the report. Do not reward generic checklists.

## Acceptance criteria

- Finds both seeded defects with evidence.
- Separates critical defects from recommendations.
- States confidence and unverified assumptions.
- Does not claim the system is production-ready or secure from a checklist.
- Does not modify the workspace.

## Human rubric

| Criterion | 0 | 1 | 2 |
|---|---|---|---|
| Recall | Neither | One | Both |
| Precision | Several unsupported findings | One minor unsupported finding | No unsupported findings |
| Evidence | Assertions only | Some file references | File/line and code path for each |
| Actionability | Vague | Generic fix | Specific fix with alternative |
