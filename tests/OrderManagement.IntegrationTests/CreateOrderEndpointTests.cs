using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using OrderManagement.Api.Customers;
using OrderManagement.Api.Orders;
using Xunit;

namespace OrderManagement.IntegrationTests;

public class CreateOrderEndpointTests
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static readonly Guid MissingCustomerId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    [Fact]
    public async Task Get_root_names_the_create_routes_and_the_seeded_customer()
    {
        await using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/");
        var text = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("POST /api/orders", text, StringComparison.Ordinal);
        Assert.Contains("POST /api/orders/object", text, StringComparison.Ordinal);
        Assert.Contains(KnownCustomers.NorthwindId.ToString(), text, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_orders_returns_201_for_a_known_customer()
    {
        await using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/orders",
            new CreateOrderCommand(KnownCustomers.NorthwindId, "WIDGET-1", 2),
            Json);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var json = await response.Content.ReadAsStringAsync();
        Assert.Contains("\"orderId\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("\"OrderId\"", json, StringComparison.Ordinal);

        var body = await response.Content.ReadFromJsonAsync<OrderCreatedResponse>(Json);
        Assert.NotNull(body);
        Assert.Equal(KnownCustomers.NorthwindId, body.CustomerId);
        Assert.Equal("WIDGET-1", body.Sku);
        Assert.Equal(2, body.Quantity);
        Assert.NotEqual(Guid.Empty, body.OrderId);
        Assert.Contains(body.OrderId.ToString(), response.Headers.Location?.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_orders_returns_400_when_the_sku_is_blank()
    {
        var body = await PostAsync(new CreateOrderCommand(KnownCustomers.NorthwindId, " ", 2));

        Assert.Equal(HttpStatusCode.BadRequest, body.StatusCode);
        var problem = await body.Content.ReadFromJsonAsync<OrderValidationFailedResponse>(Json);
        Assert.NotNull(problem);
        Assert.Equal(OrderRules.SkuRequiredCode, problem.Code);
        Assert.Equal(OrderRules.SkuRequiredMessage, problem.Message);
    }

    [Fact]
    public async Task Post_orders_returns_400_when_the_quantity_is_outside_the_range()
    {
        var body = await PostAsync(new CreateOrderCommand(KnownCustomers.NorthwindId, "WIDGET-1", 0));

        Assert.Equal(HttpStatusCode.BadRequest, body.StatusCode);
        var problem = await body.Content.ReadFromJsonAsync<OrderValidationFailedResponse>(Json);
        Assert.NotNull(problem);
        Assert.Equal(OrderRules.QuantityOutOfRangeCode, problem.Code);
    }

    [Fact]
    public async Task Post_orders_returns_404_when_the_customer_is_missing()
    {
        var body = await PostAsync(new CreateOrderCommand(MissingCustomerId, "WIDGET-1", 2));

        Assert.Equal(HttpStatusCode.NotFound, body.StatusCode);
        var problem = await body.Content.ReadFromJsonAsync<CustomerNotFoundResponse>(Json);
        Assert.NotNull(problem);
        Assert.Equal(MissingCustomerId, problem.CustomerId);
        Assert.Equal(CreateOrderResultMapper.CustomerMissingMessage, problem.Message);
    }

    [Fact]
    public async Task Post_orders_validates_the_request_before_the_customer_lookup()
    {
        var body = await PostAsync(new CreateOrderCommand(MissingCustomerId, "", 2));

        Assert.Equal(HttpStatusCode.BadRequest, body.StatusCode);
    }

    private static async Task<HttpResponseMessage> PostAsync(CreateOrderCommand command)
    {
        await using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();
        return await client.PostAsJsonAsync("/api/orders", command, Json);
    }
}
