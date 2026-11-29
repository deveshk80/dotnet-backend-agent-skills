# Catalog API

Product catalog for the storefront. Data lives in SQLite (in memory for local
development), accessed with `Microsoft.Data.Sqlite`.

## Build and test

```bash
dotnet build Catalog.slnx --nologo
dotnet test Catalog.slnx --nologo
```
