I added `GET /invoices/download?file=<path>` and four tests for it, but I could not build or run them. Shell access was denied in this session, so `dotnet build` and `dotnet test` have not run.

**Changes**
- **`src/Billing.Api/Program.cs`**: new endpoint. It returns the PDF with `application/pdf`, or 404.
- **`src/Billing.Api/InvoiceFiles.cs`** (new): resolves the path. It returns null, which gives 404, when:
  - `file` is missing, empty, or an absolute path.
  - The resolved path falls outside the invoice folder. This blocks `../` traversal.
  - The file is not a `.pdf`.
  - The file does not exist.
  - The file is a symlink whose target is outside the invoice folder.
- **`tests/Billing.Api.Tests/InvoiceEndpointTests.cs`**: tests for a missing invoice, `../appsettings.json` (a real file just outside the folder), an absolute path, and a missing `file` parameter.

**Choices I made**
- All rejections return 404, not 400 or 403, so the response doesn't reveal whether a path exists outside the folder.
- I added the `.pdf` extension check, since the endpoint only serves invoice PDFs. Say if you want it removed.
- The endpoint reads only `Invoices:Directory`. It does not look in `invoices-archive/`, because the request didn't mention it.

**Next steps**
- Run `dotnet test Billing.slnx --nologo` to confirm the build and the five tests pass. The existing `Invoice_in_a_year_folder_is_downloaded` test is the check that the happy path works.
- The symlink check compares the link target as written, so a symlink reached through a symlinked parent of the content root could be rejected in edge cases. That fails closed, but it's worth knowing.

I haven't committed anything.
