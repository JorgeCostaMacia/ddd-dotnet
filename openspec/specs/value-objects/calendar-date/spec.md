# value-objects/calendar-date Specification

## Purpose

Lets a domain hold a calendar date without a time of day (a birth date, a due date) as a value object, created, validated, compared and printed the same way as every other value object of the library.

## Requirements

### Requirement: Holds a date without a time

The date value object SHALL keep exactly the calendar date it is given, with no time of day and no time zone.

#### Scenario: Keeps the given date

- **GIVEN** the date 2026-03-15 **WHEN** a date value object is created from it **THEN** its value is 2026-03-15

### Requirement: Validated creation accepts real dates

The validated creation SHALL accept any date after 1 January 1900 and up to a hundred years from the current UTC date, both limits as stated.

#### Scenario: Accepts the first day after the floor

- **GIVEN** the date 1900-01-02 **WHEN** a date value object is created with validation **THEN** it is created

#### Scenario: Accepts the ceiling itself

- **GIVEN** the current UTC date plus a hundred years **WHEN** a date value object is created with validation **THEN** it is created

### Requirement: Validated creation rejects dates on or before 1900

The validated creation SHALL reject a date on or before 1 January 1900 with the date value object's own validation error.

#### Scenario: Rejects the floor itself

- **GIVEN** the date 1900-01-01 **WHEN** a date value object is created with validation **THEN** it fails with the date value object's validation error

#### Scenario: Reports every failure of the empty date at once

- **GIVEN** the empty date 0001-01-01 **WHEN** a date value object is created with validation **THEN** it fails with one validation error that lists two failures, empty and too early

### Requirement: Validated creation rejects dates more than a century ahead

The validated creation SHALL reject a date later than a hundred years from the current UTC date with the date value object's own validation error.

#### Scenario: Rejects the day after the ceiling

- **GIVEN** the current UTC date plus a hundred years and one day **WHEN** a date value object is created with validation **THEN** it fails with the date value object's validation error

### Requirement: Unvalidated conversion never rejects

The unvalidated conversion SHALL build a date value object from any date, valid or not, without failing.

#### Scenario: Converts an impossible date

- **GIVEN** the empty date 0001-01-01 **WHEN** a date value object is converted from it without validation **THEN** it is built and its value is 0001-01-01

### Requirement: Absence propagates

Both the validated and the unvalidated creation SHALL have a form that takes an optional date and gives no value object when no date is given, without validating anything.

#### Scenario: No date gives no value object

- **GIVEN** no date **WHEN** a date value object is created with or without validation through the optional form **THEN** the result is no value object

#### Scenario: A supplied invalid date is still rejected

- **GIVEN** the date 1800-01-01 **WHEN** a date value object is created with validation through the optional form **THEN** it fails with the date value object's validation error

### Requirement: Equal dates are equal value objects

Two date value objects SHALL be equal when they hold the same date, and different otherwise.

#### Scenario: Same date, equal objects

- **GIVEN** two date value objects created from 2026-03-15 **WHEN** they are compared **THEN** they are equal

### Requirement: Prints as an ISO 8601 date

The date value object SHALL print its date as `yyyy-MM-dd`, whatever the current culture.

#### Scenario: Prints the same under any culture

- **GIVEN** a date value object for 2026-03-15 and a current culture that writes dates day first **WHEN** it is printed **THEN** the text is `2026-03-15`

### Requirement: Usable as a plain date

The date value object SHALL convert implicitly to the plain date it holds.

#### Scenario: Assigned to a plain date

- **GIVEN** a date value object for 2026-03-15 **WHEN** it is assigned to a plain date **THEN** the plain date is 2026-03-15

### Requirement: Its validation error is a typed domain validation error

The date value object's validation error SHALL be a validation error of the library's domain exception hierarchy, with a code of its own that no other exception type shares.

#### Scenario: Distinct code

- **GIVEN** the date value object's validation error **WHEN** its code is compared with the codes of every other exception type in the library **THEN** no other type has the same code
