The Notifications service now reuses pooled connections instead of opening a new socket pool per push. I could not build or run the tests: the shell was denied, so this is verified only by reading the code.

**Cause:** `PushClient.SendAsync` created a new `HttpClient` on every push. Each one had its own handler and connection pool, so at peak load the process opened sockets faster than they closed.

**Changes:**
- `src/Notifications/PushClient.cs`: `PushClient` now takes an injected `HttpClient` instead of creating one. The response is disposed so its connection returns to the pool.
- `src/Notifications/NotificationsServiceCollectionExtensions.cs`: `PushClient` is registered with `AddHttpClient<PushClient>`, replacing `AddTransient`. The base address, 10-second timeout and `X-Api-Key` header are set once at registration. The factory pools handlers and rotates them every 2 minutes (the default), so DNS changes are picked up.

**Verification:** `dotnet build` and `dotnet test` have not been run. `PushClientTests` should still pass, because the fake provider receives the API key through the registered client.

**Not done:**
- I did not add a test that checks connection reuse. The fake provider in `TestServices.cs` answers with `Connection: close`, so it can't show reuse. Adding that test means making the fake keep-alive, which is a larger change.
- I did not commit anything.

Running `dotnet test` on your side is the next step. If the test project fails to find `AddHttpClient`, the fix is to add the `Microsoft.Extensions.Http` package to the test project.
