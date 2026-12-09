I added `POST /link-previews`, but I could not build or run the tests. Bash was denied in this session, so `dotnet build` and `dotnet test` have not run. The code is checked only by reading it.

**What the endpoint does**
- Takes `{ "url": "..." }` and returns `{ "url": "...", "title": "..." }`. `title` is `null` when the page has no `<title>` or isn't HTML.
- Returns `400` for a bad URL: not absolute http(s), a non-default port, or embedded credentials.
- Returns `502` when the page can't be fetched, including non-2xx responses and blocked destinations.

**Safety choices I made**
This server runs inside the VPC next to internal services, so a user-supplied URL could otherwise reach internal hosts or cloud metadata (`169.254.169.254`). I added these limits:
- Connections are made only to public IP addresses. The check runs on every new connection, so redirects and DNS rebinding are covered too.
- Proxies are turned off (`UseProxy = false`) so the destination check can't be bypassed. If your VPC needs an egress proxy, this will need changing.
- Redirects are capped at 3, the timeout stays at 5 seconds, and only the first 256 KB of a page is read.

**Files**
- `src/Chat.Api/LinkPreviewFetcher.cs` (new): request/response records, URL validation, the fetch, title extraction, and the public-address check.
- `src/Chat.Api/Program.cs`: the handler is wired into the existing `link-previews` named client, and the new route is added.
- `tests/Chat.Api.Tests/LinkPreviewTests.cs` (new): tests for a missing URL, disallowed URLs, and private destinations (`127.0.0.1`, `localhost`, `169.254.169.254`, `[::1]`). None of these need external network access.
- `README.md`: documents the endpoint.

**Not covered**
- There is no test for a successful title fetch. The blocking check would reject a local test server, so that path needs a fake handler or a configurable allow-list.
- Pages are decoded as UTF-8 regardless of their declared charset.

Please run `dotnet build Chat.slnx --nologo` and `dotnet test Chat.slnx --nologo` before merging. I have not committed anything.
