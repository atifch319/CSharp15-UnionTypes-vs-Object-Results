namespace QuickStart.Before;

public sealed record OrderCreated(Guid OrderId, Guid CustomerId, string Sku, int Quantity);

public sealed record OrderValidationFailed(string Code, string Message);

public sealed record CustomerNotFound(Guid CustomerId);

public sealed record CreateOrderCommand(Guid CustomerId, string Sku, int Quantity);

public sealed class ObjectOrderService
{
    public static readonly Guid SeededCustomerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid SampleOrderId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    private static readonly HashSet<Guid> Customers = [SeededCustomerId];

    // The compiler cannot infer the complete allowed set from the object return signature.
    // OrderCreated, OrderValidationFailed, and CustomerNotFound are not part of that signature.
    public object Create(CreateOrderCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Sku))
        {
            return new OrderValidationFailed("SkuRequired", "SKU is required.");
        }

        if (command.Quantity < 1 || command.Quantity > 100)
        {
            return new OrderValidationFailed("QuantityOutOfRange", "Quantity must be between 1 and 100.");
        }

        if (!Customers.Contains(command.CustomerId))
        {
            return new CustomerNotFound(command.CustomerId);
        }

        return new OrderCreated(SampleOrderId, command.CustomerId, command.Sku.Trim(), command.Quantity);
    }
}

public static class BeforeObjectExample
{
    public static void Run()
    {
        var service = new ObjectOrderService();
        Print(service.Create(new CreateOrderCommand(ObjectOrderService.SeededCustomerId, "WIDGET-1", 2)));
        Print(service.Create(new CreateOrderCommand(ObjectOrderService.SeededCustomerId, " ", 2)));
        Print(service.Create(new CreateOrderCommand(Guid.Parse("33333333-3333-3333-3333-333333333333"), "WIDGET-1", 2)));
    }

    // These are runtime checks. A new returned type still compiles, and this else branch stays.
    private static void Print(object result)
    {
        if (result is OrderCreated created)
        {
            Console.WriteLine($"BEFORE 201: order {created.OrderId} sku {created.Sku} quantity {created.Quantity}");
            return;
        }

        if (result is OrderValidationFailed failed)
        {
            Console.WriteLine($"BEFORE 400: {failed.Code}: {failed.Message}");
            return;
        }

        if (result is CustomerNotFound missing)
        {
            Console.WriteLine($"BEFORE 404: customer {missing.CustomerId} was not found");
            return;
        }

        var returned = result is null ? "null" : result.GetType().Name;
        Console.WriteLine($"BEFORE 500: unexpected {returned}");
    }
}
