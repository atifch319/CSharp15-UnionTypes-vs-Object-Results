namespace OrderManagement.Api.Orders;

// These records do not share a base type. CreateOrderResult is what groups them.
public sealed record OrderCreated(Guid OrderId, Guid CustomerId, string Sku, int Quantity);

public sealed record OrderValidationFailed(string Code, string Message);

public sealed record CustomerNotFound(Guid CustomerId);
