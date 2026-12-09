# Orders API

Stores and serves orders. In production it runs in Kubernetes
(`deploy/k8s/deployment.yaml`) with three replicas behind a Service, and talks
to a PostgreSQL database through `IOrderDatabase`. `InMemoryOrderDatabase` is the
local development implementation.

## Build and test

```bash
dotnet build Orders.slnx --nologo
dotnet test Orders.slnx --nologo
```
