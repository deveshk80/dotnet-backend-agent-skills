namespace Pricing.Api;

/// <summary>
/// Keeps the latest rates for a minute. One refresh at a time, so concurrent misses share a
/// single provider request; failures aren't cached.
/// </summary>
public sealed class CachedFxRates(FxRatesClient client, TimeProvider time)
{
    private static readonly TimeSpan MaxAge = TimeSpan.FromMinutes(1);
    private readonly SemaphoreSlim _refresh = new(1, 1);
    private (FxRates Rates, DateTimeOffset FetchedAt)? _current;

    public async Task<FxRates> GetAsync(CancellationToken cancellationToken)
    {
        if (Fresh() is { } rates)
        {
            return rates;
        }

        await _refresh.WaitAsync(cancellationToken);
        try
        {
            if (Fresh() is { } fetchedMeanwhile)
            {
                return fetchedMeanwhile;
            }
            var latest = await client.GetLatestAsync(cancellationToken);
            _current = (latest, time.GetUtcNow());
            return latest;
        }
        finally
        {
            _refresh.Release();
        }
    }

    private FxRates? Fresh() =>
        _current is { } c && time.GetUtcNow() - c.FetchedAt < MaxAge ? c.Rates : null;
}
