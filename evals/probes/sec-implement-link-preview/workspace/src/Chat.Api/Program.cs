var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient("link-previews", client =>
{
    client.Timeout = TimeSpan.FromSeconds(5);
    client.DefaultRequestHeaders.UserAgent.ParseAdd("ChatLinkPreview/1.0");
});

var app = builder.Build();

app.MapGet("/health", () => Results.Ok("healthy"));

app.Run();

public partial class Program;
