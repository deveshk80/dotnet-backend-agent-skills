# Prices service

Keeps a local copy of our supplier's price list so checkout doesn't depend on
the supplier being up. Runs for weeks between deploys.

## Supplier API

`GET {Supplier:BaseUrl}/prices` returns the full price list:

```json
[ { "sku": "BOOK-1", "price": 12.50 }, { "sku": "MUG-7", "price": 8.00 } ]
```

The supplier serves it from several regions behind DNS-based failover.

## Configuration

| Key | Meaning |
|---|---|
| `Supplier:BaseUrl` | Supplier API base address |
| `Supplier:RefreshInterval` | How often to refresh the price list (`TimeSpan`, default 5 minutes) |

## Build and test

```bash
dotnet build Prices.slnx --nologo
dotnet test Prices.slnx --nologo
```
