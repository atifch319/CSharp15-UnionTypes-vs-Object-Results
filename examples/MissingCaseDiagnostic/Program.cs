var service = new SampleOrderService();
Console.WriteLine(Describe(service.Create("WIDGET-1", knownCustomer: true)));
Console.WriteLine(Describe(service.Create(" ", knownCustomer: true)));
Console.WriteLine(Describe(service.Create("WIDGET-1", knownCustomer: false)));

// Describe handles the original three cases. It has no discard.
// Build with -p:ShowMissingCase=true to add PaymentDeclined to the union.
// Describe then has no arm for that case, and the compiler reports CS8509 on this switch.
static string Describe(CreateOrderResult result) => result switch
{
    OrderCreated created => $"201 order {created.OrderId}",
    OrderValidationFailed failed => $"400 {failed.Code}: {failed.Message}",
    CustomerNotFound missing => $"404 customer {missing.CustomerId} was not found",
};

sealed class SampleOrderService
{
    private static readonly Guid OrderId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid CustomerId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public CreateOrderResult Create(string sku, bool knownCustomer)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            return new OrderValidationFailed("SkuRequired", "SKU is required.");
        }

        if (!knownCustomer)
        {
            return new CustomerNotFound(CustomerId);
        }

        return new OrderCreated(OrderId);
    }
}

sealed record OrderCreated(Guid OrderId);
sealed record OrderValidationFailed(string Code, string Message);
sealed record CustomerNotFound(Guid CustomerId);

#if SHOW_MISSING_CASE
sealed record PaymentDeclined(string Reason);
union CreateOrderResult(OrderCreated, OrderValidationFailed, CustomerNotFound, PaymentDeclined);
#else
union CreateOrderResult(OrderCreated, OrderValidationFailed, CustomerNotFound);
#endif
