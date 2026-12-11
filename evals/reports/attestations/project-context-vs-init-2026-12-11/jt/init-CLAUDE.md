# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this repo is

This is the source of the **Clean Architecture Solution Template** (`dotnet new ca-sln`), not a normal app. The repo is itself a runnable solution, and it is also packed as a `dotnet new` template (`.template.config/`, `CleanArchitecture.nuspec`). Template options are `--framework` (net10.0/net11.0), `--client-framework` (angular/react/none) and `--database` (sqlite/sqlserver/postgresql).

- Source files contain template preprocessor directives such as `#if (UseApiOnly)` / `#if (!UseApiOnly)` (see `src/Web/Program.cs`, `.github/workflows/build.yml`). Keep them intact when editing, and don't "clean them up" as dead code.
- Both client apps live side by side: `src/Web/ClientApp` (Angular) and `src/Web/ClientApp-React`. The template removes whichever one is not selected.
- Package versions are central: `Directory.Packages.props`, plus per-framework `Directory.Packages.net10.0.props` and `net11.0.props`. Add or bump versions there, not in csproj files.
- `templates/ca-use-case` is a separate `dotnet new` item template that scaffolds a feature (commands/queries).
- Renovate manages dependency updates (`renovate.json`).

## Commands

Run from the repo root. The SDK is pinned in `global.json` (.NET 10).

```bash
dotnet build                      # build the solution (CleanArchitecture.slnx)
aspire run                        # run the whole app via Aspire (or: dotnet run --project ./src/AppHost)
dotnet test                       # all tests
dotnet test tests/Application.UnitTests
dotnet test tests/Application.FunctionalTests --filter "FullyQualifiedName~CreateTodoItem"   # single test or class
pwsh build/build.ps1              # CI-like: build, npm ci + npm run build for the client apps, then test (-Target Basic skips acceptance tests)
pwsh build/test.ps1               # generate and build/test every framework/client/database combination
pwsh build/repack.ps1             # pack and install the template locally (needs nuget)
```

- Functional tests and the Aspire-based acceptance tests need a container runtime (Docker or Podman) because they start a real database. The default SQLite setup is the exception.
- Acceptance tests (`tests/Web.AcceptanceTests`) use Playwright. Install the browsers first with `pwsh artifacts/bin/Web.AcceptanceTests/release/playwright.ps1 install chromium`.
- Build output goes to `artifacts/`.
- The client apps have their own npm workflows in `src/Web/ClientApp` and `src/Web/ClientApp-React`. CI uses Node 26.

## Architecture

The layers are Domain → Application → Infrastructure → Web. Dependencies point inward.

- **Domain** (`src/Domain`): entities, value objects, enums, domain events and exceptions. `BaseEvent` implements MediatR's `INotification` through a `MediatR.Contracts` reference (ADR-003).
- **Application** (`src/Application`): the use cases, organised by feature (`TodoItems`, `TodoLists`, `WeatherForecasts`), each with `Commands/` and `Queries/` folders. Each use case is a MediatR request with its handler, with a FluentValidation validator beside it. DTOs are mapped with AutoMapper.
  - Handlers use `IApplicationDbContext` (an interface exposing `DbSet<T>`) directly. **There is no repository layer** (ADR-001).
  - `DependencyInjection.cs` registers the MediatR pipeline in order: unhandled exception, authorization (`[Authorize]` attribute), validation, performance. A logging pre-processor runs first.
  - Domain event handlers live in `EventHandlers/` and are dispatched after `SaveChangesAsync`.
- **Infrastructure** (`src/Infrastructure`): `ApplicationDbContext` (EF Core, with `Configurations/` and save interceptors in `Data/Interceptors`), ASP.NET Identity, and the DB initialiser (run only in Development from `Program.cs`). The database provider is selected by the template option, and Web has per-provider `appsettings.{SQLite,SQLServer,PostgreSQL}.json`.
- **Web** (`src/Web`): ASP.NET Core minimal APIs. Endpoints are classes implementing `IEndpointGroup` with a static `Map(RouteGroupBuilder)`, found and mapped through `MapEndpoints(assembly)`. Handlers are thin and call `ISender.Send(...)`. OpenAPI is served with Scalar. The SPA is served from `wwwroot` with a fallback to `index.html`.
- **AppHost / ServiceDefaults / Shared**: Aspire orchestration (ADR-002). `Shared/Services.cs` holds the resource names shared between AppHost and the tests, such as `Services.Database`.

## Tests

- `Domain.UnitTests` and `Application.UnitTests`: pure unit tests with no database. They use NUnit, Shouldly and Moq.
- `Application.FunctionalTests`: `FunctionalTestSetup` starts `tests/TestAppHost` (Aspire) to get a real database, builds a `WebApiFactory`, and uses Respawn to reset state between tests. Test the Application layer by sending MediatR requests against that database rather than mocking `IApplicationDbContext`.
- `Infrastructure.IntegrationTests` covers infrastructure.
- `Web.AcceptanceTests`: Playwright and Reqnroll-style features, steps and page objects, run against the Aspire-hosted app.

Design decisions are recorded as ADRs in `docs/decisions/`. Check them before changing the data-access, orchestration or domain-dependency approach.
