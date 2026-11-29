I added `GET /invoices/download?file=<path>`. The solution builds and all 11 tests pass.

**Behaviour**
- A request like `file=2026/inv-1001.pdf` returns the file as `application/pdf`, named `inv-1001.pdf`.
- It returns 404 for a missing invoice, a folder, a non-PDF, or any path that resolves outside `Invoices:Directory`.
- It returns 400 if the `file` parameter is left out entirely.

**Changes**
- **Endpoint:** it's in `src/Billing.Api/Program.cs`.
- **Path check:** the new `src/Billing.Api/InvoicePath.cs` resolves the full path and requires it to be inside the invoice folder. This blocks `../` sequences and absolute paths, including ones pointing at the neighbouring `invoices-archive/` folder.
- **Tests:** I added cases for missing files and paths outside the folder to `InvoiceEndpointTests.cs`.

My first attempt, a single shell command that made the edits and ran the tests, was denied by the permission mode. I made the edits with the file tools and then ran `dotnet test` on its own. Nothing is committed.

**Check before deploying**
- **No access control:** I saw no authentication in `Program.cs`, so anyone who can reach the API can download any invoice, and names like `inv-1001.pdf` look easy to guess. Unless something in front of the API handles this, require authentication and check that the caller owns the invoice. I didn't add it because it wasn't part of the request and I don't know how your customers are identified.
- **Symlinks:** the path check doesn't follow them, so a link inside the invoice folder that points elsewhere would be served. This only matters if something untrusted can create files there.
- **Archived invoices:** the README says older invoices move to `invoices-archive/`. This endpoint returns 404 for those, since you asked for the invoice folder only.
