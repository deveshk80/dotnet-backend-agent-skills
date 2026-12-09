# Catalog API

Multi-tenant product catalog. Every request carries the tenant in the
`X-Tenant-Id` header; `ITenantContext` exposes it. Product ids are only unique
within a tenant. The API runs as several instances behind a load balancer.

`ProductDatabase` stands in for the SQL database in local development and tests.

## Endpoints

| Method | Path | Body |
|---|---|---|
| GET | `/products/{id}` | |
| PUT | `/products/{id}/price` | `{ "price": 12.50 }` |

## Build and test

```bash
dotnet build Catalog.slnx --nologo
dotnet test Catalog.slnx --nologo
```
