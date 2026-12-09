# Changelog

Every released version, newest first. Each entry starts with what a consumer of these packages has to do, when there is something, then lists every change that reaches them. Changes to the docs, CI, tests or build alone are not listed. Up to 11.2.4, an entry listed only what to act on, and versions with nothing to act on were not listed.

## [13.0.2](https://github.com/JorgeCostaMacia/ddd-dotnet/compare/v13.0.1...v13.0.2) (2026-12-09)


### Maintenance

* **deps:** bump xunit.v3 to 4.0.4 and xunit.runner.visualstudio to 4.0.2 ([#41](https://github.com/JorgeCostaMacia/ddd-dotnet/issues/41)) ([de693f8](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/de693f82a242bae5a351c1622970e4715cbabd5b))

## [13.0.1](https://github.com/JorgeCostaMacia/ddd-dotnet/compare/v13.0.0...v13.0.1) (2026-12-09)


### Fixed

* accept an email domain with a letter outside the Basic Multilingual Plane ([f5f47e2](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/f5f47e228206724d8f485ee10fb9c958d010f475))

## [13.0.0](https://github.com/JorgeCostaMacia/ddd-dotnet/compare/v12.0.0...v13.0.0) (2026-12-08)


### ⚠ BREAKING CHANGES

* `DateTimeValueObject`, `DateTimeUtcValueObject` and `DateValueObject` accept every date, `0001-01-01` and `9999-12-31` included. Nothing fails to compile: a value object that relied on the range of the base accepts more dates. To keep the old range, add it to the validator of your own value object: `GreaterThan(new DateTime(1900, 1, 1, 0, 0, 0, DateTimeKind.Utc))` and `LessThan(DateTime.UtcNow.Date.AddYears(100).AddDays(1))` for a `DateTime`, or `GreaterThan(new DateOnly(1900, 1, 1))` and `LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow).AddYears(100))` for a `DateOnly`.
* `UuidValueObject` accepts `Guid.Empty`. Add `NotEmpty()` to the validator of each identifier that must not be empty.

### Added

* accept every value of the type in the date and UUID bases ([8578cdb](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/8578cdb79a69e838ad0f2316a818fe176ca0ef9a))

## [12.0.0](https://github.com/JorgeCostaMacia/ddd-dotnet/compare/v11.2.4...v12.0.0) (2026-12-05)


### ⚠ BREAKING CHANGES

* `ToString` of `Int`, `Long`, `Float`, `Double` and `Decimal` is invariant (`1.5`, never `1,5`), and of `DateTime` is ISO 8601 (`2026-06-01T10:00:00.0000000Z`). Update any code, log query or stored key that reads the old text. To format a value for display, use `Value.ToString(format, culture)`.
* The codes of `DateTimeUtcValueObjectValidationException`, `DoubleValueObjectValidationException` and `LongValueObjectValidationException` are UUIDv7 codes. Update the log queries or alerts that match the old codes.
* `ByteValueObject` compares by its content, and its `ToString` is Base64, not UTF-8 text. Update the code that reads the old text.
* A string with an offset no longer converts to the server's time zone. `DateTimeValueObject` keeps its wall-clock time, and `DateTimeUtcValueObject` converts it to UTC.
* `DateTimeValueObject.Convert(int)`, `Convert(float)` and `Convert(decimal)` are removed: they read the number as ticks. Code that calls them no longer compiles.
* `FloatValueObject` and `DoubleValueObject` reject NaN and infinity in `Create`, and a conversion that overflows throws.
* `EmailValueObject` rejects an address longer than 254 characters, a local part longer than 64 or with a dot at the end, a domain label with a hyphen at an end or a character that is not a letter, a digit or a hyphen, and an IP literal (`a@[192.0.2.1]`).
* `UriValueObject` counts the user information and the fragment in its equality, and an empty URI fails `Create`.
* A null text throws `ArgumentNullException` in every `Convert(string)`, so `StringValueObject.From(null)` and `Create(null)` and the types that derive from it throw it. A null `ByteValueObject` array fails `Create`.
* `PageNumberValueObject.Within` gives at least 1.
* The error code of `OrderTypeValueObjectValidator` is `OrderTypeValidator`. Update the code that matches `PredicateValidator`.

### Fixed

* accept the combining marks of an email domain in Devanagari, Tamil or Bengali ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* check the length, the local part and the domain labels of an email address ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* combine a date string and a time string with an offset into one moment in DateTimeUtc ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* compare a URI value object by the whole normalized URI, and reject an empty URI ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* compare ByteValueObject by its content, and write its ToString in Base64 ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* convert a decimal to the nearest double or float, the same on .NET 10 and .NET 11 ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* convert a double or a float to a decimal as it is written, the same on .NET 10 and .NET 11 ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* convert every DateTimeUtc overload to UTC, and combine a date and a time exact to the tick ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* count the pages of PageSize without an overflow, and throw when an offset does not fit ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* give a validation failure for a lone surrogate in a JSON value object ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* give an empty text for ToString of a String, Byte or Uri value object hydrated with null ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* give the DateTimeUtc, Double and Long validation exceptions UUIDv7 codes ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* keep the default type for an empty type, and show the short type name in the exception message ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* leave blank errors out of the message of an ErrorException ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* let PageNumberValueObject.Within give at least the first page ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* let the DateTime upper bound include the whole last day ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* move a time in a gap by the length of the gap, so a gap where two Linux rules meet no longer throws ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* read a DateTime string without the server's time zone ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* read the errors and failures of an exception once, and reject a null element ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* reject a null event in AddEvents, and add none of the events ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* reject an email with an IP literal ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* reject NaN and infinity in Float and Double, and throw when a conversion overflows ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* remove the DateTime Convert of int, float and decimal, which read the number as ticks ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* report the error code OrderTypeValidator in OrderTypeValueObjectValidator ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* take the UTC date for a time without a date in DateTimeUtcValueObject ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* throw ArgumentNullException for a null text in every Convert(string), and reject a null byte array ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* treat a whitespace message as no message in DomainException, ErrorException and ValidationException ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* turn a null list into an empty one in the full constructors of ErrorException and ValidationException ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))
* write ToString of the numbers in the invariant culture, and of DateTime in ISO 8601 ([a9e207e](https://github.com/JorgeCostaMacia/ddd-dotnet/commit/a9e207ed373c2e52c40177b57ac5ffc050992293))

## 11.2.0

`JorgeCostaMacia.DDD.ValueObject` adds `TimeValueObject`, a time of day without a date over `TimeOnly`, the pair of `DateValueObject`, with `TimeValueObjectValidator` and `TimeValueObjectValidationException`. It is a local wall-clock time: keep the time zone in another field when the domain needs one, and use `DateTimeUtcValueObject` for a moment in time. Its validator accepts every time of day, midnight included. It prints as ISO 8601 (`08:30:00`) in any culture.

## 11.1.0

`JorgeCostaMacia.DDD.ValueObject` adds `DateValueObject`, a calendar date without a time over `DateOnly`, with `DateValueObjectValidator` and `DateValueObjectValidationException`. Use it where a field is a date and not an instant (a birth date, a due date) instead of `DateTimeValueObject`. It rejects what `DateTimeValueObject` rejects: an empty date, one on or before 1 January 1900, and one more than a hundred years ahead. It prints as ISO 8601 (`2026-03-15`) in any culture.

Every package now targets .NET 11 as well as .NET 10. Nothing to change: NuGet picks the assembly of your runtime.

## 11.0.0

The five packages continue those of shared-net under new ids and namespaces: `JorgeCostaMacia.Aggregate`, `.DomainEvent`, `.Entity`, `.Exception` and `.ValueObject` are `JorgeCostaMacia.DDD.Aggregate`, `.DDD.DomainEvent` and so on. Swap each `PackageReference` for its `JorgeCostaMacia.DDD.<X>` counterpart and rename the namespaces in your `using`s (`JorgeCostaMacia.ValueObject.Domain` becomes `JorgeCostaMacia.DDD.ValueObject.Domain`); the types, their members and their behaviour are those of 10.1.5. `JorgeCostaMacia.GuidMySqlConverter` and `JorgeCostaMacia.ValueObject.EfConverter` do not continue: MySqlConnector's `GuidFormat=Binary16` stores the GUIDs, and EF Core's `ComplexProperty` over `.Value` maps the value objects.
