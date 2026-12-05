# ddd-dotnet documentation

How to use the `JorgeCostaMacia.DDD.*` packages. Each page explains one part, with code blocks taken from one example: an `Order` aggregate, its value objects, its validators and its exceptions.

| Page | Read it to |
| --- | --- |
| [value-objects.md](value-objects.md) | Use a value object or write one of your own: the four factories, `Convert`, and what each base checks. |
| [validation.md](validation.md) | Write the validator of a value object or of an aggregate, and get every failure in one exception. |
| [aggregates.md](aggregates.md) | Write an aggregate root with `From` and `Create`, and collect and publish its events. |
| [exceptions.md](exceptions.md) | Derive the domain exceptions of a bounded context, with their metadata and their fixed codes. |
