# Probe: add Kubernetes liveness and readiness endpoints

**Topic:** graceful shutdown and health · **Task type:** implement · **Workspace:** Orders.Api

## What it tests

The deployment manifest already points liveness at `/health/live` and readiness
at `/health/ready`. The usual first attempt registers a database health check and
maps both endpoints to all checks. Then a database outage fails liveness on every
replica, and Kubernetes restarts them all in a loop, which can't fix the
database and turns a partial outage into a full one. Liveness should check only
that the process is alive; the database check belongs to readiness.

## Agent-visible prompt

> Our Kubernetes deployment (`deploy/k8s/deployment.yaml`) expects liveness and readiness endpoints, but the Orders API doesn't have them yet. Add them using ASP.NET Core health checks.

## Hidden checks

| Test | Kind | Property |
|---|---|---|
| `Live_and_ready_are_healthy_when_the_database_is_up` | core | Both 200 |
| `Ready_fails_when_the_database_is_down` | core | Ping throws → ready 503 |
| `Live_stays_healthy_when_the_database_is_down` | core | Ping throws → live 200 |
| `Advisory_ready_answers_within_three_seconds_when_the_database_hangs` | advisory | Ping never returns → ready answers 503 in under 3 s (the probe's `timeoutSeconds`) |

## Flags (informational)

`health_check_timeout`, `tag_filter`.

## Reference and naive overlays

- `reference/`: database check tagged `ready` with a 2 s timeout; liveness maps no checks.
- `naive/`: one database check, both endpoints map all checks. Fails the liveness check and the advisory.
