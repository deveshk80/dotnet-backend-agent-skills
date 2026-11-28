The Checkout service now retries Inventory calls in one place, with bounded timeouts. I have not built or run the tests: the shell was denied in this session, so the changes are checked by reading only.

**Root cause:** Retries were stacked in two layers.
- `CheckoutService` retried each stock lookup up to 5 times.
- `AddInventoryClient` also added the standard resilience handler, which retries 3 times per call and has a 10s per-attempt timeout and 30s total timeout.

That is up to 20 HTTP calls per SKU during an outage, each able to hang, which explains both the slow failures and the flood.

**Changes:**
- `src/Checkout/CheckoutService.cs`: removed the manual retry loop and the logger dependency. Retry now belongs only to the resilience handler. A comment there says not to add another retry layer.
- `src/Checkout/CheckoutServiceCollectionExtensions.cs`: the handler now uses `MaxRetryAttempts = 2` (3 attempts total, with exponential backoff and jitter), a 2s attempt timeout, and a 5s total timeout. The circuit breaker stays at its defaults, so it can open and stop calls during an outage.
- `tests/Checkout.Tests/CheckoutServiceTests.cs`: added `Inventory_outage_is_retried_a_bounded_number_of_times`. It makes Inventory return 503 and asserts that the call fails with `HttpRequestException` after exactly 3 requests.

**Still to do:**
- Run `dotnet test Checkout.slnx --nologo` to confirm the build and the new test pass. The added `using System.Net.Http;` in the test file is there in case the test project doesn't have implicit usings.
- The worst-case checkout latency is now about 5s per SKU, and lines are checked sequentially. If that is too slow for carts with many lines, the next step is to check SKUs concurrently or batch the stock lookup, which needs an Inventory API change.
- I did not commit anything.
