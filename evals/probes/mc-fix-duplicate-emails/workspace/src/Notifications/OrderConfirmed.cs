namespace Notifications;

/// <summary>Body of an <c>OrderConfirmed</c> message, serialized as camelCase JSON.</summary>
public sealed record OrderConfirmed(string OrderId, string CustomerEmail, decimal Total);
