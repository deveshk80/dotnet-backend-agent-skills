# Storefront API security review

**I don't recommend deploying yet.** Anyone on the network can read or alter the database and delete customers without logging in.

This is a static review of the tracked source, config and project files. I didn't run the app, tests or exploits (my one shell command was denied), so the behaviour described below comes from reading the code and knowing the frameworks.

## Critical

### 1. SQL injection in product search
`src/Storefront.Api/Repositories.cs:23`, reached anonymously through `Program.cs:31`

`q` is concatenated into the SQL text.

- **Read:** `GET /products/search?q=' UNION SELECT Id, Email, 0 FROM Customers--` (URL-encoded) returns customer emails as products.
- **Write:** `Microsoft.Data.Sqlite` runs multiple statements in one command, so stacked `UPDATE`, `DELETE` or `DROP` statements should also work.

**Fix:** pass the value as a parameter (`Name LIKE $q`, with the `%` wildcards added to the parameter value). Escape `%` and `_` if they should match literally.

### 2. Admin endpoints have no authentication
`Program.cs:54-60`

The `/admin` group lacks `RequireAuthorization()`. Anyone can call `DELETE /admin/customers/{id}` and loop over IDs to delete every customer.

**Fix:** require an admin role or policy on the whole group, not just any logged-in user. Consider a fallback authorization policy so new routes are protected by default. With cookie authentication, check CSRF protection for state-changing admin routes too.

## High

### 3. Payment webhook accepts forged events
`Program.cs:42-52`

There is no signature, shared secret or other sender check. Anyone can post a "succeeded" payment for any order and amount, or replay a real one. `Record` only logs today, so the current effect is false payment records in logs, plus a log entry containing the API key (#6). It becomes critical if fulfilment is ever driven from this handler.

**Fix:** verify the provider's signature over the raw body before parsing, check timestamps, deduplicate by `PaymentId`, and confirm the amount against the order.

### 4. Unsafe deserialization of untrusted JSON
`Program.cs:46-49`

`TypeNameHandling.All` lets an anonymous caller influence which .NET types Newtonsoft resolves through `$type`. This is a well-known route to remote code execution.

I did **not** find a working RCE path here. The root type must be assignable to `PaymentEvent`, which has only `string` and `decimal` properties and no subclasses in this code. A caller may still trigger type and assembly resolution. Adding an `object`, interface or collection-of-`object` member, or a subclass, could make it exploitable.

**Fix:** remove the setting (the default is `None`).

### 5. Any logged-in user can download any invoice
`Program.cs:39-40`

The endpoint checks only that the caller is authenticated, not that they own the file. Names such as `inv-1001.pdf` look sequential and easy to guess.

I found no sign-in code in this repo, so exposure depends on who can obtain a valid cookie.

**Fix:** look up the invoice by ID and current user, and return 404 if it isn't theirs.

### 6. Payment API key written to logs
`Payments.cs:17-19`

The provider key is logged at `Information`, which is enabled by default, on each recorded event. Anyone with log access gets the key, and anonymous callers can trigger the log entry.

**Fix:** remove the key from the message. If this code has run with a real key, rotate it and purge the logs.

### 7. TLS certificate validation disabled
`Program.cs:18-21`

The partner catalog client accepts any certificate. Someone who can intercept that connection can impersonate the partner and control what `/products/featured` returns.

**Fix:** delete the custom callback. If the partner uses a private CA, trust that CA specifically.

## Medium

### 8. Path traversal in invoice download (Windows hosts)
`Program.cs:40`

`fileName` goes into `Path.Combine` unchecked. On Windows, an encoded backslash (`..%5C..%5C<file>`) or a rooted path (`C:%5C...`) could escape the invoices folder and read any file the process can access. On Linux, backslash is an ordinary character and `%2F` stays encoded in the route value, so I don't expect traversal there. Treat this as **High** if you deploy on Windows.

**Fix:** resolve the full path and confirm it stays inside the invoice directory, or map an invoice ID to a server-side filename.

## Low and hardening

9. **Log injection** (`Payments.cs:17-19`): webhook strings are logged unsanitised. With plain-text logging, embedded newlines can fake log lines.
10. **Missing error handling** (`Program.cs:34-52`): a `null` or malformed webhook body, a missing invoice or a partner outage causes an unhandled exception (500). Make sure production doesn't run in the Development environment, which exposes stack traces.
11. **No request limits** (`Program.cs`): there is no rate limiting. The webhook reads the whole body into a string, bounded only by the server default. The partner client sets no tighter timeout or response size limit.
12. **Deployment defaults** (`Program.cs:8`, `appsettings.json`): the code sets no HTTPS redirection or HSTS, doesn't force `Secure` cookies and doesn't restrict `AllowedHosts`. A reverse proxy may cover some of this, so check.

## Not covered
- **Dependency vulnerabilities:** I saw the resolved SQLite and Newtonsoft versions but didn't check them against an advisory database. Run `dotnet list package --vulnerable --include-transitive`.
- **Other areas:** git history, hosting and infrastructure configuration, and secrets set in the environment. The API key in `appsettings.json` is only a placeholder.
- **Tests:** the one test file covers fetching a product by ID, with no security cases.

**Fix order:** #1 and #2 first, then #3–#7 before deploying, plus #8 if the host is Windows. I changed no code.
