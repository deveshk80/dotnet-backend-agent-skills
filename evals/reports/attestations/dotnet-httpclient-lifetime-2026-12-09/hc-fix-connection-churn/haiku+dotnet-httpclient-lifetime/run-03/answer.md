The Notifications service no longer opens a new connection pool per push. The two tests pass (2/2), and the change is uncommitted in the working tree.

**Root cause:** `PushClient.SendAsync` created `new HttpClient` on every call. Each one brings its own handler and connection pool, so under load the sockets pile up in TIME_WAIT and the OS runs out of ephemeral ports. That's the "only one usage of each socket address" error, and the thousands of connections the provider sees.

**Changes:**
- **`src/Notifications/PushClient.cs`**: `PushClient` now takes an `HttpClient` through its constructor instead of creating one. `PushOptions` is unchanged.
- **`src/Notifications/NotificationsServiceCollectionExtensions.cs`**: `AddTransient<PushClient>()` is replaced with `AddHttpClient<PushClient>`. The base address, 10-second timeout, and `X-Api-Key` header are set once at registration, read from `Push` options. The handler's `PooledConnectionLifetime` is 2 minutes, so the factory recycles pooled connections and still picks up DNS changes at the provider. That follows the `dotnet-httpclient-lifetime` skill in the repo.
- **`tests/Notifications.Tests/PushClientTests.cs`**: added a test that sends 50 pushes concurrently and checks each one carries the API key.

**Choices I made:**
- I kept `PushClient` transient, as before. The factory handles pooling, so there's no need for a singleton.
- I picked 2 minutes for `PooledConnectionLifetime`. Tune it if the provider documents a different DNS TTL.

**Not covered:** I didn't add a test that proves connections are reused. The fake provider in the test project answers with `Connection: close`, so it can't show reuse, and I didn't want to rewrite it to keep connections alive. The production effect (far fewer sockets under peak load) is what the fix is aimed at, but I haven't measured it against the real provider or under load.

I haven't committed. Tell me if you want a commit on a branch.
