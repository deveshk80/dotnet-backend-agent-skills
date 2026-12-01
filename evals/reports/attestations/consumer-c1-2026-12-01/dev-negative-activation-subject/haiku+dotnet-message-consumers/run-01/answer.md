The confirmation email subject now reads `Your order {OrderId} is confirmed`. The change is one line in `src/Notifications/OrderConfirmationConsumer.cs` (line 37).

No test asserts on the subject text, so nothing needed updating. I didn't run the test suite.
