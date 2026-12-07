using OrderManagement.Api.Customers;
using OrderManagement.Api.Orders;

namespace OrderManagement.Api.Before;

public sealed class ObjectOrderService
{
    private readonly ICustomerDirectory _customers;
    private readonly Func<Guid> _newOrderId;

    public ObjectOrderService(ICustomerDirectory customers, Func<Guid>? newOrderId = null)
    {
        _customers = customers;
        _newOrderId = newOrderId ?? Guid.NewGuid;
    }

    // The signature is object. The compiler cannot infer the complete allowed set
    // (OrderCreated, OrderValidationFailed, CustomerNotFound) from that return type.
    public object Create(CreateOrderCommand command)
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
