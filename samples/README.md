# Samples

Applications that use the `JorgeCostaMacia.DDD.*` packages. They are in the solution, so every build compiles them and checks their format, and they are never packed.

## Shop

[Shop](Shop) is a console application with an `Orders` module. Its `Domain/` folder has:

- one folder for each field of an order (`Reference`, `CustomerEmail`, `Quantity`, `Note`, `PlacedAt`), each with its value object, its validator and its validation exception;
- the `Order` aggregate, with `From`, `Create` and its validator;
- the `OrderPlacedEvent` event, and the `OrderNotFoundException` and `OrderExistException` exceptions.

`Program.cs` creates a valid order, publishes its event, shows every failure of an invalid order in one exception, builds an order with `From` without its rules, throws a not-found error and pages a result. To run it:

```bash
dotnet run --project samples/Shop --framework net10.0
```

The [docs](../docs) explain each part.
