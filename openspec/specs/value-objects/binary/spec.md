# value-objects/binary Specification

## Purpose

Gives the byte value object value semantics, so two value objects with the same bytes are the same value in a comparison, a set or a dictionary, and makes sure that a validated byte value object has an array.

## Requirements

### Requirement: Byte value objects are equal by content

Two `ByteValueObject` instances of the same type SHALL be equal, by `Equals` and by `==`, and have the same hash code when their arrays hold the same bytes in the same order, whatever the references of the arrays. A different content or a different type is not equal.

#### Scenario: The same bytes in two arrays

- GIVEN two `ByteValueObject` instances made from two arrays of the bytes 1, 2, 3, WHEN they are compared, THEN they are equal, `==` is true and their hash codes are the same

#### Scenario: A different byte

- GIVEN a `ByteValueObject` of the bytes 1, 2, 3 and one of the bytes 1, 2, 4, WHEN they are compared, THEN they are not equal and `!=` is true

#### Scenario: The same bytes in a derived type

- GIVEN a `ByteValueObject` of the byte 1 and a derived byte value object of the byte 1, WHEN they are compared, THEN they are not equal

### Requirement: A validated byte value object has an array

The validator of `ByteValueObject` SHALL reject a null array with the `ByteValueObjectValidationException`, and SHALL accept an empty array.

#### Scenario: A null array

- GIVEN a null array, WHEN a `ByteValueObject` is created with validation, THEN it fails with the `ByteValueObjectValidationException`

#### Scenario: An empty array

- GIVEN an empty array, WHEN a `ByteValueObject` is created with validation, THEN it is created with that value
