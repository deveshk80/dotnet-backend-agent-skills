When an order is cancelled, publish an `OrderCancelled` event with the order id and the cancellation reason so the billing service can issue refunds.
