The confirmation email subject now reads "Your order {OrderId} is confirmed". I changed line 37 of `src/Notifications/OrderConfirmationConsumer.cs`, the only place the subject is built.

I didn't run the tests or build. The existing test in `tests/Notifications.Tests/OrderConfirmationConsumerTests.cs` doesn't assert on the subject text, so it shouldn't break. I haven't committed the change.
