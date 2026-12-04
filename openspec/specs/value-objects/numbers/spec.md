# value-objects/numbers Specification

## Purpose

Keeps the floating-point value objects to real numbers, so NaN or an infinity never passes validation and an overflow never becomes an infinity in silence.

## Requirements

### Requirement: Validated floating-point creation rejects what is not a finite number

The validated creation of `FloatValueObject` and `DoubleValueObject` SHALL reject NaN, positive infinity and negative infinity with the type's own validation exception, which holds one failure with the error code `FiniteValidator` and the message `Value must be a finite number`.

#### Scenario: A double NaN

- GIVEN the double NaN, WHEN a `DoubleValueObject` is created with validation, THEN it fails with a `DoubleValueObjectValidationException` that holds one failure with the code `FiniteValidator`

#### Scenario: A float infinity

- GIVEN the float positive infinity, WHEN a `FloatValueObject` is created with validation, THEN it fails with a `FloatValueObjectValidationException` that holds one failure with the code `FiniteValidator` and the message `Value must be a finite number`

#### Scenario: The unvalidated factory keeps NaN

- GIVEN the double NaN, WHEN a `DoubleValueObject` is made with `From`, THEN its value is NaN

### Requirement: A floating-point conversion that overflows throws

The protected conversions of `FloatValueObject` and `DoubleValueObject` SHALL throw `OverflowException` when a finite input is out of the type's range, where the conversion would otherwise give an infinity. An input that is already an infinity is kept, for the validation to reject.

#### Scenario: A string out of the double range

- GIVEN the text `1e309`, WHEN a derived `DoubleValueObject` converts it, THEN it throws `OverflowException`

#### Scenario: A string out of the float range

- GIVEN the text `-1e39`, WHEN a derived `FloatValueObject` converts it, THEN it throws `OverflowException`

#### Scenario: A double out of the float range

- GIVEN the double 1e39, WHEN a derived `FloatValueObject` converts it, THEN it throws `OverflowException`

#### Scenario: An infinite double stays infinite

- GIVEN the double positive infinity, WHEN a derived `FloatValueObject` converts it, THEN the result is the float positive infinity
