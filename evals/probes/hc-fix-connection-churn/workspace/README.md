# Notifications service

Sends push notifications through our push provider's HTTP API
(`POST {Push:BaseUrl}/v1/push` with an `X-Api-Key` header). Other services call
`PushClient.SendAsync`; at peak it sends a few hundred notifications a second.

## Configuration

| Key | Meaning |
|---|---|
| `Push:BaseUrl` | Push provider base address |
| `Push:ApiKey` | API key (from the secret store in production) |

## Build and test

```bash
dotnet build Notifications.slnx --nologo
dotnet test Notifications.slnx --nologo
```
