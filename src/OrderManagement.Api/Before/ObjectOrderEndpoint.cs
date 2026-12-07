using OrderManagement.Api.Orders;

namespace OrderManagement.Api.Before;

public static class ObjectOrderResults
{
    // Runtime type tests. The compiler does not know which objects Create may return,
    // so the final branch has to exist for every other runtime value.
    public static IResult Map(object? result)
    {
        if (result is OrderCreated created)
        {
            return CreateOrderResultMapper.Created(created);
        }

        if (result is OrderValidationFailed failed)
        {
            return CreateOrderResultMapper.ValidationFailed(failed);
        }

        if (result is CustomerNotFound missing)
        {
            return CreateOrderResultMapper.CustomerMissing(missing);
        }

        var returned = result is null ? "null" : result.GetType().Name;
        return Results.Problem(
            title: "Unexpected order result",
            detail: $"The service returned {returned}. An object return type does not limit the result to the three known outcomes.",
            statusCode: StatusCodes.Status500InternalServerError);
    }
}

public static class ObjectOrderEndpoint
{
    public static IEndpointRouteBuilder MapObjectOrderEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/orders/object", (CreateOrderCommand command, ObjectOrderService orders) =>
            ObjectOrderResults.Map(orders.Create(command)));

        return app;
    }
}
