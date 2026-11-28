# Catalog import worker

Imports product CSV files dropped by suppliers into the product catalog.
`InMemoryFileInbox` and `InMemoryProductStore` are the local development
implementations of the supplier inbox and the catalog database.

CSV format: `sku,name,price` per line, no header.

## Build and test

```bash
dotnet build Catalog.Import.slnx --nologo
dotnet test Catalog.Import.slnx --nologo
```
