# value-objects/date-time Specification

## Purpose

Fixes how the date-time value objects read a string, combine a date with a time and accept every date of the type, so a value never depends on the time zone of the server and never loses a part of its time.

## Requirements

### Requirement: A date-time string in UTC keeps its clock as UTC

The protected string conversion of `DateTimeValueObject` SHALL read a value that ends in `Z` as the same clock time with kind Utc, in the invariant culture.

#### Scenario: A value that ends in Z

- GIVEN the text `2026-03-15T10:00:00Z`, WHEN a derived `DateTimeValueObject` converts it, THEN the result is 2026-03-15 10:00:00 with kind Utc

### Requirement: A date-time string with an offset keeps its wall-clock time

The protected string conversion of `DateTimeValueObject` SHALL read a value with an offset as the wall-clock time as written, with kind Unspecified: the offset is dropped, not applied.

#### Scenario: A positive offset

- GIVEN the text `2026-03-15T10:00:00+05:00`, WHEN a derived `DateTimeValueObject` converts it, THEN the result is 2026-03-15 10:00:00 with kind Unspecified

#### Scenario: A late time with a negative offset stays on its day

- GIVEN the text `2026-03-15T23:30:00-03:00`, WHEN a derived `DateTimeValueObject` converts it, THEN the result is 2026-03-15 23:30:00

#### Scenario: A value in GMT

- GIVEN the text `Sun, 15 Mar 2026 10:00:00 GMT`, WHEN a derived `DateTimeValueObject` converts it, THEN the result is 2026-03-15 10:00:00 with kind Unspecified

#### Scenario: The last hour of the range

- GIVEN the text `9999-12-31T23:30:00+00:00`, WHEN a derived `DateTimeValueObject` converts it on a server in any time zone, THEN the result is 9999-12-31 23:30:00 with kind Unspecified

### Requirement: A date-time string without a zone stays unspecified

The protected string conversion of `DateTimeValueObject` SHALL read a value without a zone as the time as written, with kind Unspecified, and never through the time zone of the server.

#### Scenario: A value without a zone

- GIVEN the text `2026-03-15T10:00:00`, WHEN a derived `DateTimeValueObject` converts it, THEN the result is 2026-03-15 10:00:00 with kind Unspecified

### Requirement: A UTC date-time string with a zone gives the same instant

The protected string conversion of `DateTimeUtcValueObject` SHALL read a value with a zone (`Z` or an offset) as the same instant in UTC.

#### Scenario: A positive offset

- GIVEN the text `2026-03-15T10:00:00+05:00`, WHEN a derived `DateTimeUtcValueObject` converts it, THEN the result is 2026-03-15 05:00:00 with kind Utc

#### Scenario: A value that ends in Z

- GIVEN the text `2026-03-15T10:00:00Z`, WHEN a derived `DateTimeUtcValueObject` converts it, THEN the result is 2026-03-15 10:00:00 with kind Utc

### Requirement: A UTC date-time string without a zone is taken as UTC

The protected string conversion of `DateTimeUtcValueObject` SHALL read a value without a zone as a UTC time, with the clock time as written. A time without a date and without a zone SHALL take the current UTC date, never the date of the server.

#### Scenario: A value without a zone

- GIVEN the text `2026-03-15T10:00:00`, WHEN a derived `DateTimeUtcValueObject` converts it, THEN the result is 2026-03-15 10:00:00 with kind Utc

#### Scenario: A time without a date

- GIVEN the text `10:00:00`, WHEN a derived `DateTimeUtcValueObject` converts it on a server in any time zone, THEN the result is the current UTC date at 10:00:00 with kind Utc

### Requirement: A wall-clock time in a time zone gives its instant in UTC

The protected conversion `Convert(DateTime, TimeZoneInfo)` of `DateTimeUtcValueObject` SHALL read the value as a wall-clock time in the zone, whatever its kind, and give the same instant with kind Utc. A time in a gap of the zone SHALL move forward by the length of the gap, read with the offset in force before it, on every platform, and an ambiguous time SHALL be taken as standard time.

#### Scenario: A zone without daylight saving

- GIVEN the time 2026-06-29 12:00:00 and a fixed zone of UTC+2, WHEN a derived `DateTimeUtcValueObject` converts it from that zone, THEN the result is 2026-06-29 10:00:00 with kind Utc

#### Scenario: A time in the daylight-saving gap

- GIVEN the time 2026-03-29 02:30:00, which does not exist in `Europe/Madrid`, WHEN a derived `DateTimeUtcValueObject` converts it from that zone, THEN it does not throw, and the result is 2026-03-29 01:30:00 with kind Utc

#### Scenario: A gap that comes from a change of the base offset

- GIVEN the zone `America/Indiana/Winamac` on Linux, whose adjustment rules meet on 2007-03-11 and whose earlier rule has no daylight delta, and the time 2007-03-11 02:30:00, which does not exist in it, WHEN a derived `DateTimeUtcValueObject` converts it from that zone, THEN it does not throw, and the result is 2007-03-11 08:30:00 with kind Utc, read with the offset UTC-6 in force before the gap

#### Scenario: An ambiguous time

- GIVEN the time 2026-10-25 02:30:00, which occurs two times in `Europe/Madrid`, WHEN a derived `DateTimeUtcValueObject` converts it from that zone, THEN it is taken as standard time, and the result is 2026-10-25 01:30:00 with kind Utc

### Requirement: Every UTC conversion gives a UTC value

Every protected conversion of `DateTimeUtcValueObject` SHALL give a value of kind Utc: from a `DateTime`, from a `DateTime` in a time zone, from a date and a time, from a `DateOnly` and a `TimeOnly`, from a string and from a date string and a time string.

#### Scenario: A date string and a time string with an offset

- GIVEN the texts `2026-03-15` and `10:00:00+05:00`, WHEN a derived `DateTimeUtcValueObject` converts them, THEN the result is 2026-03-15 05:00:00 with kind Utc

#### Scenario: A time with an offset that crosses midnight

- GIVEN the texts `2026-03-15` and `02:00:00+05:00`, WHEN a derived `DateTimeUtcValueObject` converts them, THEN the date and the time are one moment in the zone of the time, and the result is 2026-03-14 21:00:00 with kind Utc

#### Scenario: A DateOnly and a TimeOnly

- GIVEN the date 2026-03-15 and the time 14:30:45, WHEN a derived `DateTimeUtcValueObject` converts them, THEN the result is 2026-03-15 14:30:45 with kind Utc

### Requirement: A date and a time combine exact to the tick

The protected conversion of a date and a time SHALL combine the date of the first value with the whole time of day of the second, to the tick. In `DateTimeValueObject` the result keeps the kind of the date. In `DateTimeUtcValueObject` the result is brought to UTC by the kind of the date.

#### Scenario: A time with sub-millisecond ticks

- GIVEN the date 2026-03-15 with kind Utc and the time 14:30:45 plus 1234567 ticks, WHEN a derived `DateTimeValueObject` combines them, THEN the result is 2026-03-15 14:30:45 plus 1234567 ticks with kind Utc

#### Scenario: An unspecified date in the UTC value object

- GIVEN the date 2026-03-15 with kind Unspecified and the time 14:30:45 plus 1234567 ticks, WHEN a derived `DateTimeUtcValueObject` combines them, THEN the result is 2026-03-15 14:30:45 plus 1234567 ticks with kind Utc

### Requirement: Validated creation accepts every date and time

The validated creation of `DateTimeValueObject` and `DateTimeUtcValueObject` SHALL accept every value of `DateTime`, from `DateTime.MinValue` to `DateTime.MaxValue`. A range is the policy of the value object that derives them.

#### Scenario: The minimum of the type

- GIVEN `DateTime.MinValue`, WHEN a `DateTimeValueObject` is created with validation, THEN it is created with that value

#### Scenario: The maximum of the type

- GIVEN `DateTime.MaxValue`, WHEN a `DateTimeValueObject` is created with validation, THEN it is created with that value

#### Scenario: A zero date of another system in UTC

- GIVEN 1900-01-01 00:00 with kind Utc, WHEN a `DateTimeUtcValueObject` is created with validation, THEN it is created with that value
