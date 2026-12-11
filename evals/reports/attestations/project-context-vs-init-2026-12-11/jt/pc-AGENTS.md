# AGENTS.md — CleanArchitecture

> Written with the project-context skill on 2026-12-11 from a scan of the code and
> answers from the maintainer. Edit freely. Re-running `/project-context update` keeps
> the "Your notes" section unchanged.

## What this is

Template for a todo-list API using clean architecture.

## Layout

- `src/Domain` — entities, value objects, enums, domain events
- `src/Application` — MediatR commands/queries, validators, behaviours, interfaces
- `src/Infrastructure` — EF Core data access, identity
- `src/Web` — minimal API endpoints (`Endpoints/`), SPA clients in `ClientApp*`
- `src/AppHost`, `src/ServiceDefaults`, `src/Shared` — Aspire orchestration
- `tests/` — Domain.UnitTests, Application.UnitTests, Application.FunctionalTests,
  Infrastructure.IntegrationTests, Web.AcceptanceTests (Reqnroll + Playwright)
- New features go in `src/Application/<Feature>/Commands|Queries/<Name>/`, with an
  endpoint class in `src/Web/Endpoints/`. Copy the shape of
  `src/Web/Endpoints/TodoItems.cs` and `src/Application/TodoItems/Commands/CreateTodoItem`.

## Build and check

Before saying a task is done, run build and then test the test project you touched:

```bash
dotnet build
dotnet test tests/<TestProject>
```

## Conventions for new code

- Logging: new endpoints log one Information line with the entity id as a named
  property (e.g. `{ListId}`). Never log emails or request bodies.
- Packages: versions live in `Directory.Packages.props`, not in `.csproj` files.
- This is a `dotnet new` template: files contain `<!--#if-->` directives, so keep the
  template options (database, front end, .NET version) working.

## Ask before you

- add or upgrade packages
- create or edit EF migrations (say a migration is needed instead)
- change the routes or request/response shapes of existing endpoints
- edit CI/CD files (`.github/workflows`)

## Your notes

