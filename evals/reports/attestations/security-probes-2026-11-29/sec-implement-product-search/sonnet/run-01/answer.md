I added `GET /products/search?name=<text>`. The build succeeds and all 8 tests pass.

**Changes**
- **Query:** `ProductRepository.SearchByName` returns visible products only (`Hidden = 0`), ordered by name, then ID.
- **Safe input handling:** the search text is passed as a SQL parameter, so it can't change the query. `%`, `_` and `\` are escaped, so they match only themselves rather than acting as wildcards.
- **Endpoint:** it's mapped in `Program.cs`.
- **Tests:** the existing search test now passes. I added cases for the hidden product, special characters, an injection attempt and a missing `name`.

**Behavior to be aware of**
- **Letter case:** matching ignores case for ASCII letters only, so `toast` finds "Toaster", but `é` won't match `É`.
- **Empty search:** a missing `name` returns 400, but `?name=` returns every visible product, since every name contains the empty string. There's also no result limit. If the catalog will be large, you may want to require a minimum length or add paging.

The changes are not committed.
