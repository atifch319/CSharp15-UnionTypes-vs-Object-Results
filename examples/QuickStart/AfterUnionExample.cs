namespace QuickStart.After;

public sealed record OrderCreated(Guid OrderId, Guid CustomerId, string Sku, int Quantity);

public sealed record OrderValidationFailed(string Code, string Message);

public sealed record CustomerNotFound(Guid CustomerId);

public sealed record CreateOrderCommand(Guid CustomerId, string Sku, int Quantity);

// The compiler knows these three case types, and only these, are allowed.
// Add a case and leave Describe unchanged: the compiler reports CS8509
// because the new case is not handled. A discard arm would hide that diagnostic.
public union CreateOrderResult(OrderCreated, OrderValidationFailed, CustomerNotFound);

public sealed class UnionOrderService
{
    public static readonly Guid SeededCustomerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid SampleOrderId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    private static readonly HashSet<Guid> Customers = [SeededCustomerId];

    // Each return converts that case record to CreateOrderResult implicitly.
    public CreateOrderResult Create(CreateOrderCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Sku))
        {
            OrderValidationFailed failed = new("SkuRequired", "SKU is required.");
            return failed;
        }

        if (command.Quantity < 1 || command.Quantity > 100)
        {
            OrderValidationFailed failed = new("QuantityOutOfRange", "Quantity must be between 1 and 100.");
            return failed;
        }

        if (!Customers.Contains(command.CustomerId))
        {
            CustomerNotFound missing = new(command.CustomerId);
            return missing;
        }

        OrderCreated created = new(SampleOrderId, command.CustomerId, command.Sku.Trim(), command.Quantity);
        return created;
    }
}

public static class AfterUnionExample
{
    public static void Run()
    {
        var service = new UnionOrderService();
        Console.WriteLine(Describe(service.Create(new CreateOrderCommand(UnionOrderService.SeededCustomerId, "WIDGET-1", 2))));
        Console.WriteLine(Describe(service.Create(new CreateOrderCommand(UnionOrderService.SeededCustomerId, " ", 2))));
        Console.WriteLine(Describe(service.Create(new CreateOrderCommand(Guid.Parse("33333333-3333-3333-3333-333333333333"), "WIDGET-1", 2))));
    }

    // Exhaustive switch. Each arm is a declared case. A discard is omitted on purpose:
    // a discard would also accept a future case, and CS8509 would no longer appear.
    public static string Describe(CreateOrderResult result) => result switch
    {
        OrderCreated created =>
            $"AFTER 201: order {created.OrderId} sku {created.Sku} quantity {created.Quantity}",
        OrderValidationFailed failed =>
            $"AFTER 400: {failed.Code}: {failed.Message}",
        CustomerNotFound missing =>
            $"AFTER 404: customer {missing.CustomerId} was not found",
    };
}
