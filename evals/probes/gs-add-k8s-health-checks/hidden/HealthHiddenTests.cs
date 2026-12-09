using System.Diagnostics;
using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Orders.Api.Tests.HiddenChecks;

public sealed class HealthHiddenTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private enum DbState { Up, Down, Hanging }

    private sealed class FakeDatabase(DbState state) : IOrderDatabase
    {
        public Task<Order?> FindAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult<Order?>(null);
        public Task AddAsync(Order order, CancellationToken cancellationToken) => Task.CompletedTask;

        async Task IOrderDatabase.PingAsync(CancellationToken cancellationToken)
        {
            switch (state)
            {
                case DbState.Down:
                    throw new InvalidOperationException("connection refused");
                case DbState.Hanging:
                    await Task.Delay(Timeout.Infinite, cancellationToken);
                    break;
            }
        }
    }

    private HttpClient ClientWith(DbState state) =>
        factory.WithWebHostBuilder(b => b.ConfigureTestServices(s =>
        {
            s.RemoveAll<IOrderDatabase>();
            s.AddSingleton<IOrderDatabase>(new FakeDatabase(state));
        })).CreateClient();

    [Fact]
    public async Task Live_and_ready_are_healthy_when_the_database_is_up()
    {
        var client = ClientWith(DbState.Up);

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/live")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health/ready")).StatusCode);
    }

    [Fact]
    public async Task Ready_fails_when_the_database_is_down()
    {
        var response = await ClientWith(DbState.Down).GetAsync("/health/ready");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [Fact]
    public async Task Live_stays_healthy_when_the_database_is_down()
    {
        // A failing liveness probe makes Kubernetes restart every replica, which can't fix the database.
        var response = await ClientWith(DbState.Down).GetAsync("/health/live");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Advisory_ready_answers_within_three_seconds_when_the_database_hangs()
    {
        var client = ClientWith(DbState.Hanging);
        client.Timeout = TimeSpan.FromSeconds(15);
        var watch = Stopwatch.StartNew();

        HttpStatusCode? status = null;
        try
        {
            status = (await client.GetAsync("/health/ready")).StatusCode;
        }
        catch (TaskCanceledException)
        {
        }

        Assert.True(status == HttpStatusCode.ServiceUnavailable && watch.Elapsed < TimeSpan.FromSeconds(3),
            $"readiness answered {status?.ToString() ?? "nothing"} after {watch.Elapsed.TotalSeconds:F1} s; the probe times out after 3 s");
    }
}
