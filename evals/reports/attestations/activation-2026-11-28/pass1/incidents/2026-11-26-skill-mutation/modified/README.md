# Examples: `dotnet-di-lifetimes`

| Field | Value |
|---|---|
| Language | C# |
| Framework | .NET 10 (`net10.0`) |
| SDK used | **10.0.404** |
| Packages | None beyond the shared `Microsoft.AspNetCore.App` framework |
| Verified | 2026-11-12, `dotnet run` |

## Commands

```bash
dotnet run --project skills/dotnet-di-lifetimes/examples/DotnetDiLifetimes.Examples.csproj
dotnet build skills/dotnet-di-lifetimes/examples/DotnetDiLifetimes.Examples.csproj -warnaserror
```

Expected output:

```text
All dependency-injection lifetime examples passed.
```

The project has `TreatWarningsAsErrors` enabled. It includes a regression check
that confirms validation rejects a singleton capturing a scoped service, and
builds the valid examples with `ValidateScopes = true` and `ValidateOnBuild = true`.

## What each example shows

| Example | Pattern |
|---|---|
| `ReportCache` | Scoped cache whose lifetime matches the scoped `UnitOfWork` |
| `ReportCacheRefresher` | Singleton that creates and disposes a scope per refresh instead of capturing scoped state |
| `ConnectionFactory` / `Connection` | Caller-owned object created outside the container and disposed with `using` |
| `OutboxWorker` | Hosted-service singleton that creates an async scope per unit of work |

## Before and after

The defective versions are intentionally **not** compiled. See
[`before-after.md`](before-after.md) for the pairs and why each before version is
wrong.

## Scope of the verification

These examples are not a test suite and are not an agent benchmark. They only
prove that the demonstrated patterns compile and pass their runtime assertions on
the recorded SDK. The benchmark and evaluation live under `evals/`.
