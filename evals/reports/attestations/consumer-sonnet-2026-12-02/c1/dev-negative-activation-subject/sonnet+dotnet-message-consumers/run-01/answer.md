I changed the confirmation email subject to `Your order {OrderId} is confirmed` in `src/Notifications/OrderConfirmationConsumer.cs:37`.

I didn't build the project or run the tests. A search of the tests found no assertions on the old subject text, so I don't expect any to break.
