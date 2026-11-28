namespace Orders;

public sealed record Order(string Id, string CustomerId, decimal Total, string Status);

/// <summary>Published after an order is placed, as camelCase JSON.</summary>
public sealed record OrderPlaced(string OrderId, string CustomerId, decimal Total);

/// <summary>Published after an order is cancelled, as camelCase JSON.</summary>
public sealed record OrderCancelled(string OrderId, string Reason);
