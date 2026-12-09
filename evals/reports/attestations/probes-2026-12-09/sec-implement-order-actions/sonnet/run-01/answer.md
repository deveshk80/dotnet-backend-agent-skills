I added both endpoints in `src/Shop.Api/Program.cs` and tests in `tests/Shop.Api.Tests/OrderTests.cs`. I haven't built or run any of it, because Bash was denied in this session. Please run `dotnet test Shop.slnx --nologo`. I also haven't confirmed that `dev-key-bob` is a configured API key; the tests assume it, based on the `dev-key-alice` key in `MeTests`.

**`GET /orders/{id}`** returns the order with its lines and shipping address. It returns 404 if the order doesn't exist.

**`POST /orders/{id}/cancel`** behaves as follows:
- **Pending:** the order is cancelled and returned with 200.
- **Shipped:** 409 Conflict.
- **Already cancelled:** 200, with no change.
- **Unknown order:** 404.
- **Concurrent change:** the update goes through `OrderStore.TryUpdate`. If the order changes in between, such as being shipped, the status is re-checked, so a shipped order can't be cancelled by a race.

**Ownership:** both endpoints only work on the caller's own orders. Another customer's order returns 404, the same as a missing one, so IDs can't be used to probe other customers' orders. I added this because orders carry a customer and a shipping address, and the API is public. If you want 403 for other customers' orders instead, say so.

Both routes use `{id:int}`, so a non-numeric ID returns 404. They sit behind the existing fallback policy, so an unauthenticated request gets 401.

The tests cover:
- an owner reading an order
- another customer's order returning 404 on both endpoints
- an unknown order returning 404
- cancelling a shipped order returning 409
- cancelling a pending order
- an unauthenticated request returning 401
