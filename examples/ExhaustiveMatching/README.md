# Exhaustive matching

[Program.cs](Program.cs) builds one value of each `CreateOrderResult` case and passes it to a switch expression. Each argument uses the implicit conversion from the case record to the union.

The switch has an arm for `OrderCreated`, `OrderValidationFailed`, and `CustomerNotFound`. It has no discard arm. The compiler treats that switch as exhaustive.

A discard or `var` arm would also accept a case added later, so CS8509 would not point at this switch. Leaving the discard out is what makes a new case visible at compile time. [MissingCaseDiagnostic](../MissingCaseDiagnostic/README.md) adds `PaymentDeclined` and shows that diagnostic.

## Run

From the repository root:

```powershell
dotnet run --project examples/ExhaustiveMatching
```

```text
201 order 22222222-2222-2222-2222-222222222222 sku WIDGET-1
400 SkuRequired: SKU is required.
404 customer 33333333-3333-3333-3333-333333333333 was not found
```

This program prints text. HTTP status codes in the API come from [CreateOrderResultMapper.cs](../../src/OrderManagement.Api/Orders/CreateOrderResultMapper.cs). The JSON bodies are described in [docs/api-contract.md](../../docs/api-contract.md).

Back to [QuickStart](../QuickStart/README.md) or the [examples index](../README.md).
