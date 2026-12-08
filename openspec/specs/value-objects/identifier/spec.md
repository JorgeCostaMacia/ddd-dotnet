# value-objects/identifier Specification

## Purpose

Fixes what the `UuidValueObject` base accepts, so that the policy of an identifier lives in the value object that derives it.

## Requirements

### Requirement: Validated creation accepts every GUID

The validated creation of `UuidValueObject` SHALL accept every `Guid`, `Guid.Empty` included. An identifier that must not be empty says so in its own validator.

#### Scenario: The empty GUID

- GIVEN `Guid.Empty`, WHEN a `UuidValueObject` is created with validation, THEN it is created with that value
