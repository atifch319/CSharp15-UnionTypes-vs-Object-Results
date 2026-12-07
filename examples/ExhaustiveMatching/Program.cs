var created = Describe(new OrderCreated(Guid.Parse("22222222-2222-2222-2222-222222222222"), "WIDGET-1"));
var invalid = Describe(new OrderValidationFailed("SkuRequired", "SKU is required."));
var missing = Describe(new CustomerNotFound(Guid.Parse("33333333-3333-3333-3333-333333333333")));

Console.WriteLine(created);
Console.WriteLine(invalid);
Console.WriteLine(missing);

// Each argument converts implicitly from the case record to CreateOrderResult.
// The switch lists every declared case and has no discard, so it is exhaustive.
// Adding a case to the union without an arm here reports CS8509.
// A discard arm would accept that new case and hide that diagnostic.
static string Describe(CreateOrderResult result) => result switch
{
    OrderCreated order => $"201 order {order.OrderId} sku {order.Sku}",
    OrderValidationFailed failed => $"400 {failed.Code}: {failed.Message}",
    CustomerNotFound notFound => $"404 customer {notFound.CustomerId} was not found",
};

sealed record OrderCreated(Guid OrderId, string Sku);
sealed record OrderValidationFailed(string Code, string Message);
sealed record CustomerNotFound(Guid CustomerId);

union CreateOrderResult(OrderCreated, OrderValidationFailed, CustomerNotFound);
