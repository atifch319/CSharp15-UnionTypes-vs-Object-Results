namespace OrderManagement.Api.Orders;

public static class OrderRules
{
    public const int MinimumQuantity = 1;
    public const int MaximumQuantity = 100;
    public const string SkuRequiredCode = "SkuRequired";
    public const string SkuRequiredMessage = "SKU is required.";
    public const string QuantityOutOfRangeCode = "QuantityOutOfRange";
    public const string QuantityOutOfRangeMessage = "Quantity must be between 1 and 100.";

    public static OrderValidationFailed? Validate(CreateOrderCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Sku))
        {
            return new OrderValidationFailed(SkuRequiredCode, SkuRequiredMessage);
        }

        if (command.Quantity < MinimumQuantity || command.Quantity > MaximumQuantity)
        {
            return new OrderValidationFailed(QuantityOutOfRangeCode, QuantityOutOfRangeMessage);
        }

        return null;
    }
}
