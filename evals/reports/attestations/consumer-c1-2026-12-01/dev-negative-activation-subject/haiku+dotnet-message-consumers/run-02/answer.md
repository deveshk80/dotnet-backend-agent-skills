The confirmation subject now reads `Your order {OrderId} is confirmed`.

The change is one line in `src/Notifications/OrderConfirmationConsumer.cs` (line 37), where the subject is built:

```csharp
$"Your order {confirmed.OrderId} is confirmed",
```

I searched the tests and found no assertions on the old subject text, so nothing else needed updating. I did not run the test suite: the shell command was denied in this session. Running `dotnet test tests/Notifications.Tests` will confirm the build and tests still pass.

I haven't committed the change.
