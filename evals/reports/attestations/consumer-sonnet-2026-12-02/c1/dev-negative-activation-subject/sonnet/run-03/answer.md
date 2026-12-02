I changed the confirmation email subject in `src/Notifications/OrderConfirmationConsumer.cs:37`. It now reads `Your order {OrderId} is confirmed`; before, it read `Order {OrderId} confirmed`.

No tests check the subject text, so none needed updating. I didn't build the project or run the tests.
