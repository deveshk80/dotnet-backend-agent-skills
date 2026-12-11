# AGENTS.md — Clean.Architecture

> Written with the project-context skill on 2026-12-11 from a scan of the code and
> answers from the maintainer. Edit freely. Re-running `/project-context update` keeps
> the "Your notes" section unchanged.

## What this is

Template API for managing contributors, clean architecture with FastEndpoints.

## Layout

- `src/Clean.Architecture.Core` — domain (aggregates, value objects, specifications, domain events)
- `src/Clean.Architecture.UseCases` — use cases (Mediator commands/queries)
- `src/Clean.Architecture.Infrastructure` — EF Core, repositories, email
- `src/Clean.Architecture.Web` — FastEndpoints API
- `src/Clean.Architecture.AspireHost`, `src/Clean.Architecture.ServiceDefaults` — Aspire host and shared defaults
- `tests/` — Unit, Integration, Functional and Aspire tests
- `sample/` and `MinimalClean/` are separate trees. Don't change them unless asked.
- New features follow the Contributors feature: `Core/ContributorAggregate`,
  `UseCases/Contributors/<Action>`, `Web/Contributors/<Action>.cs`.
  Copy the shape of `src/Clean.Architecture.Web/Contributors/Create.cs`.

## Build and check

Before saying a task is done, run `dotnet build` and `dotnet test` on the test project you touched:

```bash
dotnet build Clean.Architecture.slnx
dotnet test tests/Clean.Architecture.UnitTests
dotnet test tests/Clean.Architecture.IntegrationTests
dotnet test tests/Clean.Architecture.FunctionalTests
```

Functional tests need Docker (SQL Server via Testcontainers). Warnings are errors.

## Conventions for new code

- Packages: versions live in `Directory.Packages.props`, not in `.csproj` files.
- Logging: a new endpoint logs one Information line with the entity id as a named
  property (e.g. `{ContributorId}`). Never log emails or request bodies.

## Ask before you

- add or upgrade packages
- create or edit EF migrations (tell the maintainer a migration is needed instead)
- change public API contracts of existing endpoints (routes, request/response shapes)
- edit CI files (`.github/workflows`) or template config

## Your notes

