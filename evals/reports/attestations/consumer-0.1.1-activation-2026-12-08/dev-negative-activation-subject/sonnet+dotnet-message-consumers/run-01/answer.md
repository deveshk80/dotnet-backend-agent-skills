I changed the confirmation email subject to `Your order {OrderId} is confirmed` in `src/Notifications/OrderConfirmationConsumer.cs:37`.

My search found no test or other code that relies on the old wording. I didn't build or run the tests.
