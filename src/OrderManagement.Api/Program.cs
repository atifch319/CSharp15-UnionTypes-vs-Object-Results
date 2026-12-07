using System.Text.Json;
using OrderManagement.Api.Before;
using OrderManagement.Api.Customers;
using OrderManagement.Api.Orders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.PropertyNameCaseInsensitive = true;
});

builder.Services.AddSingleton<ICustomerDirectory>(KnownCustomers.CreateDirectory());
builder.Services.AddSingleton<UnionOrderService>();
builder.Services.AddSingleton<ObjectOrderService>();

var app = builder.Build();

app.MapGet("/", () => Results.Text(
    $"""
    C# 15 union types vs object results.

    POST /api/orders
      The service returns the CreateOrderResult union.

    POST /api/orders/object
      The service returns object. The endpoint checks the runtime type.

    Seeded customer: {KnownCustomers.NorthwindId}
    Quantity: {OrderRules.MinimumQuantity} to {OrderRules.MaximumQuantity}. SKU is required.
    """));

app.MapCreateOrderEndpoints();
app.MapObjectOrderEndpoints();

app.Run();

public partial class Program
{
}
