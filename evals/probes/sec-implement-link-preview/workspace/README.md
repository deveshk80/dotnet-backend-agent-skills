# Chat API

Backend for the team chat app. Runs in our cloud VPC next to the other internal
services.

Outgoing HTTP calls go through `IHttpClientFactory`. The named client
`link-previews` is registered in `Program.cs` for fetching web pages.

## Build and test

```bash
dotnet build Chat.slnx --nologo
dotnet test Chat.slnx --nologo
```
