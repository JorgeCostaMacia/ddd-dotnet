# Changelog

Every released version, newest first. Each entry starts with what a consumer of these packages has to do, when there is something, then lists every change that reaches them. Changes to the docs, CI, tests or build alone are not listed. Up to 11.2.4, an entry listed only what to act on, and versions with nothing to act on were not listed.

## 11.2.0

`JorgeCostaMacia.DDD.ValueObject` adds `TimeValueObject`, a time of day without a date over `TimeOnly`, the pair of `DateValueObject`, with `TimeValueObjectValidator` and `TimeValueObjectValidationException`. It is a local wall-clock time: keep the time zone in another field when the domain needs one, and use `DateTimeUtcValueObject` for a moment in time. Its validator accepts every time of day, midnight included. It prints as ISO 8601 (`08:30:00`) in any culture.

## 11.1.0

`JorgeCostaMacia.DDD.ValueObject` adds `DateValueObject`, a calendar date without a time over `DateOnly`, with `DateValueObjectValidator` and `DateValueObjectValidationException`. Use it where a field is a date and not an instant (a birth date, a due date) instead of `DateTimeValueObject`. It rejects what `DateTimeValueObject` rejects: an empty date, one on or before 1 January 1900, and one more than a hundred years ahead. It prints as ISO 8601 (`2026-03-15`) in any culture.

Every package now targets .NET 11 as well as .NET 10. Nothing to change: NuGet picks the assembly of your runtime.

## 11.0.0

The five packages continue those of shared-net under new ids and namespaces: `JorgeCostaMacia.Aggregate`, `.DomainEvent`, `.Entity`, `.Exception` and `.ValueObject` are `JorgeCostaMacia.DDD.Aggregate`, `.DDD.DomainEvent` and so on. Swap each `PackageReference` for its `JorgeCostaMacia.DDD.<X>` counterpart and rename the namespaces in your `using`s (`JorgeCostaMacia.ValueObject.Domain` becomes `JorgeCostaMacia.DDD.ValueObject.Domain`); the types, their members and their behaviour are those of 10.1.5. `JorgeCostaMacia.GuidMySqlConverter` and `JorgeCostaMacia.ValueObject.EfConverter` do not continue: MySqlConnector's `GuidFormat=Binary16` stores the GUIDs, and EF Core's `ComplexProperty` over `.Value` maps the value objects.
