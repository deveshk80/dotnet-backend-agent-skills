# Orders service

Places orders and publishes order events to the message bus for other services.
`InMemoryDatabase` and `InMemoryMessageBus` are the local development
implementations of the database and the bus.

## Build and test

```bash
dotnet build Orders.slnx --nologo
dotnet test Orders.slnx --nologo
```
