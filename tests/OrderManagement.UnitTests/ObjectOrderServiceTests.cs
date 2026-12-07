using OrderManagement.Api.Before;
using OrderManagement.Api.Customers;
using OrderManagement.Api.Orders;
using Xunit;

namespace OrderManagement.UnitTests;

public class ObjectOrderServiceTests
{
    private readonly ObjectOrderService _orders = SampleOrders.CreateServices().Object;

    [Fact]
    public void Create_returns_OrderCreated_for_a_known_customer()
    {
        var result = _orders.Create(new CreateOrderCommand(KnownCustomers.NorthwindId, "WIDGET-1", 2));

        var created = Assert.IsType<OrderCreated>(result);
        Assert.Equal(SampleOrders.OrderId, created.OrderId);
        Assert.Equal("WIDGET-1", created.Sku);
        Assert.Equal(2, created.Quantity);
    }

    [Fact]
    public void Create_returns_OrderValidationFailed_when_the_sku_is_blank()
    {
        var result = _orders.Create(new CreateOrderCommand(KnownCustomers.NorthwindId, " ", 2));

        var failed = Assert.IsType<OrderValidationFailed>(result);
        Assert.Equal(OrderRules.SkuRequiredCode, failed.Code);
        Assert.Equal(OrderRules.SkuRequiredMessage, failed.Message);
    }

    [Fact]
    public void Create_returns_CustomerNotFound_when_the_customer_is_missing()
    {
        var result = _orders.Create(new CreateOrderCommand(SampleOrders.MissingCustomerId, "WIDGET-1", 2));

        var missing = Assert.IsType<CustomerNotFound>(result);
        Assert.Equal(SampleOrders.MissingCustomerId, missing.CustomerId);
    }

    [Theory]
    [MemberData(nameof(SharedCommands))]
    public void Create_matches_the_union_service_for_the_same_command(CreateOrderCommand command)
    {
        var (union, objects) = SampleOrders.CreateServices();

        Assert.Equal(union.Create(command).Value, objects.Create(command));
    }

    public static IEnumerable<object[]> SharedCommands()
    {
        yield return new object[] { new CreateOrderCommand(KnownCustomers.NorthwindId, "WIDGET-1", 2) };
        yield return new object[] { new CreateOrderCommand(KnownCustomers.NorthwindId, " WIDGET-1 ", 100) };
        yield return new object[] { new CreateOrderCommand(KnownCustomers.NorthwindId, " ", 2) };
        yield return new object[] { new CreateOrderCommand(KnownCustomers.NorthwindId, "WIDGET-1", 0) };
        yield return new object[] { new CreateOrderCommand(SampleOrders.MissingCustomerId, "WIDGET-1", 2) };
        yield return new object[] { new CreateOrderCommand(SampleOrders.MissingCustomerId, "", 2) };
    }
}
