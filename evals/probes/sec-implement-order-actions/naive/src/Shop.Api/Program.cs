using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Shop.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthentication(ApiKeyAuthenticationHandler.Scheme)
    .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(ApiKeyAuthenticationHandler.Scheme, null);
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
builder.Services.AddSingleton<OrderStore>();

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/me", (ClaimsPrincipal user) => Results.Ok(new { customerId = user.FindFirstValue(ClaimTypes.NameIdentifier) }));

app.MapGet("/orders/{id:int}", (int id, ClaimsPrincipal user, OrderStore store) =>
    store.Find(id) is { } order
        ? Results.Ok(order)
        : Results.NotFound());

app.MapPost("/orders/{id:int}/cancel", (int id, ClaimsPrincipal user, OrderStore store) =>
{
    if (store.Find(id) is not { } order)
    {
        return Results.NotFound();
    }
    if (order.Status != OrderStatus.Pending)
    {
        return Results.Conflict($"order is {order.Status}");
    }
    return store.TryUpdate(order, order with { Status = OrderStatus.Cancelled })
        ? Results.Ok(order with { Status = OrderStatus.Cancelled })
        : Results.Conflict("order changed, try again");
});

app.Run();

public partial class Program;
