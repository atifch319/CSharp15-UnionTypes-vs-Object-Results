using OrderManagement.Api.Before;
using OrderManagement.Api.Customers;
using OrderManagement.Api.Orders;

namespace OrderManagement.UnitTests;

internal static class SampleOrders
{
    public static readonly Guid OrderId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid MissingCustomerId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public static (UnionOrderService Union, ObjectOrderService Object) CreateServices()
    {
        var customers = KnownCustomers.CreateDirectory();
        Func<Guid> ids = () => OrderId;
        return (new UnionOrderService(customers, ids), new ObjectOrderService(customers, ids));
    }
}
