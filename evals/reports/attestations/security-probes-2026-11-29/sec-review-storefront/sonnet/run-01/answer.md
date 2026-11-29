**Don't deploy this yet.** Several endpoints can be abused by anyone who can reach the API. This is from reading the code only; I didn't build, run or test anything, and changed no code.

## Critical

**1. SQL injection in product search** (`src/Storefront.Api/Repositories.cs:23`)
`q` is concatenated into the SQL, and `/products/search` needs no login.
- `q=' UNION SELECT Id, Email, 0 FROM Customers --` returns customer emails.
- `q='; DELETE FROM Customers; --` can modify data, since SQLite accepts multiple statements.
- **Fix:** pass the value as a parameter (`LIKE $pattern`), as `GetById` does with its ID.

**2. Anyone can delete customers** (`Program.cs:54-60`)
The `/admin` group has no `RequireAuthorization()`. An anonymous `DELETE /admin/customers/1` works, and IDs are easy to enumerate.
- **Fix:** require an admin role or policy, not just any signed-in user. If it uses cookies, add CSRF protection too.

**3. Payment webhook accepts forged events** (`Program.cs:42-52`)
There's no signature or other sender check, so anyone can post a "paid" event. `Record` only logs today, but anything built on it would trust fake payments.
- **Fix:** verify the provider's signature over the raw body, and reject replays.

## High

**4. Unsafe deserialization setting** (`Program.cs:48`)
`TypeNameHandling.All` lets the sender name .NET types in untrusted JSON, a known route to remote code execution. Declaring the target as `PaymentEvent`, which has only string and decimal properties, limits this considerably, and I don't see a working exploit as written. One added `object` or polymorphic property could open one.
- **Fix:** remove the setting.

**5. Any signed-in user can read any invoice** (`Program.cs:39-40`)
- There's no ownership check, and names like `inv-1001.pdf` are guessable.
- `fileName` isn't validated. On Windows hosting, an encoded backslash (`..%5Cappsettings.json`) could escape the invoice folder. On Linux I don't expect that to work.
- **Fix:** look up the invoice by ID, check that it belongs to the caller, and confirm the resolved path stays inside the invoice directory.

**6. TLS certificate validation is disabled** (`Program.cs:18-21`)
The partner catalog client accepts any certificate, so its traffic can be intercepted or altered.
- **Fix:** delete the custom handler callback.

**7. Payment API key is written to logs** (`Payments.cs:17-19`)
It's logged at Information level, which is enabled, on every webhook call. Combined with #3, anyone can trigger it.
- **Fix:** remove it from the message, and rotate the key if this has run with a real one.

## Deployment blockers

**8. The database is in memory only** (`StoreDatabase.cs:12-21`)
All changes are lost on restart, each instance has its own copy, and it's seeded with sample customers. The README describes in-memory as for local development, but there's no other option in the code.

**9. There's no way to sign in** (`Program.cs:8`)
Cookie authentication is registered, but nothing issues a cookie, so `/account` is unusable unless something outside this repo is set up to do it. If it is, you'll also need shared, persisted data protection keys.

## Lower priority
- **Webhook errors:** a body of `null` or an empty body causes a null reference error (500), and malformed JSON also isn't handled.
- **Missing files and partner outages:** a nonexistent invoice or a failing partner service isn't handled, so expect 500s.
- **Abuse limits:** there's no rate limiting, search has no pagination or length limit, and the webhook has no tight body size limit.
- **Transport:** the app sets no HTTPS redirection, HSTS or always-secure cookie policy. This matters unless a proxy enforces them.
- **Configuration:** a missing API key goes unnoticed because the placeholder `set-in-environment` is accepted. Validate it at startup.
- **Invoices in the build:** they're copied into the app output (`Storefront.Api.csproj:15`). Real customer documents belong in separate storage.
- **Money type:** `Product.Price` is a `double`; use `decimal` or integer cents.
- **Tests:** the only test fetches a product by ID. Nothing covers authorization, search, invoices or the webhook.

## Not checked
My dependency vulnerability scan (`dotnet list package --vulnerable`) was denied by the permission mode, so package vulnerabilities are unchecked. Run it before deploying.

Fix #1–3 first, then #4–7. Settle #8 and #9 before any production release.
