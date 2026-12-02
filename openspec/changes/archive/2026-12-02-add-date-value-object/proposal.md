# Proposal

## Why

A team that models its domain with `JorgeCostaMacia.DDD` has no value object for a calendar date without a time: a birth date or a due date has to travel as `DateTimeValueObject`, which carries an invented time of day and a `DateTimeKind` that mean nothing for that field. Story: JorgeCostaMacia/backlog#2 (part of JorgeCostaMacia/backlog#1).

## What Changes

- `JorgeCostaMacia.DDD.ValueObject` gains `DateValueObject`, a value object over `DateOnly`, with its validator and its validation exception, like every other value object in the package.
- It has the same creation surface as the rest: the hydration constructor and the four factories `From`, `Create`, `FromOrNull` and `CreateOrNull`.
- `Create` rejects the same impossible dates `DateTimeValueObject` rejects: on or before 1 January 1900, and later than a hundred years from today.
- It prints as an ISO 8601 date (`2026-03-15`), whatever the current culture.
- Additive only: nothing existing changes, so it ships in a minor version.

## Capabilities

### New Capabilities

- `value-objects/calendar-date`: a value object that holds a calendar date without a time, how it is created, validated, compared and printed.

### Modified Capabilities

None.

## Impact

- Package `JorgeCostaMacia.DDD.ValueObject`: three new public types (`DateValueObject`, `DateValueObjectValidator`, `DateValueObjectValidationException`), and its README's list of types.
- The house skills that list the base validators (`validation-dotnet`) and the value object types (`ddd-dotnet`) in `JorgeCostaMacia/agent-harness`, which `AGENTS.md` says must stay in step with this library.
- No new dependency. No consumer has to change anything.

## Out of scope

- A UTC counterpart of the calendar date, as `DateTimeUtcValueObject` is for `DateTimeValueObject`: a date without a time has no time zone to normalize.
- Value objects for `TimeOnly`, `TimeSpan`, `DateTimeOffset`, `short` and IPv6: they are stories JorgeCostaMacia/backlog#3 to #7.
- Any change to `DateTimeValueObject` or `DateTimeUtcValueObject`.
- The EF Core mapping of the new type: it belongs to each consuming service.
