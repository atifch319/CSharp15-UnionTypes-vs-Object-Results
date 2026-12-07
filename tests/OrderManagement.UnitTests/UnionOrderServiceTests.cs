using OrderManagement.Api.Customers;
using OrderManagement.Api.Orders;
using Xunit;

namespace OrderManagement.UnitTests;

public class UnionOrderServiceTests
{
    private readonly UnionOrderService _orders = SampleOrders.CreateServices().Union;

    [Fact]
    public void Create_returns_OrderCreated_for_a_known_customer()
    {
        var result = _orders.Create(new CreateOrderCommand(KnownCustomers.NorthwindId, "WIDGET-1", 2));

        var created = Assert.IsType<OrderCreated>(result.Value);
        Assert.Equal(SampleOrders.OrderId, created.OrderId);
        Assert.Equal(KnownCustomers.NorthwindId, created.CustomerId);
        Assert.Equal("WIDGET-1", created.Sku);
        Assert.Equal(2, created.Quantity);
    }

    [Fact]
    public void Create_trims_the_sku_on_success()
    {
        var result = _orders.Create(new CreateOrderCommand(KnownCustomers.NorthwindId, " WIDGET-1 ", 2));

        var created = Assert.IsType<OrderCreated>(result.Value);
        Assert.Equal("WIDGET-1", created.Sku);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    public void Create_returns_OrderCreated_for_boundary_quantities(int quantity)
    {
        var result = _orders.Create(new CreateOrderCommand(KnownCustomers.NorthwindId, "WIDGET-1", quantity));

        var created = Assert.IsType<OrderCreated>(result.Value);
        Assert.Equal(quantity, created.Quantity);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void Create_returns_OrderValidationFailed_when_the_sku_is_blank(string sku)
    {
        var result = _orders.Create(new CreateOrderCommand(KnownCustomers.NorthwindId, sku, 2));

        var failed = Assert.IsType<OrderValidationFailed>(result.Value);
        Assert.Equal(OrderRules.SkuRequiredCode, failed.Code);
        Assert.Equal(OrderRules.SkuRequiredMessage, failed.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(101)]
    public void Create_returns_OrderValidationFailed_when_the_quantity_is_outside_1_to_100(int quantity)
    {
        var result = _orders.Create(new CreateOrderCommand(KnownCustomers.NorthwindId, "WIDGET-1", quantity));

        var failed = Assert.IsType<OrderValidationFailed>(result.Value);
        Assert.Equal(OrderRules.QuantityOutOfRangeCode, failed.Code);
        Assert.Equal(OrderRules.QuantityOutOfRangeMessage, failed.Message);
    }

    [Fact]
    public void Create_returns_CustomerNotFound_when_the_customer_is_missing()
    {
        var result = _orders.Create(new CreateOrderCommand(SampleOrders.MissingCustomerId, "WIDGET-1", 2));

        var missing = Assert.IsType<CustomerNotFound>(result.Value);
        Assert.Equal(SampleOrders.MissingCustomerId, missing.CustomerId);
    }

    [Fact]
    public void Create_reports_validation_failure_before_the_customer_lookup()
    {
        var result = _orders.Create(new CreateOrderCommand(SampleOrders.MissingCustomerId, "", 2));

        var failed = Assert.IsType<OrderValidationFailed>(result.Value);
        Assert.Equal(OrderRules.SkuRequiredCode, failed.Code);
    }
}
