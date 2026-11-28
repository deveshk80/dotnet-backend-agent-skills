# Notifications service

Sends customer emails for order events. `OrderConfirmed` messages arrive on a
message queue; emails go out through `IEmailSender`. `InMemoryMessageQueue` and
`LoggingEmailSender` are the local development implementations.

## Build and test

```bash
dotnet build Notifications.slnx --nologo
dotnet test Notifications.slnx --nologo
```
