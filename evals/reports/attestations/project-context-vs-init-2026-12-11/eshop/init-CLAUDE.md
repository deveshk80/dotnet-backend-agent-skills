# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

eShop reference app: a .NET 11 microservices e-commerce sample orchestrated by Aspire. SDK version is pinned in `global.json` (11.0.100). `TreatWarningsAsErrors` is on (`Directory.Build.props`), and NuGet versions are centrally managed in `Directory.Packages.props`.

## Commands

Requires a running container runtime (Docker/Podman) and the Aspire CLI.

- Run everything: `aspire run` (root `aspire.config.json` selects `src/eShop.AppHost`; prints the dashboard URL). Background: `aspire start` / `aspire ps` / `aspire stop`.
- Build/test server code: `dotnet test --solution eShop.Web.slnf` (`eShop.slnx` is the full solution, including MAUI client apps that need the MAUI workload).
- Single project: `dotnet test --project tests/Ordering.UnitTests`; single test: add `--filter-method "*TestName*"` (or `--filter-class`) — this uses the .NET 10+/11 `dotnet test` with Microsoft.Testing.Platform, so verify flags with `dotnet test --help` if unsure.
- Functional tests (`tests/*.FunctionalTests`, `eShop.AppHost.UnitTests`) use the Aspire host to spin up containers, so Docker must be running.
- Playwright e2e (`e2e/`, config `playwright.config.ts`): `npm ci && npx playwright install chromium && npm run test:e2e` (starts the AppHost automatically).
- Optional AI chatbot: `UseFoundry=true aspire run` (needs Azure login/subscription settings via `aspire secret set`; see README).
- Deploy: `aspire deploy` (Azure Container Apps).

## Architecture

`src/eShop.AppHost/AppHost.cs` is the source of truth for the topology: Redis, RabbitMQ (`eventbus`), and Postgres (pgvector image; databases `catalogdb`, `identitydb`, `orderingdb`, `webhooksdb`) plus each service as a project resource with `WithReference`/`WaitFor` wiring. Add or rewire services there. `eShop.ServiceDefaults` holds shared hosting setup (telemetry, health checks, resilience, etc.) used by every service; `src/Shared` has cross-service helpers such as DB migration extensions.

Services:
- **Identity.API** – auth/OIDC provider; other APIs and apps get its URL via `Identity__Url` / `IdentityUrl`.
- **Catalog.API** – product catalog (Postgres + pgvector for AI search).
- **Basket.API** – Redis-backed basket, gRPC.
- **Ordering.API** – CQRS/DDD with MediatR-style commands/queries/behaviors/validators under `Application/`; domain model in **Ordering.Domain**, EF persistence in **Ordering.Infrastructure**. It owns the EF migrations (OrderProcessor waits on it).
- **OrderProcessor / PaymentProcessor** – background workers driven by integration events.
- **Webhooks.API** + **WebhookClient** – webhook subscriptions and sample receiver.
- **WebApp** (Blazor; shared components in **WebAppComponents**) is the storefront; **ClientApp** / **HybridApp** are MAUI clients that reach backends through the YARP `mobile-bff` defined in the AppHost.

Async messaging: services communicate via integration events over RabbitMQ using **EventBus** (abstractions/events) and **EventBusRabbitMQ**; **IntegrationEventLogEF** implements the transactional outbox (events saved with the DB change, then published).

Tests live in `tests/` (unit tests per service, functional tests using AppHost, shared helpers in `tests/Shared`).
