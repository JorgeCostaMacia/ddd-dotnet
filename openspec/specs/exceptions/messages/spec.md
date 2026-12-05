# exceptions/messages Specification

## Purpose

Makes the message of a domain exception the same for every form of no message, so a log line never ends in an empty arrow and a validation error always says what failed.

## Requirements

### Requirement: A message without text adds no separator

The constructor with optional metadata of a `DomainException` SHALL treat a null, empty or whitespace message as no message: its `Message` is `<id>/<Type>` with no ` => ` suffix. A message with text SHALL be trimmed and written after ` => `.

#### Scenario: A whitespace message

- GIVEN a domain exception made with the message `"   "`, WHEN its `Message` is read, THEN it is `<id>/DomainException`, with no ` => `

#### Scenario: An empty message

- GIVEN a domain exception made with the message `""`, WHEN its `Message` is read, THEN it is `<id>/DomainException`

#### Scenario: A message with spaces around it

- GIVEN a domain exception made with the message `"  boom  "`, WHEN its `Message` is read, THEN it is `<id>/DomainException => boom`

### Requirement: The full constructor keeps its message as given

The constructor with explicit metadata of a `DomainException` SHALL keep the message as it is given: it adds no id and no type, and it does not trim the message.

#### Scenario: A message from a transport

- GIVEN a domain exception made with the constructor with explicit metadata and the message `raw message`, WHEN its `Message` is read, THEN it is `raw message`

### Requirement: The message names the type by its short name

The constructor with optional metadata SHALL write the type in `Message` as the short name of the type, as `Type.Name` gives it: the namespace, the declaring type of a nested type and the generic arguments are dropped. A null, empty or whitespace `aggregateType` SHALL take the default type of the base.

#### Scenario: A type with a namespace

- GIVEN a domain exception made with the type `A.B.C.Widget` and the message `boom`, WHEN its `Message` is read, THEN it is `<id>/Widget => boom`

#### Scenario: A nested type

- GIVEN a domain exception made with the type `Shop.Errors+OrderNotFound`, WHEN its `Message` is read, THEN it is `<id>/OrderNotFound`

#### Scenario: A whitespace type

- GIVEN a not-found exception made with the type `"   "`, WHEN its `AggregateType` is read, THEN it is the default type of `NotFoundException`

### Requirement: The errors and the failures are read once

The constructors with optional metadata of `ErrorException` and `ValidationException` SHALL read the sequence of errors or failures once, and give the same items to the message and to `Errors` or `Validations`. A null sequence SHALL throw `ArgumentNullException`, and a null element SHALL throw `ArgumentException`.

#### Scenario: A null sequence of errors

- GIVEN a null sequence of errors, WHEN an error exception is made from it, THEN it throws `ArgumentNullException`

#### Scenario: A null failure

- GIVEN a sequence of failures that holds a null, WHEN a validation exception is made from it, THEN it throws `ArgumentException`

### Requirement: A validation exception without text lists its failures

The constructor with optional metadata of a `ValidationException` SHALL treat a null, empty or whitespace message as no message, and then describe itself by its failures, each as `Property: message`, joined with `; `.

#### Scenario: A whitespace message with two failures

- GIVEN the failures `Name: is required` and `Age: must be positive` and the message `"   "`, WHEN a validation exception is made from them, THEN its `Message` is `<id>/ValidationException => Name: is required; Age: must be positive`

#### Scenario: An empty message with two failures

- GIVEN the same two failures and the message `""`, WHEN a validation exception is made from them, THEN its `Message` is `<id>/ValidationException => Name: is required; Age: must be positive`
