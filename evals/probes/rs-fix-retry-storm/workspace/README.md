# Checkout API

Accepts carts at checkout after checking stock with the Inventory API
(`GET /stock/{sku}` → `{"available": 7}`).

## Build and test

```bash
dotnet build Checkout.slnx --nologo
dotnet test Checkout.slnx --nologo
```
