# value-objects/time-of-day Specification

## Purpose

Lets a domain hold a time of day without a date (an opening hour, the start of a shift) as a value object, created, compared and printed the same way as every other value object of the library.

## Requirements

### Requirement: Holds a time without a date

The time value object SHALL keep exactly the time of day it is given, with no date and no time zone.

#### Scenario: Keeps the given time

- **GIVEN** the time 08:30 **WHEN** a time value object is created from it **THEN** its value is 08:30

### Requirement: Validated creation accepts every time of day

The validated creation SHALL accept every time of day, from midnight to the last instant before the next midnight.

#### Scenario: Accepts midnight

- **GIVEN** the time 00:00 **WHEN** a time value object is created with validation **THEN** it is created

#### Scenario: Accepts the last instant of the day

- **GIVEN** the time 23:59:59.9999999 **WHEN** a time value object is created with validation **THEN** it is created

### Requirement: Absence propagates

Both the validated and the unvalidated creation SHALL have a form that takes an optional time and gives no value object when no time is given.

#### Scenario: No time gives no value object

- **GIVEN** no time **WHEN** a time value object is created with or without validation through the optional form **THEN** the result is no value object

### Requirement: Equal times are equal value objects

Two time value objects SHALL be equal when they hold the same time of day, and different otherwise.

#### Scenario: Same time, equal objects

- **GIVEN** two time value objects created from 08:30 **WHEN** they are compared **THEN** they are equal

### Requirement: Prints as an ISO 8601 time

The time value object SHALL print its time as `HH:mm:ss`, followed by the fraction of a second only when it is not zero and without trailing zeros, whatever the current culture.

#### Scenario: Prints a whole second the same under any culture

- **GIVEN** a time value object for 08:30 and a current culture with another time format **WHEN** it is printed **THEN** the text is `08:30:00`

#### Scenario: Prints the fraction without trailing zeros

- **GIVEN** a time value object for 08:30:00.5 **WHEN** it is printed **THEN** the text is `08:30:00.5`

### Requirement: Usable as a plain time

The time value object SHALL convert implicitly to the plain time of day it holds.

#### Scenario: Assigned to a plain time

- **GIVEN** a time value object for 08:30 **WHEN** it is assigned to a plain time **THEN** the plain time is 08:30

### Requirement: Its validation error is a typed domain validation error

The time value object's validation error SHALL be a validation error of the library's domain exception hierarchy, with a code of its own that no other exception type shares.

#### Scenario: Distinct code

- **GIVEN** the time value object's validation error **WHEN** its code is compared with the codes of every other exception type in the library **THEN** no other type has the same code
