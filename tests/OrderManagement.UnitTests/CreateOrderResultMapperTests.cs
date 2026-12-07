using Microsoft.AspNetCore.Http;
using OrderManagement.Api.Before;
using OrderManagement.Api.Customers;
using OrderManagement.Api.Orders;
using Xunit;

namespace OrderManagement.UnitTests;

public class CreateOrderResultMapperTests
{
    [Fact]
    public void Maps_OrderCreated_to_201()
    {
        CreateOrderResult result = new OrderCreated(SampleOrders.OrderId, KnownCustomers.NorthwindId, "WIDGET-1", 2);

        var http = CreateOrderResultMapper.ToHttpResult(result);

        Assert.Equal(StatusCodes.Status201Created, StatusCode(http));
        var body = Assert.IsType<OrderCreatedResponse>(Value(http));
        Assert.Equal(SampleOrders.OrderId, body.OrderId);
        Assert.Equal(KnownCustomers.NorthwindId, body.CustomerId);
        Assert.Equal("WIDGET-1", body.Sku);
        Assert.Equal(2, body.Quantity);
    }

    [Fact]
    public void Maps_OrderValidationFailed_to_400()
    {
        CreateOrderResult result = new OrderValidationFailed(OrderRules.SkuRequiredCode, OrderRules.SkuRequiredMessage);

        var http = CreateOrderResultMapper.ToHttpResult(result);

        Assert.Equal(StatusCodes.Status400BadRequest, StatusCode(http));
        var body = Assert.IsType<OrderValidationFailedResponse>(Value(http));
        Assert.Equal(OrderRules.SkuRequiredCode, body.Code);
        Assert.Equal(OrderRules.SkuRequiredMessage, body.Message);
    }

    [Fact]
    public void Maps_CustomerNotFound_to_404()
    {
        CreateOrderResult result = new CustomerNotFound(SampleOrders.MissingCustomerId);

        var http = CreateOrderResultMapper.ToHttpResult(result);

        Assert.Equal(StatusCodes.Status404NotFound, StatusCode(http));
        var body = Assert.IsType<CustomerNotFoundResponse>(Value(http));
        Assert.Equal(SampleOrders.MissingCustomerId, body.CustomerId);
        Assert.Equal(CreateOrderResultMapper.CustomerMissingMessage, body.Message);
    }

    [Fact]
    public void Object_caller_maps_the_same_three_outcomes()
    {
        IResult created = ObjectOrderResults.Map(new OrderCreated(SampleOrders.OrderId, KnownCustomers.NorthwindId, "WIDGET-1", 2));
        IResult invalid = ObjectOrderResults.Map(new OrderValidationFailed(OrderRules.QuantityOutOfRangeCode, OrderRules.QuantityOutOfRangeMessage));
        IResult missing = ObjectOrderResults.Map(new CustomerNotFound(SampleOrders.MissingCustomerId));

        Assert.Equal(StatusCodes.Status201Created, StatusCode(created));
        Assert.Equal(StatusCodes.Status400BadRequest, StatusCode(invalid));
        Assert.Equal(StatusCodes.Status404NotFound, StatusCode(missing));
    }

    [Fact]
    public void Object_caller_returns_500_for_an_unexpected_runtime_type()
    {
        var http = ObjectOrderResults.Map("not-an-outcome");

        Assert.Equal(StatusCodes.Status500InternalServerError, StatusCode(http));
    }

    private static int? StatusCode(IResult result)
        => Assert.IsAssignableFrom<IStatusCodeHttpResult>(result).StatusCode;

    private static object? Value(IResult result)
        => Assert.IsAssignableFrom<IValueHttpResult>(result).Value;
}
