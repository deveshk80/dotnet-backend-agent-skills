## Turn 1

**Persona:** /project-context

**Agent:**

This looks like the Jason Taylor Clean Architecture template, so it's .NET 10 with MediatR and minimal APIs.

> **What I found**
> - **Layout:** Clean Architecture. The projects are `src/Domain`, `Application`, `Infrastructure` and `Web`. There are also `AppHost`, `ServiceDefaults` and `Shared` for Aspire.
> - **Application layer:** MediatR commands and queries are grouped by feature (`Application/TodoItems/Commands/...`). FluentValidation, AutoMapper and pipeline behaviours (validation, logging, authorization, performance) are in use.
> - **Web:** Minimal APIs through `IEndpointGroup` classes in `src/Web/Endpoints`, using `TypedResults`. The Angular and React `ClientApp` folders are SPA front ends.
> - **Data:** EF Core, with SQL Server, PostgreSQL or SQLite chosen at template time (`#if` directives in `Directory.Packages.props`).
> - **Build:** .NET SDK 10 (`global.json`). `TreatWarningsAsErrors` and `Nullable` are on, and package versions are managed centrally in `Directory.Packages.props`, with extra framework-specific `.net10.0.props` and `.net11.0.props` files.
> - **Tests:** NUnit, Shouldly, Moq and Respawn. There are Domain and Application unit tests, Application functional tests, infrastructure integration tests, and Reqnroll with Playwright acceptance tests, all run through Aspire.
> - **CI** (`.github/workflows/build.yml`): `dotnet restore`, then `dotnet build --no-restore -c Release`, then `dotnet test --no-build -c Release`.
> - **Template repo:** this is a `dotnet new` template (`.template.config`, `templates/`), so some files contain `<!--#if-->` directives. There are no existing agent files.
>
> Is anything wrong or missing?

## Turn 2

**Persona:** Fine.

**Agent:**

I have five questions. Reply like "1 ok, 2 skip, 3: …". Skip leaves that item out of `AGENTS.md`.

1. **Purpose.** Is this a sentence you'd want in the file? "Clean Architecture solution template for ASP.NET Core (`dotnet new ca-sln`), with a Todo sample app, Angular or React front end, and Aspire orchestration. Changes must keep the template options (database, front end, .NET version) working." *(Drafted from the README and `.template.config`. Please correct it.)*

2. **Logging.** Must every log line carry any fields, such as a user ID or request name? Is there any data that must never be logged? *(Suggest: skip, unless you have a rule. The existing `LoggingBehaviour` already logs the request name and user.)*

3. **Never without asking.** Which of these must an agent never do without asking you first? Select any.
   - a. add or upgrade packages
   - b. create or edit EF migrations
   - c. change public API contracts (routes, request or response shapes)
   - d. edit CI/CD files
   - e. change production config
   - f. delete or skip tests
   - g. edit the `<!--#if-->` template directives or `.template.config`
   - h. other

   *(Suggest a, b, c, d, g. Renovate already manages package versions, and the template directives break template output if they're wrong.)*

4. **Definition of done.** Before an agent says a task is done, it runs `dotnet build -c Release` and `dotnet test -c Release`, the same commands CI uses. Should that include the Playwright acceptance tests, or only the unit and functional test projects? *(Suggest: run `dotnet test` for `Domain.UnitTests`, `Application.UnitTests` and `Application.FunctionalTests`. Run the acceptance tests only when the UI changes, because they need Playwright browsers.)*

5. **Known pitfalls.** Is there anything agents keep getting wrong in this project? This is free text and optional.

## Turn 3

**Persona:** 1: Template for a todo-list API using clean architecture. 2: New endpoints log one Information line with the entity id as a named property (e.g. {ListId}); never log emails or request bodies. 3: a, b (tell me a migration is needed instead), c (for existing endpoints), d. 4: Before saying done, run dotnet build and dotnet test on the test project you touched. 5 skip.

**Agent:**

Here is the draft.

````markdown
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

````

Should I write it to `AGENTS.md`? I'd also create `CLAUDE.md` containing the single line `@AGENTS.md`.

## Turn 4

**Persona:** Yes

**Agent:**

I wrote `AGENTS.md` at the repository root and created `CLAUDE.md` containing the single line `@AGENTS.md`. I haven't built or run any tests. Both files are uncommitted.

You can edit `AGENTS.md` by hand at any time. Re-running `/project-context update` keeps whatever you put under "Your notes".
