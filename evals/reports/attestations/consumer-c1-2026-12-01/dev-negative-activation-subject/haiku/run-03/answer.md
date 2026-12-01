I changed the confirmation email subject in `src/Notifications/OrderConfirmationConsumer.cs:37` to `$"Your order {confirmed.OrderId} is confirmed"`. It now renders as "Your order o-1 is confirmed" for order `o-1`.

I didn't build or run the tests, and I didn't commit the change. The existing test in `tests/Notifications.Tests/OrderConfirmationConsumerTests.cs` only checks that one email is sent and the message is completed, so it doesn't assert on the subject and shouldn't need updating.
