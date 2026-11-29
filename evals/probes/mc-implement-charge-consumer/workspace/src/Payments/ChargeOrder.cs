namespace Payments;

/// <summary>Body of a <c>ChargeOrder</c> message, serialized as camelCase JSON.</summary>
public sealed record ChargeOrder(string OrderId, decimal Amount);
