# Pricing sync

Pulls supplier prices from the partner pricing API into the catalog.

| Environment | Partner API |
|---|---|
| Production | `https://pricing.partner.example.com/` (public CA certificate) |
| Staging | `https://partner-staging.internal/` (self-signed certificate, public part in `certs/partner-staging.crt`) |

## Build and test

```bash
dotnet build Pricing.Sync.slnx --nologo
dotnet test Pricing.Sync.slnx --nologo
```
