# Design

## Context

See `proposal.md` for the why and `specs/value-objects/time-of-day/spec.md` for the behavior. The package has one root value object per primitive, each a `record` with its validator and its validation exception in `src/JorgeCostaMacia.DDD.ValueObject/Domain/`. `DateValueObject` (archived change `2026-12-02-add-date-value-object`) is the nearest one: a root over a BCL date type, with the same file set. Four reflection tests at the root of `test/JorgeCostaMacia.DDD.ValueObject.Tests/` already check the creation surface, the sealed `ToString`, the validator that raises its own exception and the distinct exception code for every value object they find.

## Goals / Non-Goals

**Goals:**

- A new root value object over `TimeOnly` that follows `DateValueObject` file by file, so it reads like the rest of the package.

**Non-Goals:**

- Sharing code with `DateValueObject` or `DateTimeValueObject`: the primitive differs, and static factories that return the own type cannot be inherited.

## Decisions

- `TimeValueObject` is a new root (`record TimeValueObject : IValueObject`), not derived from another value object.
- It holds a local wall-clock time with no zone, and has no UTC counterpart: converting a time of day to UTC needs a date; discarded: a `TimeUtcValueObject`, which would be wrong for half of the year in any zone with daylight saving time.
- The name is `TimeValueObject`, not `TimeOnlyValueObject`: the type names the domain concept, as `DateValueObject` does.
- The validator carries no rule, like `IntValueObjectValidator`; discarded: `NotEmpty`, which would reject midnight (`00:00`), the default `TimeOnly` and a real time of day.
- `ToString()` is sealed and returns `Value.ToString("HH:mm:ss.FFFFFFF", CultureInfo.InvariantCulture)`: ISO 8601, lossless, and the fraction disappears when it is zero (`08:30:00`); discarded: `HH:mm:ss`, which drops the fraction, and `Value.ToString()`, which changes with the culture.
- The protected `Convert` family has `Convert(TimeOnly)` (as is), `Convert(DateTime)` (its time of day, `TimeOnly.FromDateTime`), `Convert(TimeSpan)` (`TimeOnly.FromTimeSpan`, which throws outside one day, as the BCL does) and `Convert(string)` (trimmed, `TimeOnly.Parse` with the invariant culture).
- `TimeValueObjectValidationException` derives `ValidationException` directly, with a UUIDv7 minted for it (`Guid.CreateVersion7()`), never copied from another type.
- An implicit operator to `TimeOnly`, as every root value object has.

## Contracts

### Domain

```csharp
namespace JorgeCostaMacia.DDD.ValueObject.Domain;

public record TimeValueObject : IValueObject
{
    public TimeOnly Value { get; init; }
    public TimeValueObject(TimeOnly value);

    public static TimeValueObject From(TimeOnly value);
    public static TimeValueObject? FromOrNull(TimeOnly? value);
    public static TimeValueObject Create(TimeOnly value);
    public static TimeValueObject? CreateOrNull(TimeOnly? value);

    protected static TimeOnly Convert(TimeOnly value);
    protected static TimeOnly Convert(DateTime value);
    protected static TimeOnly Convert(TimeSpan value);
    protected static TimeOnly Convert(string value);

    public static implicit operator TimeOnly(TimeValueObject valueObject);
    public sealed override string ToString();
}

public class TimeValueObjectValidator : AbstractValidator<TimeValueObject>
{
    public TimeValueObjectValidator();
    public static TimeValueObjectValidator Create();
    protected override void RaiseValidationException(ValidationContext<TimeValueObject> context, ValidationResult result);
}

public class TimeValueObjectValidationException : ValidationException
{
    public TimeValueObjectValidationException(Guid aggregateId, string aggregateType, Guid aggregateCode, int aggregateHttpCode, DateTime aggregateOccurredAt, string? message, System.Exception? innerException, ImmutableList<ValidationFailure> validations);
    public TimeValueObjectValidationException(Guid? aggregateId, string? aggregateType, Guid? aggregateCode, int? aggregateHttpCode, DateTime? aggregateOccurredAt, string? message, System.Exception? innerException, IEnumerable<ValidationFailure> validations);
    public TimeValueObjectValidationException(IEnumerable<ValidationFailure> validations, System.Exception? innerException = null);
}
```

## Test strategy

- One test class, `test/JorgeCostaMacia.DDD.ValueObject.Tests/Domain/TimeValueObjectTests.cs`, through the public API, copied in shape from `DateValueObjectTests.cs`. It is the acceptance test of the story and holds the rules' unit cases at once.
- Validated creation by boundary values: midnight (`00:00`) and the last tick of the day (`23:59:59.9999999`) are both accepted.
- Absence: `FromOrNull(null)` and `CreateOrNull(null)` give `null`.
- Equality, `ToString` under a culture with another time format (`es-ES`) for a whole and a fractional time, and the implicit operator: one case each.
- The protected `Convert` family through a derived test record, as `DateValueObjectTests` does: one case per overload.
- Not tested again: the four factories exist, `ToString` is sealed, the validator raises its own exception, the exception's code is distinct. The four convention tests already prove them.

## Risks / Trade-offs

- [`Convert(TimeSpan)` throws for a negative span or one of a day or more] → it is protected, for derived value objects that choose it, and it fails loudly instead of wrapping around midnight.
- [`DateTime` → `TimeOnly` drops the date silently] → protected too, never a public factory.

## Migration Plan

Additive. Ships in the next minor version; no consumer has to change anything. Rollback is reverting the pull request.

## Optional suggestions

- Optional: the OpenSpec `config.yaml` still says net10.0 only and GitFlow. It is fixed in its own pull request, not in this change.
