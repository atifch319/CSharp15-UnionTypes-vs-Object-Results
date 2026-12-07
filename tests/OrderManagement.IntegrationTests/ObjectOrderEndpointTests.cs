using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using OrderManagement.Api.Customers;
using OrderManagement.Api.Orders;
using Xunit;

namespace OrderManagement.IntegrationTests;

public class ObjectOrderEndpointTests
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static readonly Guid MissingCustomerId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    [Fact]
    public async Task Post_object_orders_returns_201_for_a_known_customer()
    {
        var response = await PostAsync(new CreateOrderCommand(KnownCustomers.NorthwindId, "WIDGET-1", 2));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<OrderCreatedResponse>(Json);
        Assert.NotNull(body);
        Assert.Equal(KnownCustomers.NorthwindId, body.CustomerId);
        Assert.Equal("WIDGET-1", body.Sku);
        Assert.Equal(2, body.Quantity);
        Assert.NotEqual(Guid.Empty, body.OrderId);
    }

    [Fact]
    public async Task Post_object_orders_returns_400_when_the_sku_is_blank()
    {
        var response = await PostAsync(new CreateOrderCommand(KnownCustomers.NorthwindId, " ", 2));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<OrderValidationFailedResponse>(Json);
        Assert.NotNull(body);
        Assert.Equal(OrderRules.SkuRequiredCode, body.Code);
    }

    [Fact]
    public async Task Post_object_orders_returns_404_when_the_customer_is_missing()
    {
        var response = await PostAsync(new CreateOrderCommand(MissingCustomerId, "WIDGET-1", 2));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<CustomerNotFoundResponse>(Json);
        Assert.NotNull(body);
        Assert.Equal(MissingCustomerId, body.CustomerId);
        Assert.Equal(CreateOrderResultMapper.CustomerMissingMessage, body.Message);
    }

    private static async Task<HttpResponseMessage> PostAsync(CreateOrderCommand command)
    {
        await using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();
        return await client.PostAsJsonAsync("/api/orders/object", command, Json);
    }
}
