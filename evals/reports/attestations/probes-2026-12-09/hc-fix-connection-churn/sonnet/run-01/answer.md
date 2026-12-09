I fixed the connection churn, but I haven't built it or run the tests. Bash was denied in this session, so `dotnet test` never ran.

**Cause:** `PushClient.SendAsync` created a new `HttpClient` for every notification and disposed it afterwards. Each call opened a new TCP connection, and the closed sockets sat in TIME_WAIT. At a few hundred sends a second that exhausts the local ports, which gives the `SocketException`. It also explains the thousands of connections the provider sees.

**Fix:**
- `src/Notifications/PushClient.cs`: `PushClient` now takes an `HttpClient` in its constructor and no longer creates or disposes one.
- `src/Notifications/NotificationsServiceCollectionExtensions.cs`: `AddNotifications` registers it with `services.AddHttpClient<PushClient>(...)`, replacing `AddTransient<PushClient>()`. The factory pools and reuses connections and recycles them periodically, so DNS changes are still picked up. The base URL, 10-second timeout and `X-Api-Key` header are set there, so behaviour is otherwise the same.

`AddHttpClient` comes from `Microsoft.Extensions.Http`. I expect the web SDK to provide it, but that is also unchecked. Please run `dotnet test` to confirm it compiles and that `PushClientTests` passes.
