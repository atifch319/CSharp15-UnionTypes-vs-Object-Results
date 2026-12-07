# JSON serialization

This API does not serialize `CreateOrderResult`.

[CreateOrderResultMapper.cs](../src/OrderManagement.Api/Orders/CreateOrderResultMapper.cs) matches each case and returns an ordinary response record: `OrderCreatedResponse`, `OrderValidationFailedResponse`, or `CustomerNotFoundResponse`. Those records, plus the status code, are the HTTP contract in [api-contract.md](api-contract.md). CamelCase naming is set on the HTTP JSON options in [Program.cs](../src/OrderManagement.Api/Program.cs).

Declaring a C# union does not choose a JSON shape for this project. There is no `$type` discriminator in these responses, and there is no union wrapper, because the union value is never passed to the serializer.

.NET 11 `System.Text.Json` can serialize a union value on its own. That behavior depends on the case types and on any classifier you configure. It is documented separately from this API:

- [Serialize union types with System.Text.Json](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/union-types)
- [Union types (C# reference)](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/union)

Read that documentation before assuming how a union value would appear on the wire. This repository does not demonstrate that serializer path.
