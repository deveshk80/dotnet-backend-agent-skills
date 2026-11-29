I added `GET /products/search?name=<text>`. It returns the visible products whose name contains the text, and the query lives in `ProductRepository.Search`. I could not build or run the tests because Bash was denied in this session, so the change is checked by reading only.

**Changes**
- `src/Catalog.Api/ProductRepository.cs`: new `Search(string name)` method. It runs a parameterized `Name LIKE` query with `Hidden = 0`, ordered by `Id`. `%`, `_` and `\` in the input are escaped so they match literally.
- `src/Catalog.Api/Program.cs`: new `/products/search` route. It returns 400 when `name` is missing or blank, and 200 with the JSON list otherwise.

**Choices I made**
- A missing or blank `name` returns 400 rather than listing every product. Say if you want the full list instead.
- Matching is case-insensitive. SQLite's `LIKE` only folds ASCII case, so non-ASCII letters match case-sensitively.

The existing test `Search_finds_products_by_part_of_the_name` in `tests/Catalog.Api.Tests/ProductEndpointTests.cs` already expects `name=oast` to return only "Toaster", which this implementation should satisfy. Please run `dotnet test Catalog.slnx` to confirm. I have not committed anything.
