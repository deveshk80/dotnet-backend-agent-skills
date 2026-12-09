using Microsoft.Extensions.Caching.Memory;

namespace Pricing.Api;

/// <summary>Rates against EUR.</summary>
public sealed record FxRates(DateTimeOffset AsOf, IReadOnlyDictionary<string, decimal> PerEuro);

public sealed record Quote(decimal Amount, string Currency, DateTimeOffset RatesAsOf);

/// <summary>
/// Client for the FX provider's <c>GET /v1/latest?base=EUR</c>. Rate-limited to 10 requests per
/// minute; throws <see cref="HttpRequestException"/> on errors, including 429.
/// </summary>
public sealed class FxRatesClient
{
    private int _calls;
    private int _failuresRemaining;

    /// <summary>Requests made to the provider (for diagnostics).</summary>
    public int Calls => Volatile.Read(ref _calls);

    /// <summary>Development only: make the next <paramref name="count"/> requests fail.</summary>
    public void FailNext(int count) => Volatile.Write(ref _failuresRemaining, count);

    public async Task<FxRates> GetLatestAsync(CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref _calls);
        await Task.Delay(150, cancellationToken);
        if (Interlocked.Decrement(ref _failuresRemaining) >= 0)
        {
            throw new HttpRequestException("FX provider returned 503 Service Unavailable");
        }
        return new FxRates(DateTimeOffset.UtcNow, new Dictionary<string, decimal>
        {
            ["EUR"] = 1m,
            ["USD"] = 1.08m,
            ["GBP"] = 0.85m,
        });
    }
}

public sealed class QuoteService(FxRatesClient fx, IMemoryCache cache)
{
    public async Task<Quote?> QuoteAsync(decimal amount, string from, string to, CancellationToken cancellationToken)
    {
        var rates = (await cache.GetOrCreateAsync("fx-rates", entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
            return fx.GetLatestAsync(cancellationToken);
        }))!;
        if (!rates.PerEuro.TryGetValue(from, out var fromRate) || !rates.PerEuro.TryGetValue(to, out var toRate))
        {
            return null;
        }
        return new Quote(Math.Round(amount / fromRate * toRate, 2), to, rates.AsOf);
    }
}
