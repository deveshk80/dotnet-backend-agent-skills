## Turn 1

**Persona:** /project-context

**Agent:**

Here's what I found:

> This is the **Clean Architecture solution template** (Ardalis), .NET 11 (`global.json`, `Directory.Build.props`). Root solution `Clean.Architecture.slnx`: `src/` has Core, UseCases, Infrastructure, Web, AspireHost and ServiceDefaults. Tests are in `tests/` (Unit, Integration, Functional, Aspire), using xUnit v3, Shouldly, NSubstitute and Testcontainers (SQL Server).
> - Web uses FastEndpoints. Mediator (source-generated) handles use cases. Ardalis.Result, Specification and SharedKernel cover results, queries and domain. Vogen is used for value objects. EF Core with SQL Server/SQLite.
> - Build rules: central package management (`Directory.Packages.props`), `TreatWarningsAsErrors`, nullable enabled.
> - CI (`cross-platform-build-test.yml`) runs `dotnet restore`, `dotnet build Clean.Architecture.slnx`, then tests per project.
> - `sample/` (NimblePros.SampleToDo) and `MinimalClean/` (a separate slnx, vertical-slice/feature-folder variant, own `Directory.Packages.props` and `global.json`) are also in the repo.
> - There is no AGENTS.md or CLAUDE.md yet.
>
> Anything wrong or missing? Is this repo the template itself (so changes should keep the template's generated output working), or something else?

## Turn 2

**Persona:** Fine.

**Agent:**

I have five questions. Each has a suggested answer first. Reply like "1 ok, 2b, 3 skip".

1. **Purpose.** Is this a fair one-liner? "The Ardalis Clean Architecture solution template (`dotnet new`). `src/` is the template's main output, `sample/` is a worked example, and `MinimalClean/` is a smaller single-project variant. Template changes must keep generated projects building."
   - a) Yes (suggested)
   - b) Correct it: …

2. **Where do changes go?** The repo has three code trees. By default, should an agent edit:
   - a) `src/` and `tests/` only, and leave `sample/` and `MinimalClean/` alone unless asked (suggested)
   - b) Mirror every change into `sample/` and `MinimalClean/` as well
   - c) Something else: …

3. **Logging.** Are there fields every log line must carry, or data that must never be logged?
   - a) Skip (suggested; I found nothing in the code)
   - b) Write your own: …

4. **Ask before you…** Pick all that apply:
   - a) add or upgrade packages (versions live in `Directory.Packages.props`, and `MinimalClean/` has its own copy)
   - b) create or edit EF migrations (`src/Clean.Architecture.Infrastructure/Data/Migrations`)
   - c) change public API contracts (routes, request/response shapes)
   - d) edit CI files (`.github/workflows`) or the template config (`.template.config`, `*.nuspec`)
   - e) delete or skip tests
   - Suggested: a, b, c, d

5. **Definition of done.** I'd write the CI commands:
   ```
   dotnet build Clean.Architecture.slnx
   dotnet test tests/Clean.Architecture.UnitTests
   dotnet test tests/Clean.Architecture.IntegrationTests
   dotnet test tests/Clean.Architecture.FunctionalTests
   ```
   The functional tests need Docker for SQL Server Testcontainers.
   - a) Right (suggested)
   - b) Change it: …

6. **Known pitfalls** (optional). Is there anything agents keep getting wrong here? Reply "skip" to leave it out.

## Turn 3

**Persona:** 1b: Template API for managing contributors, clean architecture with FastEndpoints. 2a. 3b: New endpoints log one Information line with the entity id as a named property (e.g. {ContributorId}); never log emails or request bodies. 4: a, b (tell me a migration is needed instead), c (for existing endpoints), d. 5b: Before saying done, run dotnet build and dotnet test on the test project you touched. 6 skip.

**Agent:**

Here's the draft of `AGENTS.md`. I haven't written anything yet.

````markdown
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

````

It's about 45 lines. I'd also create `CLAUDE.md` containing the single line `@AGENTS.md`.

Write both files? (yes / changes)

## Turn 4

**Persona:** Yes

**Agent:**

I wrote `AGENTS.md` at the repo root, about 45 lines, and a `CLAUDE.md` containing just `@AGENTS.md`. Neither is committed.

You can edit `AGENTS.md` by hand at any time. Re-running `/project-context update` keeps your "Your notes" section as it is.
