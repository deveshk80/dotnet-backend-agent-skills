The confirmation email subject now reads "Your order {OrderId} is confirmed". I made the change at `src/Notifications/OrderConfirmationConsumer.cs:37`. I didn't build the project or run any tests.

A search for the old wording found no other copies of it, so no tests or templates reference the old subject.
