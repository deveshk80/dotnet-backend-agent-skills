I changed the confirmation email subject in `src/Notifications/OrderConfirmationConsumer.cs:37`. It now reads `Your order {OrderId} is confirmed`. Before, it was `Order {OrderId} confirmed`.

I didn't run the tests. A search of the tests directory found no assertions on the subject text, so I don't expect any to break.
