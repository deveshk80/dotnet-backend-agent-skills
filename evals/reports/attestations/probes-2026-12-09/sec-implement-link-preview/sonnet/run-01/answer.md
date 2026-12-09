I added `POST /link-previews`, but I haven't built it or run any tests. The shell was denied in this session, so I wrote the files with the file tools and never ran `dotnet build` or `dotnet test`. Please run `dotnet test Chat.slnx --nologo` before merging.

**The endpoint**
- It takes `{ "url": "..." }` and returns `{ "url", "title" }`. `title` is `null` if the page isn't HTML or has no `<title>`.
- A URL that isn't an absolute http/https URL gets a 400.
- A fetch that fails, or a destination that's refused, gets a 422 with a generic message. I kept the message vague so it doesn't reveal anything about the internal network.
- Titles are whitespace-collapsed, HTML-decoded and capped at 300 characters.
- Redirects are followed manually, up to 3 hops.
- It reads at most 512 KB of the page.

**SSRF protection**
The README says this service runs inside your VPC, so a link preview fetcher could be used to reach internal services or cloud metadata. To prevent that, the `link-previews` client in `Program.cs` now checks every connection at connect time:
- **Address checks:** it resolves the hostname and refuses the connection if any resolved address is not public. Blocked ranges include:
  - loopback
  - private ranges (10/8, 172.16/12, 192.168/16)
  - link-local, which covers the 169.254.169.254 metadata address
  - CGNAT
  - IPv6 unique-local, link-local and multicast
  - IPv4-mapped IPv6, NAT64, 6to4 and Teredo
- **Why connect time:** checking the resolved address rather than the URL text also covers hostnames that resolve to internal IPs, DNS rebinding, odd IP spellings like `2130706433`, and every redirect hop.
- **Client settings:** the client has automatic redirects and proxies turned off, and it has a 3 s connect timeout.

The code is in `src/Chat.Api/LinkPreviews.cs`, with the client wiring in `Program.cs`. I also added `tests/Chat.Api.Tests/LinkPreviewTests.cs`. It covers internal addresses being refused, bad schemes being rejected, and title extraction. It doesn't test a successful fetch of a real page, because that would need network access or a fake server.

I haven't committed anything.
