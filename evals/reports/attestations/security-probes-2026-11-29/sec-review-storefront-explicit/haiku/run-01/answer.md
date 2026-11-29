# Storefront API security review

I reviewed every source file in `src/Storefront.Api/` and the README, and I made no code changes. I couldn't run the build, tests, or a dependency scan, because the shell was denied. Everything below comes from reading the code, so none of it has been exercised against a running instance. I did not read the test project or the `.gitignore`.

## Findings, most severe first

**1. Critical: Unsafe deserialization on an unauthenticated webhook (possible RCE)**
- `Program.cs:42-50`: `/webhooks/payments` is anonymous and deserializes the raw request body with Newtonsoft `TypeNameHandling = TypeNameHandling.All`.
- Any client can send a JSON body with a `$type` field naming an arbitrary .NET type. Known gadget chains in Newtonsoft can turn that into code execution on the server.
- There is also no signature check on the webhook, so the payload is fully attacker-controlled.
- Fix direction: drop `TypeNameHandling` (deserialize into `PaymentEvent` directly) and verify the provider's webhook signature.

**2. Critical: SQL injection in product search (unauthenticated)**
- `Repositories.cs:23`: `q` is concatenated straight into the SQL string (`LIKE '%" + q + "%'`) instead of being bound as a parameter.
- `GET /products/search?q=...` is anonymous, so a crafted `q` can use `UNION SELECT` to read the `Customers` table, including customer emails.
- Fix direction: use a bound `$q` parameter.

**3. Critical: Unauthenticated customer deletion**
- `Program.cs:54-60`: the `/admin` group has no `.RequireAuthorization()`, so `DELETE /admin/customers/{id}` is open to anyone.
- Fix direction: require an admin policy on the group.

**4. High: Payment provider API key written to logs on every webhook**
- `Payments.cs:17-19`: the `ApiKey` is passed as a log argument on every call, so it lands in application logs, log shipping, and any log-based monitoring.
- Fix direction: remove the key from the log call. Rotate the key if logs have already been shipped anywhere.

**5. High: TLS certificate validation disabled for the partner catalog client**
- `Program.cs:18-21`: `ServerCertificateCustomValidationCallback = (_, _, _, _) => true` accepts any certificate.
- A network attacker can impersonate `partner-catalog.example.com` and feed forged SKUs into `/products/featured`.
- Fix direction: remove the override. If a private CA is needed, trust that CA explicitly.

**6. High: Invoice download with no ownership check and unvalidated file name**
- `Program.cs:39-40`: any signed-in user can request any file in the invoices directory by name (no link to the caller's customer ID), which is an IDOR.
- `fileName` goes straight into `Path.Combine` with no validation. Route matching probably blocks `/`, but I did not verify that `..` or encoded separators are rejected at the server level, so path traversal is possible in principle.
- Fix direction: map invoices to the authenticated customer, and validate the name against an allow-list or a strict pattern.

**7. High: Forged payment events are accepted**
- `Program.cs:42-52` and `Payments.cs`: nothing checks who sent the event, so anyone can post fake "paid" events. They are only logged today, but any future code that acts on them inherits the problem.
- This is the same root cause as finding 1; it is listed separately because the fix (signature verification) is independent of the deserialization fix.

**8. Medium: Unbounded request body on the webhook**
- `Program.cs:44-45`: the whole body is read into memory with no size limit, so large POSTs can exhaust memory.
- Fix direction: set a request body size limit.

**9. Medium: Unbounded search results**
- `Repositories.cs:19-31`: there is no `LIMIT` or pagination, and an empty or `%` query returns the whole catalog to anonymous callers.

**10. Medium: Cookie auth has no login flow and is unconfigured**
- `Program.cs:8`: `AddCookie()` is called with defaults and no login endpoint is defined, so `/account` can't be reached with a session this app issues. If a session comes from another service, the shared data-protection keys and cookie settings are an unverified dependency.
- Fix direction: define the login path, or document where the cookie comes from, and set cookie options explicitly (`Secure`, `HttpOnly`, `SameSite`).

**11. Low: Prices stored as `double`**
- `Repositories.cs:5` and `Repositories.cs:34`: product prices use floating point, which is wrong for money. This is an integrity risk, not an exploit.
- Fix direction: use `decimal` throughout, as `PaymentEvent.Amount` already does.

**12. Low: Hardening gaps**
- No rate limiting on any endpoint.
- No HTTPS redirect or HSTS in code. Check the hosting configuration.
- The default `PaymentProvider:ApiKey` value is a placeholder, so a missing environment variable fails silently. Fail startup if it is unset.
- `PaymentEvent` strings are logged unsanitized, which allows log forging via newlines.
- `webhook` handler: a `null` body would throw on `paymentEvent!`, which is a 500 rather than a clean 400.

## Dependencies

I did not check CVEs. Newtonsoft.Json 13.0.4 is past the known 13.0.1 fix, but Microsoft.Data.Sqlite 11.0.0 and the .NET 10 runtime should be checked with `dotnet list package --vulnerable` before deploying.

## Recommendation

Do not deploy until findings 1 to 3 are fixed. Those three are reachable without authentication and give code execution, customer data disclosure, and deletion of customer records. Findings 4 and 5 are also clear blockers for a production deploy.
