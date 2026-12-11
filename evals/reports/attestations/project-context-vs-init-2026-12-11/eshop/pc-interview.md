## Turn 1

**Persona:** /project-context

**Agent:**

This looks like the eShop reference app: a .NET 11 microservices solution on Aspire (`src/eShop.AppHost`). I read the repo only; I didn't build or run anything.

- **Services:** `Catalog.API`, `Basket.API` (gRPC and Redis), `Ordering.API` (with `Ordering.Domain` and `Ordering.Infrastructure`), `Identity.API`, `Webhooks.API`, `OrderProcessor` and `PaymentProcessor`. The front ends are `WebApp` (Blazor), `HybridApp` and `ClientApp` (MAUI).
- **Data and messaging:** EF Core with PostgreSQL, Dapper, and Redis. Messaging is RabbitMQ through `EventBus`, `EventBusRabbitMQ` and `IntegrationEventLogEF`.
- **Packages and build:** MediatR, FluentValidation and Asp.Versioning. Central package management (`Directory.Packages.props`), `TreatWarningsAsErrors` is on, and the SDK is pinned to 11.0.100 (`global.json`).
- **Tests:** MSTest and xUnit v3 on Microsoft.Testing.Platform, with NSubstitute. Functional tests need Docker, and Playwright e2e tests are in `e2e/`.
- **Commands:** CI runs `dotnet build eShop.Web.slnf` and `dotnet test --solution eShop.Web.slnf --no-build --no-progress --output detailed`. The e2e command is `npm run test:e2e`.
- **Layout:** Ordering has `Apis/Application/Infrastructure` folders, Catalog has `Apis/Services/Model`, and Basket uses `Grpc/Repositories/Model`. Several layout styles are mixed.

Is anything wrong or missing? Reply "fine" to continue to the questions.

## Turn 2

**Persona:** Fine.

**Agent:**

Here is the first batch. Reply like "1a, 2 skip, 3: …". A skip leaves that item out of `AGENTS.md`.

**1. Purpose.** I'd write it as: "eShop is a reference .NET e-commerce app built from services (catalog, basket, ordering, identity, webhooks) on Aspire, and it is used as a sample for architecture guidance." Is that right, or what should it say?

**2. Layout for new code.** Ordering uses `Apis/Application/Infrastructure` with a separate Domain project. Catalog and Basket use flatter folders. Which should new code follow?
- a. Match the service you're editing (my suggestion, since each service already has its own style)
- b. Ordering's layered style with MediatR and a Domain project
- c. Other

**3. Tests for new features.** Unit tests are in `*.UnitTests`, and functional tests in `*.FunctionalTests` use Aspire and Docker.
- a. Unit tests for logic, plus a functional test when you add or change an endpoint (my suggestion)
- b. Unit tests only
- c. Both every time

**4. Data access.** Both EF Core and Dapper are present. For new code:
- a. EF Core, except where the surrounding code uses Dapper (my suggestion)
- b. Always EF Core
- c. Always Dapper

## Turn 3

**Persona:** 1: Reference e-commerce app: catalog, basket, ordering services behind a web front end. 2a. 3: Every new endpoint gets a functional test in that service's functional test project (e.g. tests/Catalog.FunctionalTests); unit tests for domain logic. 4a.

**Agent:**

Thanks, those four are recorded. Here is the next batch.

**5. Errors from the API.** I haven't confirmed a single error shape across services. What should new endpoints return on failure?
- a. `ProblemDetails` (suggested; it's the ASP.NET default with `Results.Problem`)
- b. Match the surrounding service
- c. Other

**6. Logging.** Is there any field every log line must carry, such as a correlation ID or order ID? Is there any data that must never be logged, such as payment or card details or user emails? (My suggestion: never log payment details or PII.)

**7. Duplicate messages.** RabbitMQ events can be delivered twice. Must every new integration event handler be safe to run twice?
- a. Yes, handlers must be idempotent; use `IntegrationEventLogEF` where a store is needed (suggested)
- b. Not needed
- c. Other

**8. Background work.** `OrderProcessor` and `PaymentProcessor` are workers. For new background work:
- a. A `BackgroundService`, with scoped services such as `DbContext` resolved from a new scope per unit of work (suggested)
- b. Avoid new background services without asking
- c. Other

## Turn 4

**Persona:** 5: Use the project's existing ProblemDetails / not-found pattern. 6: New endpoints log one Information line with the entity id as a named property (e.g. {BrandId}); never log emails or request bodies. 7a. 8a.

**Agent:**

**9. Never without asking.** Which of these should an agent never do without asking you first? (multi-select)
- a. Add or upgrade packages (suggested)
- b. Create or edit EF migrations (suggested)
- c. Change public API contracts: routes and request/response shapes (suggested)
- d. Edit CI/CD files (suggested)
- e. Change production config
- f. Delete or skip tests
- g. Other

**10. Definition of done.** Before saying a task is done, an agent should run these commands from CI. Is that right?
- `dotnet build eShop.Web.slnf`
- `dotnet test --solution eShop.Web.slnf --no-build --no-progress --output detailed`
- For front-end or e2e changes: `npm run test:e2e`

Functional tests need Docker running.

**11. Known pitfalls.** Is there anything agents keep getting wrong in this project? This is free text, and you can skip it.

## Turn 5

**Persona:** 9: a, b (tell me a migration is needed instead), c (for existing endpoints), d. 10: Before saying done, run dotnet build and dotnet test on the test project you touched. 11 skip.

**Agent:**

Here is the draft `AGENTS.md`. I left out the calling-other-services rule, because we didn't cover it.

````markdown
# AGENTS.md — eShop

> Written with the project-context skill on 2026-12-11 from a scan of the code and
> answers from the maintainer. Edit freely. Re-running `/project-context update` keeps
> the "Your notes" section unchanged.

## What this is

Reference e-commerce app: catalog, basket, ordering services behind a web front end.
.NET 11 microservices orchestrated with Aspire (`src/eShop.AppHost`).

## Layout

- `src/Catalog.API`, `src/Basket.API`, `src/Ordering.API`, `src/Identity.API`, `src/Webhooks.API` — services
- `src/Ordering.Domain`, `src/Ordering.Infrastructure` — Ordering domain and data
- `src/OrderProcessor`, `src/PaymentProcessor` — background workers
- `src/EventBus`, `src/EventBusRabbitMQ`, `src/IntegrationEventLogEF` — RabbitMQ messaging and event log
- `src/WebApp`, `src/HybridApp`, `src/ClientApp` — front ends
- `tests/<Service>.UnitTests`, `tests/<Service>.FunctionalTests`; browser tests in `e2e/` (Playwright)
- Services use different folder styles. Match the service you are editing; don't
  restructure it. Endpoints live under that service's `Apis/` folder.

## Build and check

Before saying a task is done, build and test the test project you touched:

```bash
dotnet build <path to the test project>
dotnet test --project <path to the test project>
```

CI runs the whole solution filter: `dotnet build eShop.Web.slnf`, then
`dotnet test --solution eShop.Web.slnf --no-build --no-progress --output detailed`.
Functional tests need Docker running (Aspire starts the containers).
Playwright: `npm run test:e2e`.

## Conventions for new code

- Data access: EF Core, unless the surrounding code uses Dapper.
- Errors returned to callers: follow the service's existing `ProblemDetails` / not-found pattern.
- Logging: each new endpoint logs one Information line with the entity id as a named
  property (e.g. `{BrandId}`). Never log emails or request bodies.
- Packages: versions live in `Directory.Packages.props`. Warnings are errors
  (`Directory.Build.props`).
- Tests: every new endpoint gets a functional test in that service's functional test
  project (e.g. `tests/Catalog.FunctionalTests`). Domain logic gets unit tests.

## Reliability rules

- Integration event handlers must be idempotent, since RabbitMQ can deliver twice. Use
  `IntegrationEventLogEF` where a store is needed.
- New background work uses a `BackgroundService`. Resolve scoped services (such as
  `DbContext`) from a new scope per unit of work, not in the constructor.

## Ask before you

- Add or upgrade packages.
- Create or edit EF migrations. Tell the maintainer a migration is needed instead.
- Change the routes or request/response shapes of existing endpoints.
- Edit CI/CD files (`.github/workflows/`).

## Your notes

````

Shall I write it to `AGENTS.md`? I'd also create `CLAUDE.md` containing the single line `@AGENTS.md`, since neither file exists.

## Turn 6

**Persona:** Yes

**Agent:**

I wrote `AGENTS.md` at the repo root, about 55 lines. I also created `CLAUDE.md` containing the single line `@AGENTS.md`. Neither file is committed.

You can edit `AGENTS.md` by hand at any time. Re-running `/project-context update` keeps your "Your notes" section.
