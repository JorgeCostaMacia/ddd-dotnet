# Design

## Context

See `proposal.md` for the why and `specs/value-objects/calendar-date/spec.md` for the behavior. The package already has a root value object per primitive (`IntValueObject`, `DateTimeValueObject`, …), each a `record` with its validator and its validation exception in `src/JorgeCostaMacia.DDD.ValueObject/Domain/`. Four reflection tests at the root of `test/JorgeCostaMacia.DDD.ValueObject.Tests/` already check, for every value object they find, the creation surface (`ValueObjectCreationSurfaceTests`), the sealed `ToString` (`ValueObjectToStringTests`), one validator that raises its own exception (`ValueObjectValidatorRaiseTests`) and one exception with a distinct code (`ValueObjectValidationExceptionTests`).

## Goals / Non-Goals

**Goals:**

- A new root value object over `DateOnly` that follows `DateTimeValueObject` file by file, so it reads like the rest of the package.

**Non-Goals:**

- Sharing code with `DateTimeValueObject`: the primitive differs, and static factories that return the own type cannot be inherited anyway.

## Decisions

- `DateValueObject` is a new root (`record DateValueObject : IValueObject`), not derived from `DateTimeValueObject`: a date is not a date-time with a dropped time, and deriving would expose `DateTime` conversions on it.
- The name is `DateValueObject`, as the person asked, not `DateOnlyValueObject`: the type names the domain concept, as `DateTimeValueObject` does, not the BCL struct.
- The validator mirrors `DateTimeValueObjectValidator`: `NotEmpty`, `GreaterThan(new DateOnly(1900, 1, 1))`, `LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow).AddYears(100))`. The same net for the same sentinels and mistyped years; discarded: no range at all, which would let `0001-01-01` through as a real date.
- `ToString()` is sealed and returns `Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)`; discarded: `Value.ToString()` as `DateTimeValueObject` does, because it changes with the server's culture and a date in a log line or a key must not.
- The protected `Convert` family has `Convert(DateOnly)` (as is), `Convert(DateTime)` (its date part, `DateOnly.FromDateTime`) and `Convert(string)` (trimmed, `DateOnly.Parse` with the invariant culture); discarded: the numeric tick overloads `DateTimeValueObject` has, which make no sense for a date.
- `DateValueObjectValidationException` derives `ValidationException` directly, with a UUIDv7 minted for it (`Guid.CreateVersion7()`), never copied from another type.
- An implicit operator to `DateOnly`, as every root value object has.

## Contracts

### Domain

```csharp
namespace JorgeCostaMacia.DDD.ValueObject.Domain;

public record DateValueObject : IValueObject
{
    public DateOnly Value { get; init; }
    public DateValueObject(DateOnly value);

    public static DateValueObject From(DateOnly value);
    public static DateValueObject? FromOrNull(DateOnly? value);
    public static DateValueObject Create(DateOnly value);
    public static DateValueObject? CreateOrNull(DateOnly? value);

    protected static DateOnly Convert(DateOnly value);
    protected static DateOnly Convert(DateTime value);
    protected static DateOnly Convert(string value);

    public static implicit operator DateOnly(DateValueObject valueObject);
    public sealed override string ToString();
}

public class DateValueObjectValidator : AbstractValidator<DateValueObject>
{
    public DateValueObjectValidator();
    public static DateValueObjectValidator Create();
    protected override void RaiseValidationException(ValidationContext<DateValueObject> context, ValidationResult result);
}

public class DateValueObjectValidationException : ValidationException
{
    public DateValueObjectValidationException(Guid aggregateId, string aggregateType, Guid aggregateCode, int aggregateHttpCode, DateTime aggregateOccurredAt, string? message, System.Exception? innerException, ImmutableList<ValidationFailure> validations);
    public DateValueObjectValidationException(Guid? aggregateId, string? aggregateType, Guid? aggregateCode, int? aggregateHttpCode, DateTime? aggregateOccurredAt, string? message, System.Exception? innerException, IEnumerable<ValidationFailure> validations);
    public DateValueObjectValidationException(IEnumerable<ValidationFailure> validations, System.Exception? innerException = null);
}
```

## Test strategy

- One test class, `test/JorgeCostaMacia.DDD.ValueObject.Tests/Domain/DateValueObjectTests.cs`, through the public API, copied in shape from `DateTimeValueObjectTests.cs`. It is the acceptance test of the story and holds the rules' unit cases at once, because the public factories are the rules' only entry point.
- Validated creation, by boundary values: `1900-01-01` rejected, `1900-01-02` accepted, today + 100 years accepted, today + 100 years + 1 day rejected, the empty date rejected with two failures in one exception.
- Unvalidated conversion: the empty date converts without failing.
- Absence: `FromOrNull(null)` and `CreateOrNull(null)` give `null`; `CreateOrNull(1800-01-01)` still throws.
- Equality, `ToString` under a day-first culture (`es-ES`), and the implicit operator: one case each.
- The protected `Convert` family through a derived test record, as `DateTimeValueObjectTests` does: one case per overload.
- Not tested again: the four factories exist, `ToString` is sealed, the validator raises its own exception, the exception's code is distinct. The four convention tests already prove them for any new value object.

## Risks / Trade-offs

- [The ceiling moves with the UTC clock, so a test run that straddles UTC midnight could compute a different "today" than the validator] → each ceiling test computes today once and builds both its input and its expectation from it; the window is one tick, as in the `DateTime` validator.
- [`DateTime` → `DateOnly` conversion drops the time silently] → it is protected, for derived value objects that choose it, never a public factory.

## Migration Plan

Additive. Ships in the next minor version; no consumer has to change anything. Rollback is reverting the pull request.

## Optional suggestions

- Optional: `DateTimeValueObject.ToString()` also depends on the current culture. Making it invariant would change what it prints, so it is a separate change, not part of this one.
