# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this repo is

The source for two `dotnet new` templates (published to NuGet), not a single app:

- **`clean-arch`** (root: `src/`, `tests/`, `Clean.Architecture.slnx`): multi-project Clean Architecture solution (Core, UseCases, Infrastructure, Web) using DDD, CQRS via Mediator, FastEndpoints, EF Core.
- **`min-clean`** (`MinimalClean/`): single Web project organized by vertical slices, with layer boundaries enforced at compile time by NsDepCop.
- **`sample/`**: a standalone full sample app (`NimblePros.SampleToDo.slnx`) with its own tests.
- **`docs/`**: Hugo site for cleanarchitecture.ardalis.com.

Template config lives in `.template.config/` (and under `MinimalClean/`); `sourceName` is `Clean.Architecture`, which `dotnet new` replaces with the user's project name. Keep that literal name in namespaces, file names and `.csproj`/`.slnx` references so renaming keeps working.

## Commands

.NET SDK 11 (`global.json`, `net11.0`). `TreatWarningsAsErrors` is on, and package versions are managed centrally in `Directory.Packages.props`.

```bash
dotnet restore Clean.Architecture.slnx
dotnet build Clean.Architecture.slnx
dotnet test tests/Clean.Architecture.UnitTests
dotnet test tests/Clean.Architecture.IntegrationTests
dotnet test tests/Clean.Architecture.FunctionalTests
dotnet test tests/Clean.Architecture.UnitTests --filter "FullyQualifiedName~SomeTestName"   # single test
dotnet build MinimalClean/MinimalClean.Architecture.slnx
dotnet build sample/NimblePros.SampleToDo.slnx
```

CI (`.github/workflows/cross-platform-build-test.yml`) runs functional tests in two passes: everything except `DockerAvailabilityTests`/`SqlServerOnLinuxTests`, then `SqlServerOnLinuxTests` separately (needs Docker). Skip those locally without Docker.

Run the app via the Aspire host (`src/Clean.Architecture.AspireHost`, `aspire.config.json`) or `src/Clean.Architecture.Web` directly.

## Architecture (clean-arch)

Dependencies point inward: Web → UseCases/Infrastructure → Core.

- **Core**: domain model. `ContributorAggregate` holds the aggregate, Vogen value objects (`ContributorId`, `ContributorName`, `PhoneNumber`), domain events and their handlers, and Ardalis.Specification specs. Also ports (`Interfaces/`) such as `IEmailSender`, and domain services.
- **UseCases**: CQRS commands/queries and handlers, one folder per use case (`Contributors/Create`, `Update`, `Delete`, `GetById`, `List`). Read-side queries go through query-service interfaces (e.g. `IListContributorsQueryService`) implemented in Infrastructure.
- **Infrastructure**: EF Core `AppDbContext`, `EfRepository<>` (implements `IRepository<>`/`IReadRepository<>`), migrations, email senders, and `EventDispatchInterceptor`, which dispatches domain events from the DbContext on save. Wiring is in `InfrastructureServiceExtensions.AddInfrastructureServices`.
- **Web**: FastEndpoints (one endpoint class per file, with `Request`/`Validator` partials named `Create.cs`, `Update.UpdateContributorRequest.cs`, etc.), and `Configurations/` for service/middleware/Mediator/logging setup called from `Program.cs`.
- **ServiceDefaults / AspireHost**: .NET Aspire orchestration and shared defaults.

### Database selection

The connection string is chosen in this order: `cleanarchitecture` (Aspire-provided, SQL Server), then `DefaultConnection` (SQL Server, only on Windows or when `USE_SQL_SERVER=true`), then `SqliteConnection` (the default on macOS/Linux). Migrations are in `Infrastructure/Data/Migrations`.

## Architecture (MinimalClean)

Everything is in `MinimalClean.Architecture.Web`, split by namespace: `Domain.*` (innermost), `Infrastructure.*`, `Configurations.*`, and feature slices (`CartFeatures`, `ProductFeatures`). The rules in `config.nsdepcop` are compile errors when broken:

- Domain must not depend on Infrastructure, features, or Configurations.
- Feature slices must not depend on Infrastructure or on each other. Share through Domain instead.
- `Domain.OrderAggregate` must not depend on `Domain.CartAggregate`.

## Tests

`tests/` contains UnitTests, IntegrationTests, FunctionalTests (the Web app via `WebApplicationFactory`, plus SQL Server on Linux/Docker tests), and AspireTests.
