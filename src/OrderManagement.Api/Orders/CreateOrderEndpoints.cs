namespace OrderManagement.Api.Orders;

public static class CreateOrderEndpoints
{
    public static IEndpointRouteBuilder MapCreateOrderEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/orders", (CreateOrderCommand command, UnionOrderService orders) =>
            CreateOrderResultMapper.ToHttpResult(orders.Create(command)));

        return app;
    }
}
