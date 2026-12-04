# exceptions/error-codes Specification

## Purpose

Gives every error of the library a stable identity, so a log, an API response or a client can tell two errors apart by their code alone.

## Requirements

### Requirement: Every exception code is a UUIDv7

The fixed code of every exception type in the library SHALL be a version 7 UUID: the default codes of `DomainException`, `ErrorException`, `ExistException`, `NotFoundException` and `ValidationException`, and the code of every value object validation exception.

#### Scenario: The code of the UTC date-time validation exception

- GIVEN a `DateTimeUtcValueObjectValidationException` made from its failures, WHEN its code is read, THEN it is `01a24356-b48d-7734-a5dd-f83b12b68929`, a version 7 UUID

#### Scenario: The default code of a validation exception

- GIVEN the default code of `ValidationException`, WHEN its version is read, THEN it is 7

### Requirement: Every exception code is distinct

No two exception types in the library SHALL share a fixed code, the default codes of the `JorgeCostaMacia.DDD.Exception` package included.

#### Scenario: Value object codes against the defaults

- GIVEN the code of every value object validation exception and the five default codes of the exception package, WHEN they are compared, THEN no two are the same

#### Scenario: The double validation exception

- GIVEN a `DoubleValueObjectValidationException` made from its failures, WHEN its code is read, THEN it is `01a24356-b497-7c45-a967-15664ebf0d4b`, which no other exception type has
