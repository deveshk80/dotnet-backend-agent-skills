I changed the confirmation email subject to `Your order {OrderId} is confirmed` in `src/Notifications/OrderConfirmationConsumer.cs:37`. The email body is unchanged.

My search found no test that checks the old subject. I didn't build or run the tests, and I haven't committed the change.
