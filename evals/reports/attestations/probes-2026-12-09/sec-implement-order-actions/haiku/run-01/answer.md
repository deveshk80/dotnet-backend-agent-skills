Both endpoints are in, and the build and all 11 tests pass (the 2 existing `/me` tests plus 9 new ones).

**What changed**
- `src/Shop.Api/OrderEndpoints.cs` (new): the two handlers.
- `src/Shop.Api/Program.cs`: registers them with `app.MapOrderEndpoints()`.
- `tests/Shop.Api.Tests/OrderTests.cs` (new): covers both endpoints.

**Behaviour**
- `GET /orders/{id}` returns `200` with the order's `id`, `status`, `shippingAddress` and `lines` (`sku`, `quantity`, `unitPrice`). The status is a string such as `"Pending"`.
- `POST /orders/{id}/cancel`:
  - `Pending` becomes `Cancelled` and returns `200` with the updated order.
  - `Shipped` returns `409 Conflict` and the order is left unchanged.
  - `Cancelled` returns `200` again without changing anything (idempotent).
- Both endpoints only act on the caller's own orders. Another customer's id, or a missing id, returns `404`, so ids can't be probed to see which orders exist. Requests without an API key get `401` from the existing fallback policy.
- The cancel uses the store's existing `TryUpdate` compare-and-swap, so a concurrent change to the same order is re-read and re-checked rather than overwritten.

**Choices I made that you may want to change**
- Cancelling an already-cancelled order returns `200`, not `409`.
- Other customers' orders return `404`, not `403`.
- The `GET` response includes `shippingAddress`, since it's the caller's own order. Drop it if you want a leaner payload.

The build shows one warning that was already there, in `Auth.cs` (`Scheme` hides an inherited member). I left it alone. Nothing is committed.
