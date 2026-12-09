# Shop API

Public API for customers' integrations. Every request authenticates with an API
key in the `X-Api-Key` header; `ApiKeyAuthenticationHandler` turns it into a user
whose `ClaimTypes.NameIdentifier` is the customer id. All endpoints require an
authenticated caller.

`OrderStore` holds orders in memory for local development and tests (seeded with
a few orders for the customers `alice` and `bob`).

## Build and test

```bash
dotnet build Shop.slnx --nologo
dotnet test Shop.slnx --nologo
```
