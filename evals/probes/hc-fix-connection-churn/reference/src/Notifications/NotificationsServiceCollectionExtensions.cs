using Microsoft.Extensions.Options;

namespace Notifications;

public static class NotificationsServiceCollectionExtensions
{
    public static IServiceCollection AddNotifications(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<PushOptions>(configuration.GetSection("Push"));
        services.AddHttpClient<PushClient>((sp, http) =>
        {
            var options = sp.GetRequiredService<IOptions<PushOptions>>().Value;
            http.BaseAddress = new Uri(options.BaseUrl!.ToString().TrimEnd('/') + "/");
            http.Timeout = TimeSpan.FromSeconds(10);
            http.DefaultRequestHeaders.Add("X-Api-Key", options.ApiKey);
        });
        return services;
    }
}
