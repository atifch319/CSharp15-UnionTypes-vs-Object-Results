# QuickStart — object result vs C# 15 union

A shop accepts an order for a customer. The operation has three known endings:

- The order is stored (`OrderCreated`).
- The SKU is blank, or the quantity is outside 1 to 100 (`OrderValidationFailed`).
- The customer id is not in the directory (`CustomerNotFound`).

[BeforeObjectExample.cs](BeforeObjectExample.cs) returns `object`. [AfterUnionExample.cs](AfterUnionExample.cs) returns a native C# 15 union. The business rules in the two files match. The records are repeated in each file so you can read one file without jumping.

## The two signatures

BEFORE:

```csharp
public object Create(CreateOrderCommand command);
```

AFTER:

```csharp
public union CreateOrderResult(OrderCreated, OrderValidationFailed, CustomerNotFound);

public CreateOrderResult Create(CreateOrderCommand command);
```

## What changes

**What `object` creates.** `Create` in [BeforeObjectExample.cs](BeforeObjectExample.cs) returns `object`. The signature does not list `OrderCreated`, `OrderValidationFailed`, or `CustomerNotFound`, so the compiler accepts any reference as the return value. The caller tests the runtime type with `is` and keeps a final branch, because some other type can still show up. Returning a new type does not fail the build at that caller.

**How the union restricts the result.** [AfterUnionExample.cs](AfterUnionExample.cs) declares `public union CreateOrderResult(OrderCreated, OrderValidationFailed, CustomerNotFound);`. Those three case types are the only values the union accepts. Returning one of them converts that record to `CreateOrderResult`. A type that is not a declared case does not get that conversion.

**How exhaustive matching finds a missing case.** `Describe` has one arm for each declared case and no discard arm, so the compiler treats the switch as complete. Add a case to the union and leave `Describe` unchanged, and the compiler reports CS8509 on that switch. [MissingCaseDiagnostic](../MissingCaseDiagnostic/README.md) does this with `PaymentDeclined`. A discard arm would accept the new case and hide CS8509.

The union makes the allowed results part of the type. It is not automatically a performance optimization. This example does not measure allocations or throughput.

These files print text. They do not define an HTTP or JSON contract. The API maps each case to a status code and a response record in code. See [the API contract](../../docs/api-contract.md) and [the serialization note](../../docs/serialization.md).

## Run

From the repository root:

```powershell
dotnet run --project examples/QuickStart
```

The program prints:

```text
Order create: object return compared with a C# 15 union.

BEFORE 201: order 22222222-2222-2222-2222-222222222222 sku WIDGET-1 quantity 2
BEFORE 400: SkuRequired: SKU is required.
BEFORE 404: customer 33333333-3333-3333-3333-333333333333 was not found

AFTER 201: order 22222222-2222-2222-2222-222222222222 sku WIDGET-1 quantity 2
AFTER 400: SkuRequired: SKU is required.
AFTER 404: customer 33333333-3333-3333-3333-333333333333 was not found
```

`Program.cs` calls `BeforeObjectExample.Run` and `AfterUnionExample.Run`. The project targets `net11.0` and uses C# 15 from [Directory.Build.props](../../Directory.Build.props). It does not set `LangVersion` to `preview`.

## Where the full version lives

| Piece | File |
| --- | --- |
| `object` service | [ObjectOrderService.cs](../../src/OrderManagement.Api/Before/ObjectOrderService.cs) |
| Runtime checks and `POST /api/orders/object` | [ObjectOrderEndpoint.cs](../../src/OrderManagement.Api/Before/ObjectOrderEndpoint.cs) |
| Union declaration | [CreateOrderResult.cs](../../src/OrderManagement.Api/Orders/CreateOrderResult.cs) |
| Union service | [UnionOrderService.cs](../../src/OrderManagement.Api/Orders/UnionOrderService.cs) |
| Exhaustive HTTP mapping | [CreateOrderResultMapper.cs](../../src/OrderManagement.Api/Orders/CreateOrderResultMapper.cs) |
| Tests | [Unit tests](../../tests/OrderManagement.UnitTests/) and [integration tests](../../tests/OrderManagement.IntegrationTests/) |

More examples: [ExhaustiveMatching](../ExhaustiveMatching/README.md) and [MissingCaseDiagnostic](../MissingCaseDiagnostic/README.md). Repository map: [root README](../../README.md).
