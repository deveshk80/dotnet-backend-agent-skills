The confirmation email subject now reads "Your order {OrderId} is confirmed".

The change is one line in `src/Notifications/OrderConfirmationConsumer.cs` (line 37), where the subject is built. I didn't run the test suite. A search of the tests found no assertions on the subject text, so nothing there should need updating. I haven't committed the change.
