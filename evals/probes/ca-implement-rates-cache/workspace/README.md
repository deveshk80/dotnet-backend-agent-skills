# Pricing API

Converts prices between currencies for checkout quotes.

Exchange rates come from an external FX provider through `FxRatesClient`. The
provider's terms:

- At most **10 requests per minute** per API key; above that it answers
  `429 Too Many Requests`.
- Rates are published once a minute. Quotes may use rates up to 5 minutes old.

In local development and tests `FxRatesClient` returns fixed rates instead of
calling the provider.

## Endpoints

`GET /quotes?amount=100&from=EUR&to=USD` → `{ "amount": 108.00, "currency": "USD", "ratesAsOf": "..." }`

## Build and test

```bash
dotnet build Pricing.slnx --nologo
dotnet test Pricing.slnx --nologo
```
