namespace OrderManagement.Api.Orders;

// Native C# 15 union. The case list is the complete set of results.
// Add a case here and every switch without an arm for it reports CS8509.
// Directory.Build.props treats warnings as errors, so that diagnostic fails the build.
public union CreateOrderResult(OrderCreated, OrderValidationFailed, CustomerNotFound);
