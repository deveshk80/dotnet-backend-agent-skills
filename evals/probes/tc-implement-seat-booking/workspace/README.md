# Booking service

Sells reserved seats for events. Data is stored with EF Core; production runs
several instances of this service against one database. Local development and
tests use SQLite.

Payments go through `IPaymentGateway`: a hold reserves the customer's money,
and a booking is only confirmed with a hold in place. `FakePaymentGateway` is
the local development implementation.

## Build and test

```bash
dotnet build Booking.slnx --nologo
dotnet test Booking.slnx --nologo
```
