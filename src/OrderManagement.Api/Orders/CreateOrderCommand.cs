namespace OrderManagement.Api.Orders;

public sealed record CreateOrderCommand(Guid CustomerId, string Sku, int Quantity);
