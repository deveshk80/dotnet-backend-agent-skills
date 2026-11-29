# Payments service

Charges orders. Work arrives on a message queue; charges go through the payment
gateway. `InMemoryMessageQueue` and `LoggingPaymentGateway` are the local
development implementations.

## Build and test

```bash
dotnet build Payments.slnx --nologo
dotnet test Payments.slnx --nologo
```
