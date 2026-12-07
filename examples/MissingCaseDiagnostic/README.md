# Missing case diagnostic

[Program.cs](Program.cs) normally declares:

```csharp
union CreateOrderResult(OrderCreated, OrderValidationFailed, CustomerNotFound);
```

`Describe` has an arm for each of those cases. This default build succeeds:

```powershell
dotnet run --project examples/MissingCaseDiagnostic
```

```text
201 order 22222222-2222-2222-2222-222222222222
400 SkuRequired: SKU is required.
404 customer 33333333-3333-3333-3333-333333333333 was not found
```

## Add a case and leave the caller alone

`ShowMissingCase` compiles a fourth case, `PaymentDeclined`, into the union. `Describe` is not changed. From the repository root:

```powershell
dotnet build examples/MissingCaseDiagnostic/MissingCaseDiagnostic.csproj -p:ShowMissingCase=true
```

That build fails. The compiler reports:

```text
error CS8509: The switch expression does not handle all possible values of its input type (it is not exhaustive). For example, the pattern 'PaymentDeclined' is not covered.
```

The project sets `TreatWarningsAsErrors` for this opt-in build, so CS8509 is an error and the process exits with code 1. The diagnostic points at the switch in `Describe`, the caller that was already exhaustive. A method that only passes the union along, and does not switch on it, does not get this diagnostic.

`dotnet build` and `dotnet test` for [CSharp15UnionTypes.slnx](../../CSharp15UnionTypes.slnx) do not pass `ShowMissingCase`. The solution build stays on the three-case union.

A discard arm on `Describe` would accept `PaymentDeclined` and this diagnostic would disappear. The examples omit that arm so a new case stays visible.

Back to [QuickStart](../QuickStart/README.md) or the [examples index](../README.md).
