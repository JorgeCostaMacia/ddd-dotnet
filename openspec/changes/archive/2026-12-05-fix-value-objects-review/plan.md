---
name: "fix-value-objects-review"
description: "Specifies the breaking fixes of the 11.2.4 review: culture-invariant text, UUIDv7 codes, exact paging, byte equality, zone-safe date-time strings, finite floats, null-safe events and whitespace messages."
created_at: "2026-12-04T23:34:04Z"
story: "none"

created_by:
  tool: "Claude Code"
  model:
    name: "Claude Opus"
    version: "5.5"
    reasoning_effort: "low"

implemented_by:
  tool: "Claude Code"
  model:
    name: "Claude Opus"
    version: "5.5"
    reasoning_effort: "low"
last_implementation_at: "2026-12-04T23:26:36Z"
---

# Fix the value objects, aggregate and exceptions found in the 11.2.4 review

## Goal

The 11.2.4 review found behavior that depends on the culture or the time zone of the server, numbers that overflow in silence, byte value objects that are not equal by value, exception codes that are not UUIDv7 or not distinct, and null events or blank messages that slip through. This change fixes them and specifies the result, so a consumer gets the same value, text and error on every server. The fixes break the public API, so the release is a major for this library and for bus-dotnet and http-dotnet.

## Decisions

- The fixes were implemented before this change was written, in one pull request on the branch `review-fixes-202612050009`. This change specifies them after the fact, as the rule "Features start with a plan" of `AGENTS.md` asks of every breaking change.
- `ToString()` is for logs and keys, not for display: it is culture-invariant, and a caller formats `Value` for display. The discarded alternative is to keep the current culture.
- `ByteValueObject.ToString()` is Base64, the format its string conversion reads, in place of UTF-8 text, which lost bytes that are not text.
- `DateTimeValueObject` drops an offset and keeps the wall-clock time, and `DateTimeUtcValueObject` applies it: each keeps the meaning of its base. Neither reads the time zone of the server.
- The protected tick conversions of `DateTimeValueObject` from `int`, `float` and `decimal` are removed: they truncated a number to ticks and had no use.
- Three exception codes change to new UUIDv7 values (`DateTimeUtcValueObjectValidationException`, `DoubleValueObjectValidationException`, `LongValueObjectValidationException`), because they were not version 7 or not distinct. A consumer that stored or matched the old codes must update them.
- `Float` and `Double` validation rejects NaN and the infinities; `From` and the hydration constructor still accept them, as every unvalidated path does.
- `ByteValueObject` keeps the array it gets, without a copy: equality by content does not change who owns the array.
- `calendar-date` and `time-of-day` do not change: their text and their ceiling already matched these rules.
- Out of scope: the removal of `samples/Shop` and of the explicit SourceLink package reference, which change no public behavior, and the docs wording of the four-factory surface.

## Phases

### Phase 1: The review fixes, in one pull request

Every fix of the review, with its tests and the pages of `docs/` that describe it. The fixes are delivered together because each one alone is a breaking change and they ship in the same major.

**Contracts**

```csharp
// JorgeCostaMacia.DDD.ValueObject: text
public sealed override string ToString();   // Int, Long, Float, Double, Decimal: invariant culture
public sealed override string ToString();   // DateTime, DateTimeUtc: Value.ToString("O", CultureInfo.InvariantCulture)
public sealed override string ToString();   // Byte: Base64

// JorgeCostaMacia.DDD.ValueObject: equality
public virtual bool Equals(ByteValueObject? other);
public override int GetHashCode();

// JorgeCostaMacia.DDD.ValueObject: date-time conversions
protected static DateTime Convert(string value);                         // DateTimeValueObject: Z, offset dropped, no zone
protected static DateTime Convert(DateTime valueDate, DateTime valueTime); // exact to the tick
protected static new DateTime Convert(DateTime valueDate, DateTime valueTime); // DateTimeUtcValueObject
protected static new DateTime Convert(DateOnly valueDate, TimeOnly valueTime); // DateTimeUtcValueObject
protected static new DateTime Convert(string value);                       // DateTimeUtcValueObject
protected static new DateTime Convert(string valueDate, string valueTime); // DateTimeUtcValueObject
// removed: DateTimeValueObject.Convert(int), Convert(float), Convert(decimal)

// JorgeCostaMacia.DDD.ValueObject: numbers and paging
protected static float Convert(string value);   // throws OverflowException
protected static float Convert(double value);   // throws OverflowException
protected static double Convert(string value);  // throws OverflowException
public int Pages(int count);                    // exact for every int
public int Offset(int page);                    // throws OverflowException

// JorgeCostaMacia.DDD.Aggregate
public void AddEvents(IEnumerable<IDomainEvent> events);   // throws ArgumentException on a null element
```

**Tests**

- `ValueObject.Tests` (`IntValueObjectTests`, `LongValueObjectTests`, `FloatValueObjectTests`, `DoubleValueObjectTests`, `DecimalValueObjectTests`, `DateTimeValueObjectTests`, `ByteValueObjectTests`): the text under es-ES and sv-SE, Base64 round trip, byte equality, the finite rule and the overflows.
- `DateTimeValueObjectTests`, `DateTimeUtcValueObjectTests`, `DateTimeUtcValueObjectValidatorTests`: the string rules, the tick-exact combination, the UTC kind of every conversion and the whole ceiling day.
- `PageSizeValueObjectTests`: `Pages` on `int.MaxValue`, the `Offset` overflow and the bounded offset.
- `ValueObjectValidationExceptionTests`, `ExceptionDefaultsTests`: every code is a UUIDv7 and distinct, the defaults included.
- `AggregateTests`: a null event and a lazy sequence.
- `DomainExceptionTests`, `ValidationExceptionTests`: empty and whitespace messages.

- [x] Make `ToString()` of the number value objects culture-invariant, of `DateTimeValueObject` the round-trip format and of `ByteValueObject` Base64.
- [x] Give the three exception types without a distinct UUIDv7 code a new one, and test every code against the defaults.
- [x] Make `Pages` exact for every count and `Offset` checked.
- [x] Give `ByteValueObject` equality and a hash by content.
- [x] Read date-time strings in the invariant culture without the time zone of the server, add the UTC conversions, combine a date and a time to the tick, and remove the tick conversions.
- [x] Add the finite rule to the `Float` and `Double` validators and throw `OverflowException` on a conversion that overflows.
- [x] Reject a null element in `Aggregate.AddEvents` and enumerate the sequence once.
- [x] Accept the whole ceiling day in the `DateTimeValueObject` validator.
- [x] Treat a null, empty or whitespace message as no message in `DomainException` and `ValidationException`.
- [x] Update `docs/value-objects.md`, `docs/exceptions.md` and `docs/aggregates.md`.
- [x] Run the build, the format check and the tests, and fix what fails.

## Next step

Nothing: the change is implemented and archived.
