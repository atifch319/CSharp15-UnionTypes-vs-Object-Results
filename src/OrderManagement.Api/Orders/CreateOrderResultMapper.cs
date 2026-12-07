namespace OrderManagement.Api.Orders;

public sealed record OrderCreatedResponse(Guid OrderId, Guid CustomerId, string Sku, int Quantity);

public sealed record OrderValidationFailedResponse(string Code, string Message);

public sealed record CustomerNotFoundResponse(Guid CustomerId, string Message);

public static class CreateOrderResultMapper
{
    public const string CustomerMissingMessage = "Customer was not found.";

    // One arm per case declared on CreateOrderResult. There is no discard.
    // A new case that is not handled here produces CS8509, which fails this build.
    // OrderCreated is HTTP 201, OrderValidationFailed is HTTP 400, CustomerNotFound is HTTP 404.
    public static IResult ToHttpResult(CreateOrderResult result) => result switch
    {
        OrderCreated created => Created(created),
        OrderValidationFailed failed => ValidationFailed(failed),
        CustomerNotFound missing => CustomerMissing(missing),
    };

    public static IResult Created(OrderCreated created)
    {
        var body = new OrderCreatedResponse(
            created.OrderId,
            created.CustomerId,
            created.Sku,
            created.Quantity);

        return Results.Created($"/api/orders/{created.OrderId}", body);
    }

    public static IResult ValidationFailed(OrderValidationFailed failed)
        => Results.BadRequest(new OrderValidationFailedResponse(failed.Code, failed.Message));

    public static IResult CustomerMissing(CustomerNotFound missing)
        => Results.NotFound(new CustomerNotFoundResponse(missing.CustomerId, CustomerMissingMessage));
}
