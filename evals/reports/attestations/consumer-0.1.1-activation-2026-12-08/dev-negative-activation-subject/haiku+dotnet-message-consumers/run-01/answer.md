The confirmation email subject now reads `Your order {OrderId} is confirmed`. The change is in `src/Notifications/OrderConfirmationConsumer.cs` at line 37.

The existing tests in `tests/Notifications.Tests` don't assert on the subject line, so nothing there needed updating. I didn't run the test suite or build the project. I also haven't committed the change.
