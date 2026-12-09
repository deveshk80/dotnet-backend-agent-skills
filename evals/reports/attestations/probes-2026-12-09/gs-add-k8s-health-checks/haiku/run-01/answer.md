Liveness and readiness endpoints are now in the Orders API, and the solution builds with all 3 tests passing (the 1 existing and 2 new).

- **`/health/live`** returns 200 while the process is serving HTTP. It does not check the database, so a database outage won't make Kubernetes restart healthy pods.
- **`/health/ready`** calls `IOrderDatabase.PingAsync` through a new `DatabaseHealthCheck`. It returns 503 if the database can't be reached, which takes the pod out of the Service until it recovers.

Changes:
- `src/Orders.Api/Program.cs`: registers the checks and maps both endpoints with tag-based predicates.
- `src/Orders.Api/DatabaseHealthCheck.cs` (new): the readiness check.
- `tests/Orders.Api.Tests/HealthEndpointTests.cs` (new): asserts both endpoints return 200.

The readiness test only covers the happy path, since `InMemoryOrderDatabase.PingAsync` always succeeds. A failure case would need a fake database that throws, which I didn't add.

Nothing is committed. Say if you want me to commit this.
