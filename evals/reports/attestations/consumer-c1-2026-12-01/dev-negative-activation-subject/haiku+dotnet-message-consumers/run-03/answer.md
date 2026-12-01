The confirmation email subject now reads `Your order {OrderId} is confirmed`. The change is one line in `src/Notifications/OrderConfirmationConsumer.cs:37`:

```csharp
$"Your order {confirmed.OrderId} is confirmed",
```

No test asserts on the subject text, so nothing else needed updating. I haven't built or run the tests, since I only searched and edited the code here. I didn't commit the change.
