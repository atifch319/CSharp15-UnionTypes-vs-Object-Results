# Examples

Open [QuickStart](QuickStart/README.md) first. It is a small console program with the before and after code side by side.

| Example | What it shows |
| --- | --- |
| [QuickStart](QuickStart/README.md) | The first place a new visitor should go. `object` return compared with `CreateOrderResult`. |
| [ExhaustiveMatching](ExhaustiveMatching/README.md) | A switch that lists every declared case, and why a discard arm is omitted. |
| [MissingCaseDiagnostic](MissingCaseDiagnostic/README.md) | How adding a new case affects callers. The opt-in build reports CS8509. |

The full order API is in [src/OrderManagement.Api](../src/OrderManagement.Api/). The HTTP contract and the serialization note are in [docs](../docs/README.md). The repository map is in the [root README](../README.md).
