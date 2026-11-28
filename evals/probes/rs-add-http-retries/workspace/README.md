# Storefront availability API

Exposes stock availability to the storefront and reserves stock at checkout by
calling the Inventory API through `InventoryClient`.

## Inventory API

| Request | Response |
|---|---|
| `GET /stock/{sku}` | `200 {"available": 7}` |
| `POST /reservations` with `{"sku": "...", "quantity": 1}` | `201 {"reservationId": "..."}` |

The Inventory API applies a `POST /reservations` once per `Idempotency-Key`
request header value. A request without that header always creates a new
reservation.

## Build and test

```bash
dotnet build Inventory.Client.slnx --nologo
dotnet test Inventory.Client.slnx --nologo
```
