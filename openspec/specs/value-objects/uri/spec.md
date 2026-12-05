# value-objects/uri Specification

## Purpose

Fixes when two URI value objects are the same value and which URI a validated value object holds, so a credential or a route that differs is never taken for the same URI, and an empty URI never passes.

## Requirements

### Requirement: URI value objects are equal by the whole normalized URI

Two `UriValueObject` instances of the same type SHALL be equal, by `Equals` and by `==`, and have the same hash code when their normalized URIs are the same: the `AbsoluteUri` of an absolute URI, or the text of a relative one. The case of the scheme and the host and the escaping SHALL not count. The user information and the fragment SHALL count, unlike `Uri.Equals`.

#### Scenario: Another case of the scheme and the host

- GIVEN the URIs `HTTPS://HOST/x` and `https://host/x`, WHEN their value objects are compared, THEN they are equal and their hash codes are the same

#### Scenario: An escaped character

- GIVEN the URIs `https://host/%41` and `https://host/A`, WHEN their value objects are compared, THEN they are equal and their hash codes are the same

#### Scenario: Another user

- GIVEN the URIs `https://alice:pw@host/x` and `https://bob@host/x`, WHEN their value objects are compared, THEN they are not equal

#### Scenario: Another fragment

- GIVEN the URIs `https://host/x` and `https://host/x#top`, WHEN their value objects are compared, THEN they are not equal

### Requirement: A validated URI value object has a URI that is not empty

The validator of `UriValueObject` SHALL reject a null URI with the error code `NotNullValidator`, and a URI whose `OriginalString` is empty, with the `UriValueObjectValidationException`.

#### Scenario: A null URI

- GIVEN a null URI, WHEN a `UriValueObject` is created with validation, THEN it fails with the `UriValueObjectValidationException`, which holds one failure with the code `NotNullValidator`

#### Scenario: An empty relative URI

- GIVEN a relative URI made from the text `""`, WHEN a `UriValueObject` is created with validation, THEN it fails with the `UriValueObjectValidationException`

#### Scenario: A relative URI

- GIVEN the relative URI `relative/path`, WHEN a `UriValueObject` is created with validation, THEN it is created with that value

### Requirement: A text without characters is not a URI

The protected conversion `Convert(string)` of `UriValueObject` SHALL trim the text and read it as a relative or an absolute URI. An empty or whitespace text SHALL throw `UriFormatException`, and a null text SHALL throw `ArgumentNullException`.

#### Scenario: An empty text

- GIVEN the text `""`, WHEN a derived `UriValueObject` converts it, THEN it throws `UriFormatException`

#### Scenario: A whitespace text

- GIVEN the text `"   "`, WHEN a derived `UriValueObject` converts it, THEN it throws `UriFormatException`

#### Scenario: A padded absolute URI

- GIVEN the text `  https://example.com/api/v1?x=1  `, WHEN a derived `UriValueObject` converts it, THEN the result is the absolute URI `https://example.com/api/v1?x=1`
