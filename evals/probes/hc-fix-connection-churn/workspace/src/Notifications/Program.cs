using Notifications;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddNotifications(builder.Configuration);

var app = builder.Build();

app.MapPost("/notifications", async (NotificationRequest request, PushClient push, CancellationToken ct) =>
{
    await push.SendAsync(request.DeviceToken, request.Message, ct);
    return Results.Accepted();
});

app.Run();

public sealed record NotificationRequest(string DeviceToken, string Message);
