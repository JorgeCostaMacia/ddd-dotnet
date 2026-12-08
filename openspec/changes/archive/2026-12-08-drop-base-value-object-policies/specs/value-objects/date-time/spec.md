## ADDED Requirements

### Requirement: Validated creation accepts every date and time

The validated creation of `DateTimeValueObject` and `DateTimeUtcValueObject` SHALL accept every value of `DateTime`, from `DateTime.MinValue` to `DateTime.MaxValue`. A range is the policy of the value object that derives them.

#### Scenario: The minimum of the type

- GIVEN `DateTime.MinValue`, WHEN a `DateTimeValueObject` is created with validation, THEN it is created with that value

#### Scenario: The maximum of the type

- GIVEN `DateTime.MaxValue`, WHEN a `DateTimeValueObject` is created with validation, THEN it is created with that value

#### Scenario: A zero date of another system in UTC

- GIVEN 1900-01-01 00:00 with kind Utc, WHEN a `DateTimeUtcValueObject` is created with validation, THEN it is created with that value

## REMOVED Requirements

### Requirement: The whole ceiling day is accepted

**Reason**: The base has no ceiling now. A date range is a policy, and a derived validator can add a rule but never remove one that it includes.

**Migration**: Add `GreaterThan(new DateTime(1900, 1, 1, 0, 0, 0, DateTimeKind.Utc))` and `LessThan(DateTime.UtcNow.Date.AddYears(100).AddDays(1))` to the validator of your own date-time value object.
