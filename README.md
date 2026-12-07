# C# 15 Union Types vs object Results

An order service can finish as OrderCreated, OrderValidationFailed, or CustomerNotFound. Returning `object` hides that set. A native C# 15 union names it.

## 🚀 Start Here — See the Code in 2 Minutes

The comparison is an order-create operation. Open the BEFORE files, then the AFTER files.

- **BEFORE:** [ObjectOrderService.cs](src/OrderManagement.Api/Before/ObjectOrderService.cs) returns `object`. [ObjectOrderEndpoint.cs](src/OrderManagement.Api/Before/ObjectOrderEndpoint.cs) checks the runtime type. The short copy is [BeforeObjectExample.cs](examples/QuickStart/BeforeObjectExample.cs).
- **AFTER:** [CreateOrderResult.cs](src/OrderManagement.Api/Orders/CreateOrderResult.cs) declares the union. [UnionOrderService.cs](src/OrderManagement.Api/Orders/UnionOrderService.cs) returns `CreateOrderResult`. [CreateOrderResultMapper.cs](src/OrderManagement.Api/Orders/CreateOrderResultMapper.cs) handles every case. The short copy is [AfterUnionExample.cs](examples/QuickStart/AfterUnionExample.cs).

| What you want | Where it is |
| --- | --- |
| BEFORE: the method returning `object` | [ObjectOrderService.cs](src/OrderManagement.Api/Before/ObjectOrderService.cs) |
| BEFORE: the caller runtime type checks | [ObjectOrderEndpoint.cs](src/OrderManagement.Api/Before/ObjectOrderEndpoint.cs) |
| AFTER: the native union declaration | [CreateOrderResult.cs](src/OrderManagement.Api/Orders/CreateOrderResult.cs) and the three records in [OrderOutcomes.cs](src/OrderManagement.Api/Orders/OrderOutcomes.cs) |
| AFTER: the service returning `CreateOrderResult` | [UnionOrderService.cs](src/OrderManagement.Api/Orders/UnionOrderService.cs) |
| AFTER: exhaustive switch | [CreateOrderResultMapper.cs](src/OrderManagement.Api/Orders/CreateOrderResultMapper.cs) |
| API mapping to HTTP 201, 400, and 404 | The same [CreateOrderResultMapper.cs](src/OrderManagement.Api/Orders/CreateOrderResultMapper.cs) switch. Routes: [POST /api/orders](src/OrderManagement.Api/Orders/CreateOrderEndpoints.cs) and [POST /api/orders/object](src/OrderManagement.Api/Before/ObjectOrderEndpoint.cs) |
| Unit tests for all three outcomes | [UnionOrderServiceTests.cs](tests/OrderManagement.UnitTests/UnionOrderServiceTests.cs), [ObjectOrderServiceTests.cs](tests/OrderManagement.UnitTests/ObjectOrderServiceTests.cs), and [CreateOrderResultMapperTests.cs](tests/OrderManagement.UnitTests/CreateOrderResultMapperTests.cs) |
| Integration tests / API endpoints | [CreateOrderEndpointTests.cs](tests/OrderManagement.IntegrationTests/CreateOrderEndpointTests.cs) and [ObjectOrderEndpointTests.cs](tests/OrderManagement.IntegrationTests/ObjectOrderEndpointTests.cs) |

Smaller copies of the before and after code, made to run on their own: [examples/README.md](examples/README.md) and [examples/QuickStart/README.md](examples/QuickStart/README.md).

## Requirements

- **.NET 11 SDK.** [global.json](global.json) selects SDK `11.0.100` and allows a later SDK in the 11.0 feature band. Prerelease SDKs are disallowed.
- **C# 15.** Every project targets `net11.0`. [Directory.Build.props](Directory.Build.props) sets `LangVersion` to `15`. The language version is not `preview`.
- **Tooling.** The `dotnet` CLI from that SDK is the required tool. No extra workload and no third-party union package. An IDE is optional. Visual Studio 2026, or another editor that supports C# 15, can open [CSharp15UnionTypes.slnx](CSharp15UnionTypes.slnx).

From the repository root, restore, build, and run the QuickStart example:

```powershell
dotnet restore CSharp15UnionTypes.slnx
dotnet build CSharp15UnionTypes.slnx
dotnet run --project examples/QuickStart
```

## 🔎 If You Came Here From LinkedIn

Start with [examples/QuickStart/README.md](examples/QuickStart/README.md). Then open [BeforeObjectExample.cs](examples/QuickStart/BeforeObjectExample.cs) and [AfterUnionExample.cs](examples/QuickStart/AfterUnionExample.cs) to compare the code. The full API implementation and tests are linked below.

## What should I open first?

| Step | File/link | What it shows |
| --- | --- | --- |
| 1 | [ObjectOrderService.cs](src/OrderManagement.Api/Before/ObjectOrderService.cs) and [ObjectOrderEndpoint.cs](src/OrderManagement.Api/Before/ObjectOrderEndpoint.cs) | object return and runtime checks |
| 2 | [CreateOrderResult.cs](src/OrderManagement.Api/Orders/CreateOrderResult.cs) | the three allowed result cases |
| 3 | [UnionOrderService.cs](src/OrderManagement.Api/Orders/UnionOrderService.cs) | typed union return |
| 4 | [CreateOrderResultMapper.cs](src/OrderManagement.Api/Orders/CreateOrderResultMapper.cs) | exhaustive case handling and HTTP mapping |
| 5 | [UnionOrderServiceTests.cs](tests/OrderManagement.UnitTests/UnionOrderServiceTests.cs) and [CreateOrderEndpointTests.cs](tests/OrderManagement.IntegrationTests/CreateOrderEndpointTests.cs) | proof for the three outcomes |

## Run it

From the repository root:

```powershell
dotnet restore CSharp15UnionTypes.slnx
dotnet build CSharp15UnionTypes.slnx
dotnet test CSharp15UnionTypes.slnx
dotnet run --project examples/QuickStart
```

`dotnet run --project examples/QuickStart` prints the same three outcomes twice. The first block is the `object` caller. The second block is the union switch:

```text
Order create: object return compared with a C# 15 union.

BEFORE 201: order 22222222-2222-2222-2222-222222222222 sku WIDGET-1 quantity 2
BEFORE 400: SkuRequired: SKU is required.
BEFORE 404: customer 33333333-3333-3333-3333-333333333333 was not found

AFTER 201: order 22222222-2222-2222-2222-222222222222 sku WIDGET-1 quantity 2
AFTER 400: SkuRequired: SKU is required.
AFTER 404: customer 33333333-3333-3333-3333-333333333333 was not found
```

Two more examples:

```powershell
dotnet run --project examples/ExhaustiveMatching
dotnet run --project examples/MissingCaseDiagnostic
dotnet build examples/MissingCaseDiagnostic/MissingCaseDiagnostic.csproj -p:ShowMissingCase=true
```

The last command is supposed to fail. It adds a `PaymentDeclined` case and leaves the switch unchanged, so the compiler reports CS8509. Details: [examples/MissingCaseDiagnostic/README.md](examples/MissingCaseDiagnostic/README.md).

The API listens on `http://localhost:5188`:

```powershell
dotnet run --project src/OrderManagement.Api
```

```powershell
Invoke-RestMethod http://localhost:5188/api/orders -Method Post -ContentType "application/json" -Body '{"customerId":"11111111-1111-1111-1111-111111111111","sku":"WIDGET-1","quantity":2}'
```

The seeded customer id is `11111111-1111-1111-1111-111111111111`. A blank SKU is HTTP 400. An unknown customer id, with a valid SKU and quantity, is HTTP 404. Request and response bodies: [docs/api-contract.md](docs/api-contract.md).

## The three outcomes

The service checks the request, then the customer, then creates the order.

```mermaid
flowchart TD
    request["POST create order"] --> rules["Validate SKU and quantity"]
    rules -->|invalid| validation["OrderValidationFailed to HTTP 400"]
    rules -->|valid| customer["Look up the customer"]
    customer -->|missing| missing["CustomerNotFound to HTTP 404"]
    customer -->|found| created["OrderCreated to HTTP 201"]
```

Both services use [OrderRules.cs](src/OrderManagement.Api/Orders/OrderRules.cs). SKU must be non-blank. Quantity must be from 1 to 100. Validation runs before the customer lookup. The customer directory is seeded with one id in [InMemoryCustomerDirectory.cs](src/OrderManagement.Api/Customers/InMemoryCustomerDirectory.cs).

## Before and after

BEFORE. The method signature does not name the three cases:

```csharp
public object Create(CreateOrderCommand command);
```

The caller in [ObjectOrderEndpoint.cs](src/OrderManagement.Api/Before/ObjectOrderEndpoint.cs) recovers them with `is` checks. Any other runtime value becomes HTTP 500.

AFTER. The union names the cases, and each case converts implicitly to the union:

```csharp
public union CreateOrderResult(OrderCreated, OrderValidationFailed, CustomerNotFound);

public CreateOrderResult Create(CreateOrderCommand command);
```

[CreateOrderResultMapper.cs](src/OrderManagement.Api/Orders/CreateOrderResultMapper.cs) switches on every declared case and does not use a discard. OrderCreated becomes HTTP 201, OrderValidationFailed becomes HTTP 400, and CustomerNotFound becomes HTTP 404.

## Repository map

| Path | What it is |
| --- | --- |
| [src/OrderManagement.Api/](src/OrderManagement.Api/) | The order API. Start with `Before/` and `Orders/`. |
| [tests/OrderManagement.UnitTests/](tests/OrderManagement.UnitTests/) | Service and mapper tests for the three outcomes. |
| [tests/OrderManagement.IntegrationTests/](tests/OrderManagement.IntegrationTests/) | HTTP tests for 201, 400, and 404. |
| [examples/](examples/README.md) | Short programs. QuickStart is the first stop. |
| [docs/](docs/README.md) | HTTP contract and a note on JSON serialization. |

Important source files:

| File | Purpose |
| --- | --- |
| [Before/ObjectOrderService.cs](src/OrderManagement.Api/Before/ObjectOrderService.cs) | Returns `object` for the same three business outcomes. |
| [Before/ObjectOrderEndpoint.cs](src/OrderManagement.Api/Before/ObjectOrderEndpoint.cs) | Checks the runtime type and maps `POST /api/orders/object`. |
| [Orders/OrderOutcomes.cs](src/OrderManagement.Api/Orders/OrderOutcomes.cs) | The three immutable result records. |
| [Orders/CreateOrderResult.cs](src/OrderManagement.Api/Orders/CreateOrderResult.cs) | The native union declaration. |
| [Orders/UnionOrderService.cs](src/OrderManagement.Api/Orders/UnionOrderService.cs) | Returns `CreateOrderResult`. |
| [Orders/CreateOrderResultMapper.cs](src/OrderManagement.Api/Orders/CreateOrderResultMapper.cs) | Exhaustive switch to HTTP 201, 400, and 404. |
| [Orders/CreateOrderEndpoints.cs](src/OrderManagement.Api/Orders/CreateOrderEndpoints.cs) | Maps `POST /api/orders`. |
| [Orders/OrderRules.cs](src/OrderManagement.Api/Orders/OrderRules.cs) | Shared SKU and quantity rules. |
| [Program.cs](src/OrderManagement.Api/Program.cs) | Wires the directory, both services, and both routes. |

## What this repository does not claim

Native unions improve the type model of a method result. They are not automatically a performance optimization. This repository has no benchmarks.

The union is not serialized. The API maps each case to an ordinary response record. The JSON shape is the contract in [docs/api-contract.md](docs/api-contract.md). How System.Text.Json treats a union value is a separate topic: [docs/serialization.md](docs/serialization.md).
