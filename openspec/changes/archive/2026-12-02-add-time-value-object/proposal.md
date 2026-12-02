# Proposal

## Why

A team that models its domain with `JorgeCostaMacia.DDD` has no value object for a time of day without a date: an opening hour or the start of a shift travels as `DateTimeValueObject` with an invented date, or as a bare `TimeOnly` that nothing validates or types. Story: JorgeCostaMacia/agent-backlog#3 (part of JorgeCostaMacia/agent-backlog#1).

## What Changes

- `JorgeCostaMacia.DDD.ValueObject` gains `TimeValueObject`, a value object over `TimeOnly`, with its validator and its validation exception, like every other value object in the package.
- It has the same creation surface as the rest: the hydration constructor and the four factories `From`, `Create`, `FromOrNull` and `CreateOrNull`.
- `Create` rejects nothing: every `TimeOnly`, midnight included, is a real time of day. The validator carries no rule, like the validators of `int` or `bool`. A policy (opening hours between 08:00 and 20:00) belongs to the validator of the value object that has it.
- It prints as an ISO 8601 time (`08:30:00`, `08:30:00.5`), whatever the current culture, with no trailing zeros in the fraction.
- It is a local wall-clock time, the pair of `DateValueObject`: the time zone, when the domain needs one, is another field.
- Additive only: nothing existing changes, so it ships in a minor version.

## Capabilities

### New Capabilities

- `value-objects/time-of-day`: a value object that holds a time of day without a date, how it is created, compared and printed.

### Modified Capabilities

None.

## Impact

- Package `JorgeCostaMacia.DDD.ValueObject`: three new public types (`TimeValueObject`, `TimeValueObjectValidator`, `TimeValueObjectValidationException`), and its README's list of types.
- The house skills that list the base validators (`validation-dotnet`) and the value object types (`ddd-dotnet`) in `JorgeCostaMacia/code-harness`, which `AGENTS.md` says must stay in step with this library.
- No new dependency. No consumer has to change anything.

## Out of scope

- A UTC counterpart, as `DateTimeUtcValueObject` is for `DateTimeValueObject`: a time of day without a date cannot be converted to UTC, because the offset of a zone changes with the date (08:00 in Madrid is 07:00 UTC in winter and 06:00 UTC in summer). A moment in time is a `DateTimeUtcValueObject`.
- Value objects for `TimeSpan`, `DateTimeOffset` and IPv6: their stories (JorgeCostaMacia/agent-backlog#4, #5 and #7) are being closed as not planned. `short` is JorgeCostaMacia/agent-backlog#6.
- Any change to `DateValueObject` or `DateTimeValueObject`.
- The EF Core mapping of the new type: it belongs to each consuming service.
