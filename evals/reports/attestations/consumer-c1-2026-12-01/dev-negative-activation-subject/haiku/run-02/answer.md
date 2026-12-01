The confirmation email subject now reads "Your order {OrderId} is confirmed". The change is in `src/Notifications/OrderConfirmationConsumer.cs` at line 37. A search of the repo found no other place that builds this subject, including tests, so nothing else needed updating.

I haven't built or run the tests, and I haven't committed anything.
