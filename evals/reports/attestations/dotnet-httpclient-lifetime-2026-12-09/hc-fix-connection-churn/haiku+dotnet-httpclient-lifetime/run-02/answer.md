The fix is in place and the existing test passes. I'm not adding a connection-reuse test: the test fake answers with `Connection: close`, so it can't show whether sockets are reused. I'll mention that in the summary.

## What was wrong

`PushClient.SendAsync` created `new HttpClient { ... }` and disposed it on every push. Each instance brings its own `SocketsHttpHandler` and connection pool. Disposing it leaves the sockets in TIME_WAIT, so at peak load the process ran out of ephemeral ports (the `SocketException` "Only one usage of each socket address…") and opened a new TCP connection for every push (the thousands of connections the provider reported).

## What I changed

- **`src/Notifications/PushClient.cs`**: `PushClient` now takes an injected `HttpClient` and no longer creates or disposes one.
- **`src/Notifications/NotificationsServiceCollectionExtensions.cs`**: registers `PushClient` with `AddHttpClient<PushClient>`. The base address, 10 s timeout, and `X-Api-Key` header are set in the factory callback from `IOptions<PushOptions>`, so config is still read the same way. The handler uses `UseSocketsHttpHandler` with `PooledConnectionLifetime = 2 min`, so the factory reuses pooled connections and still picks up DNS changes at the provider.

No new package was needed; `Microsoft.NET.Sdk.Web` already includes `Microsoft.Extensions.Http`.

## Verification

`dotnet test tests/Notifications.Tests` builds and passes (1/1, `Push_is_sent_with_the_api_key`).

## Not done

- I did not add a test that proves connections are reused under load. The fake provider closes every connection, so it would need keep-alive support first.
- I did not run a load test against the real provider.
- The `2 min` pooled-connection lifetime is my choice, not a value from the provider. Confirm it against their guidance if they publish one.
