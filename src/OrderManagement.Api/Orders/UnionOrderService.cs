using OrderManagement.Api.Customers;

namespace OrderManagement.Api.Orders;

public sealed class UnionOrderService
{
    private readonly ICustomerDirectory _customers;
    private readonly Func<Guid> _newOrderId;

    public UnionOrderService(ICustomerDirectory customers, Func<Guid>? newOrderId = null)
    {
        _customers = customers;
        _newOrderId = newOrderId ?? Guid.NewGuid;
    }

    // Each return uses the implicit conversion from that case record to CreateOrderResult.
    public CreateOrderResult Create(CreateOrderCommand command)
    {
        if (OrderRules.Validate(command) is { } failed)
        {
            return failed;
        }

        if (!_customers.Exists(command.CustomerId))
        {
            return new CustomerNotFound(command.CustomerId);
        }

        return new OrderCreated(
            _newOrderId(),
            command.CustomerId,
            command.Sku.Trim(),
            command.Quantity);
    }
}
