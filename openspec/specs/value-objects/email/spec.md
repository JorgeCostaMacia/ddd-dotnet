# value-objects/email Specification

## Purpose

Fixes which text `EmailValueObject` accepts, so a validated value is one address that a mail server can take, and never a display name, a list or an address that the standard forbids.

## Requirements

### Requirement: An email is one address exactly as written

The validated creation of `EmailValueObject` SHALL accept a text only when it parses as one email address and equals that address.

#### Scenario: A display name around the address

- GIVEN the text `Name <a@b.com>`, WHEN an `EmailValueObject` is created with validation, THEN it fails with the `EmailValidator` code

#### Scenario: A non-ASCII domain

- GIVEN the text `jose@españa.es`, WHEN an `EmailValueObject` is created with validation, THEN it is created with that value

### Requirement: An email keeps the length limits of the standard

The validated creation of `EmailValueObject` SHALL reject an address of more than 254 characters, and a local part of more than 64.

#### Scenario: A local part of 65 characters

- GIVEN an address whose local part has 65 characters, WHEN an `EmailValueObject` is created with validation, THEN it fails with the `EmailLocalPartValidator` code

#### Scenario: An address of 255 characters

- GIVEN an address of 255 characters, WHEN an `EmailValueObject` is created with validation, THEN it fails with the `EmailLengthValidator` code

### Requirement: An email has a well-formed local part and domain

The validated creation of `EmailValueObject` SHALL reject an unquoted local part that ends in a dot, an IP literal in brackets, and a domain that has a dot at the end or a label that is empty, longer than 63 characters, starts with a hyphen or a combining mark, ends with a hyphen, or has a character other than a letter, a combining mark, a digit, a hyphen or a joiner (ZWJ, ZWNJ).

#### Scenario: A dot at the end of the local part

- GIVEN the text `a.@c.com`, WHEN an `EmailValueObject` is created with validation, THEN it fails with the `EmailLocalPartValidator` code

#### Scenario: A label that starts with a hyphen

- GIVEN the text `a@-b.com`, WHEN an `EmailValueObject` is created with validation, THEN it fails with the `EmailDomainValidator` code

#### Scenario: An IP literal

- GIVEN the text `a@[1.2.3.4]`, WHEN an `EmailValueObject` is created with validation, THEN it fails with the `EmailDomainValidator` code

#### Scenario: A domain in a script with combining marks

- GIVEN the text `a@भारत.in`, WHEN an `EmailValueObject` is created with validation, THEN it is created with that value

#### Scenario: A domain with a letter outside the Basic Multilingual Plane

- GIVEN the text `a@𠮷野家.jp`, whose first letter is two UTF-16 code units, WHEN an `EmailValueObject` is created with validation, THEN it is created with that value
