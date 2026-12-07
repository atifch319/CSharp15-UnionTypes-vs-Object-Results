# Create-order HTTP contract

Both routes accept the same JSON body and, for the three known outcomes, return the same status codes and bodies. The union route is `POST /api/orders`. The `object` route is `POST /api/orders/object`.

The bodies below are the response records in [CreateOrderResultMapper.cs](../src/OrderManagement.Api/Orders/CreateOrderResultMapper.cs). [Program.cs](../src/OrderManagement.Api/Program.cs) serializes them with camelCase property names. The union type is not the JSON payload.

## Request

`POST /api/orders` and `POST /api/orders/object`

```json
{
  "customerId": "11111111-1111-1111-1111-111111111111",
  "sku": "WIDGET-1",
  "quantity": 2
}
```

`11111111-1111-1111-1111-111111111111` is the only seeded customer. Rules, in order:

1. SKU must not be blank. Otherwise `OrderValidationFailed` with code `SkuRequired`.
2. Quantity must be from 1 to 100. Otherwise `OrderValidationFailed` with code `QuantityOutOfRange`.
3. The customer must exist. Otherwise `CustomerNotFound`.
4. Otherwise `OrderCreated`. The stored SKU is trimmed.

## OrderCreated — HTTP 201

`Location` is `/api/orders/{orderId}`.

```json
{
  "orderId": "22222222-2222-2222-2222-222222222222",
  "customerId": "11111111-1111-1111-1111-111111111111",
  "sku": "WIDGET-1",
  "quantity": 2
}
```

The running API generates `orderId`. The QuickStart sample uses the fixed id shown here.

## OrderValidationFailed — HTTP 400

```json
{
  "code": "SkuRequired",
  "message": "SKU is required."
}
```

Quantity failures use code `QuantityOutOfRange` and message `Quantity must be between 1 and 100.`

## CustomerNotFound — HTTP 404

```json
{
  "customerId": "33333333-3333-3333-3333-333333333333",
  "message": "Customer was not found."
}
```

## Object route only — HTTP 500

`POST /api/orders/object` has a final branch for a runtime value that is not one of the three records. The service in this repository does not return such a value. The branch is covered by [CreateOrderResultMapperTests.cs](../tests/OrderManagement.UnitTests/CreateOrderResultMapperTests.cs). The union route has no matching branch, because `CreateOrderResult` only allows the three cases.

Integration coverage for 201, 400, and 404 is in [CreateOrderEndpointTests.cs](../tests/OrderManagement.IntegrationTests/CreateOrderEndpointTests.cs) and [ObjectOrderEndpointTests.cs](../tests/OrderManagement.IntegrationTests/ObjectOrderEndpointTests.cs).
