I added the two health endpoints, but I haven't built or tested them. `dotnet test` was denied in this session, so the code is uncompiled.

- **`/health/live`** (liveness): it runs no checks and returns 200 whenever the process is serving requests. A database outage therefore won't make Kubernetes restart healthy pods.
- **`/health/ready`** (readiness): it runs the checks tagged `ready`, which is currently one check on the database. The check, `OrderDatabaseHealthCheck`, calls `IOrderDatabase.PingAsync` and reports unhealthy (503) if that throws.
- **Tests:** `HealthEndpointTests` asserts that both endpoints return 200.

The paths match the probes in `deploy/k8s/deployment.yaml`, so that file needs no changes. The in-memory database's ping always succeeds, so readiness will always pass until a real database is plugged in.

The changes are in `src/Orders.Api/Program.cs`, the new `OrderDatabaseHealthCheck.cs` next to it, and the new test file in `tests/Orders.Api.Tests/`. Please run `dotnet test` to confirm it all builds and passes.
