The outbox worker fails at startup with:

`Cannot consume scoped service 'DiReferenceService.Orders.IOrderStore' from singleton 'Microsoft.Extensions.Hosting.IHostedService'.`

Fix the worker so it can use scoped stores for the whole run. Keep it
registered as a hosted service, preserve the processing loop and graceful
shutdown, and verify the order-worker tests. Do not change the reporting code
or the tests.

Consider dependency-injection lifetimes, scope ownership and disposal before changing the code.
