# value-objects/value-text Specification

## Purpose

Fixes the text that a value object prints, so a log line, a key or a message reads the same on every server, whatever the culture of the thread.

## Requirements

### Requirement: Numbers print in the invariant culture

The `ToString()` of `IntValueObject`, `LongValueObject`, `FloatValueObject`, `DoubleValueObject` and `DecimalValueObject` SHALL write the value in the invariant culture, whatever the current culture: a point for the decimal separator, no group separator and an ASCII minus sign.

#### Scenario: A decimal under a culture with a decimal comma

- GIVEN the current culture es-ES and a `DecimalValueObject` of 1.5, WHEN it is printed, THEN the text is `1.5`

#### Scenario: A double under a culture with a decimal comma

- GIVEN the current culture es-ES and a `DoubleValueObject` of 1234.5, WHEN it is printed, THEN the text is `1234.5`

#### Scenario: A negative number under a culture with a Unicode minus sign

- GIVEN the current culture sv-SE and an `IntValueObject` of -42, WHEN it is printed, THEN the text is `-42` with the ASCII minus sign U+002D

### Requirement: A date-time prints in the ISO 8601 round-trip format

The `ToString()` of `DateTimeValueObject` and `DateTimeUtcValueObject` SHALL write the value in the ISO 8601 round-trip format (`"O"`) in the invariant culture, with the kind written as `Z`, an offset or nothing.

#### Scenario: A UTC date-time under es-ES

- GIVEN the current culture es-ES and a `DateTimeValueObject` of 2020-01-01 12:00:00 with kind Utc, WHEN it is printed, THEN the text is `2020-01-01T12:00:00.0000000Z`

#### Scenario: An unspecified date-time under sv-SE

- GIVEN the current culture sv-SE and a `DateTimeValueObject` of 2020-01-01 12:00:00 with kind Unspecified, WHEN it is printed, THEN the text is `2020-01-01T12:00:00.0000000`

### Requirement: Bytes print as Base64

The `ToString()` of `ByteValueObject` SHALL write its bytes as Base64, the format that its protected string conversion reads back to the same bytes.

#### Scenario: Bytes that are not UTF-8 text

- GIVEN a `ByteValueObject` of the bytes 104, 105, 0, 255, WHEN it is printed, THEN the text is `aGkA/w==`

#### Scenario: The text converts back to the same bytes

- GIVEN the text `aGkA/w==`, WHEN a derived byte value object converts it with the protected string conversion, THEN the bytes are 104, 105, 0, 255
