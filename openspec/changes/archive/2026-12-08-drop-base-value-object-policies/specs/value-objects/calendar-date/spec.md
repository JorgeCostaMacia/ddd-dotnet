## ADDED Requirements

### Requirement: Validated creation accepts every date

The validated creation SHALL accept every date of the type, from 0001-01-01 to 9999-12-31. A range is the policy of the value object that derives the date value object.

#### Scenario: Accepts the empty date

- GIVEN the date 0001-01-01, WHEN a date value object is created with validation, THEN it is created with that value

#### Scenario: Accepts a zero date of another system

- GIVEN the date 1900-01-01, WHEN a date value object is created with validation, THEN it is created with that value

#### Scenario: Accepts the open-end sentinel

- GIVEN the date 9999-12-31, WHEN a date value object is created with validation, THEN it is created with that value

### Requirement: An absent date gives no value object

Both the validated and the unvalidated creation SHALL have a form that takes an optional date and gives no value object when no date is given, without validating anything.

#### Scenario: No date gives no value object

- GIVEN no date, WHEN a date value object is created with or without validation through the optional form, THEN the result is no value object

## REMOVED Requirements

### Requirement: Validated creation accepts real dates

**Reason**: The validated creation accepts every date now, as "Validated creation accepts every date" says.

**Migration**: None.

### Requirement: Validated creation rejects dates on or before 1900

**Reason**: A date range is a policy. A derived validator can add a rule but never remove one that it includes, so a range in the base stops a layer that keeps what its source sent.

**Migration**: Add `GreaterThan(new DateOnly(1900, 1, 1))` to the validator of your own date value object.

### Requirement: Validated creation rejects dates more than a century ahead

**Reason**: A date range is a policy, for the same reason as the floor.

**Migration**: Add `LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow).AddYears(100))` to the validator of your own date value object.

### Requirement: Absence propagates

**Reason**: Its scenario of a supplied invalid date has no case now, since the base rejects no date. "An absent date gives no value object" keeps the rest.

**Migration**: None.
