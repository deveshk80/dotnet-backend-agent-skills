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

