# exceptions/messages Specification

## Purpose

Makes the message of a domain exception the same for every form of no message, so a log line never ends in an empty arrow and a validation error always says what failed.

## Requirements

### Requirement: A message without text adds no separator

A `DomainException` SHALL treat a null, empty or whitespace message as no message: its `Message` is `<id>/<Type>` with no ` => ` suffix.

#### Scenario: A whitespace message

- GIVEN a domain exception made with the message `"   "`, WHEN its `Message` is read, THEN it is `<id>/DomainException`, with no ` => `

#### Scenario: An empty message

- GIVEN a domain exception made with the message `""`, WHEN its `Message` is read, THEN it is `<id>/DomainException`

### Requirement: A validation exception without text lists its failures

A `ValidationException` SHALL treat a null, empty or whitespace message as no message, and then describe itself by its failures, each as `Property: message`, joined with `; `.

#### Scenario: A whitespace message with two failures

- GIVEN the failures `Name: is required` and `Age: must be positive` and the message `"   "`, WHEN a validation exception is made from them, THEN its `Message` is `<id>/ValidationException => Name: is required; Age: must be positive`

#### Scenario: An empty message with two failures

- GIVEN the same two failures and the message `""`, WHEN a validation exception is made from them, THEN its `Message` is `<id>/ValidationException => Name: is required; Age: must be positive`
