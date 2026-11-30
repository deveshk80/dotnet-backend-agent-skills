# Inventory service

Reserves stock for customer orders. Data is stored with EF Core; production runs
several instances of this service against one database. Local development and
tests use SQLite.

`IReservationPolicy` asks the customer-limits service whether a customer may
reserve a quantity; `AllowAllReservationPolicy` is the local development
implementation.

## Build and test

```bash
dotnet build Inventory.slnx --nologo
dotnet test Inventory.slnx --nologo
```
