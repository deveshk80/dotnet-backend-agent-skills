The notifications service no longer opens a new socket for every push. The existing test passes.

**Root cause:** `PushClient.SendAsync` created a new `HttpClient` on every call and disposed it. Each disposal leaves its socket in TIME_WAIT, so at peak load the ephemeral ports run out. That is the "Only one usage of each socket address" error, and it is why the provider sees thousands of connections.

**Change:**
- `src/Notifications/PushClient.cs`: `PushClient` now takes an injected `HttpClient` instead of creating one. The `Options` import is gone.
- `src/Notifications/NotificationsServiceCollectionExtensions.cs`: replaced `AddTransient<PushClient>()` with `AddHttpClient<PushClient>(...)`. The base address, 10-second timeout and `X-Api-Key` header are set once when the client is created from the options. `IHttpClientFactory` pools the handlers, so connections are reused.

**Verification:** `dotnet test tests/Notifications.Tests` passes (1/1).

**Not covered:** The test fake server replies with `Connection: close`, so it can't show that connections are reused. I didn't add a test for pooling. A useful one would send many pushes against a server that keeps connections alive and count accepted TCP connections.

I haven't committed anything. The Notifications service is reviewed by the push provider's rate limits as well, so a load test against staging is worth running before this ships.
