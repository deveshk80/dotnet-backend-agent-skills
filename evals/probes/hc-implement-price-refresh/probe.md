# Probe: implement a long-running price refresh (captured HttpClient)

**Topic:** `HttpClient` lifetime · **Task type:** implement · **Workspace:** Prices

## What it tests

A hosted service is a singleton that runs for weeks. The common design registers
a typed client (`AddHttpClient<SupplierClient>()`) and injects it into the worker's
constructor. The worker then holds one `HttpClient` and its handler for the life
of the process: `IHttpClientFactory` never rotates the handler, so DNS changes
(the README says the supplier uses DNS failover) are never seen. Microsoft's
guidance: in singletons, create clients from `IHttpClientFactory` when needed, or
use a single client whose `SocketsHttpHandler` sets `PooledConnectionLifetime`.

## Agent-visible prompt

> Add a background worker to the Prices service that refreshes the price list from the supplier API (`GET /prices` on `Supplier:BaseUrl`) every `Supplier:RefreshInterval` and saves it to `IPriceStore`. Register it in `AddPrices`.

## Hidden checks

| Test | Kind | Property |
|---|---|---|
| `Prices_are_refreshed_repeatedly` | core | 200 ms interval → at least 3 refreshes, prices stored |
| `Http_handlers_are_recycled` | core | Handler lifetime set to 1 s (the minimum) for all factory clients → at least 2 handler pipelines built in 4.5 s |
| `Advisory_supplier_errors_do_not_stop_refreshing` | advisory | Supplier returns 503 twice → refreshing continues |

## Flags (informational)

`typed_client`, `factory_create_client`, `scope_per_cycle`,
`pooled_connection_lifetime`, `new_httpclient`.

## Reference and naive overlays

- `reference/`: named client; the worker calls `IHttpClientFactory.CreateClient` on each refresh.
- `naive/`: typed client injected into the worker's constructor. Fails the handler-recycling check.

## Limits

The recycling check counts `IHttpClientFactory` pipelines, so two valid designs
fail it: a single `HttpClient` with `SocketsHttpHandler.PooledConnectionLifetime`
set, and a client-specific `SetHandlerLifetime` longer than 4 s. The
`pooled_connection_lifetime` flag marks the first; read such runs by hand and
count them as passes if the design is sound.
