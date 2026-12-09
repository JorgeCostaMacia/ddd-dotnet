# Value objects

`JorgeCostaMacia.DDD.ValueObject` gives one immutable `record` for each primitive and for a few semantic types. Each one has the same creation surface, a FluentValidation validator and a typed validation exception. A value object of your own derives from the base that holds its primitive, as `OrderQuantity` does below.

## The creation surface

Every value object has a hydration constructor and four static factories, all on the base's natural primitive:

| Member | Input | Returns | What it does |
| --- | --- | --- | --- |
| `new X(value)` | a value | `X` | Hydrates: assigns the value as it is. No conversion, no validation. ORMs and deserializers use it. |
| `X.From(value)` | a value | `X`, never null | Converts the value through `Convert`. It does not validate. |
| `X.Create(value)` | a value | `X`, never null | `From`, then the type's validator. Nothing invalid gets out of it. |
| `X.FromOrNull(value)` | a value or null | `X?` | Null in, null out. A value goes through `From`. |
| `X.CreateOrNull(value)` | a value or null | `X?` | Null in, null out. A value goes through `Create`. |

- **The `OrNull` pair is about absence, not failure.** It answers "the field did not come: what do I build?". A value that did come is still converted, and `CreateOrNull` still validates it. That is why there is no `TryFrom`: `From` cannot fail, so there is nothing to try. There is no `FromOrDefault` either: to coerce an out-of-range value hides the caller's mistake.
- **`CreateOrNull` branches on what `FromOrNull` returned** (`vo?.Validate()`), not on the input. It stays correct if a `From` ever maps a sentinel value to absence.
- **One input type per value object.** A second overload of a factory (`FromOrNull(string?)` and `FromOrNull(int?)`) makes `FromOrNull(null)` ambiguous (`CS0121`). The caller converts any other primitive.
- `Value` holds the primitive. An implicit operator converts a value object to its primitive.
- **`ToString()` is culture-invariant**: it returns the same text whatever the culture of the thread. A number is written in the invariant culture, a `DateTime` in the ISO 8601 round-trip format (`"O"`), a `DateOnly` as `yyyy-MM-dd`, a `TimeOnly` as `HH:mm:ss.FFFFFFF` and a `byte[]` as Base64. To format a value for display, the caller uses `Value.ToString(format, culture)`.
- **Two value objects are equal when they have the same type and the same value.** `ByteValueObject` compares the content of its arrays, not their references. `UriValueObject` compares the whole normalized URI (`AbsoluteUri`, or the text of a relative one): the case of the scheme and the host and the escaping do not count, but the user information and the fragment do, unlike `Uri.Equals`. `DateTimeValueObject` follows `DateTime.Equals`, which ignores the `Kind`: `10:00` `Utc` equals `10:00` `Unspecified`, so a value that a database reads back with another `Kind` is still equal to itself.
- **`ByteValueObject` keeps the array it receives**, without a copy. Neither the code that creates it nor a reader of `Value` must modify that array.

## A value object of your own

Derive from the base and declare **all four factories**, each with `static new`. A factory returns its own type, so the base's factories return the base type. If your type does not declare one, a call to it compiles, returns the base type and runs only the base's validator: your rule does not run, and nothing reports it. The compiler checks the `new` modifier both ways: `CS0108` when it is missing, `CS0109` when it hides nothing.

```csharp
internal sealed record OrderQuantity : IntValueObject
{
    public OrderQuantity(int value) : base(value) { }

    public static new OrderQuantity From(int value) => new OrderQuantity(Convert(value));

    public static new OrderQuantity? FromOrNull(int? value) => value is null ? null : From(value.Value);

    public static new OrderQuantity Create(int value)
    {
        OrderQuantity vo = From(value);
        vo.Validate();

        return vo;
    }

    public static new OrderQuantity? CreateOrNull(int? value)
    {
        OrderQuantity? vo = FromOrNull(value);
        vo?.Validate();

        return vo;
    }

    private void Validate() => OrderQuantityValidator.Create().ValidateAndThrow(this);
}
```

The type reaches its validator through one `private void Validate()`. How to write that validator is in [validation.md](validation.md).

## Convert: the one place where a value changes

Each base has a `protected static Convert` that takes the input to the base's representation. Every factory goes through it, and nothing else changes a value.

- `StringValueObject` trims. `GroupByValueObject`, `OrderByValueObject` and `OrderTypeValueObject` also convert to upper case: `OrderByValueObject.From("createdAt")` gives `CREATEDAT`. Only their `Convert(string)` converts to upper case: the other `Convert` overloads that they inherit from `StringValueObject` give the base's text (`Convert(true)` gives `True`). `DateTimeUtcValueObject` gives an instant in UTC: a `Local` value is converted, and an `Unspecified` one is taken as UTC. `DateValueObject` and `TimeValueObject` take the date or the time of a `DateTime`. `UuidValueObject` parses a trimmed string.
- A string becomes a `DateTime` in the invariant culture, by the rule of its base, and never through the time zone of the server. In `DateTimeValueObject`, a value that ends in `Z` gives `Utc` with the same clock time, and any other value, `GMT` included, gives the wall-clock time as written, with `Unspecified`: an offset is dropped without a conversion (`10:00+05:00` gives `10:00`). In `DateTimeUtcValueObject`, a value with a zone gives the same instant in UTC (`10:00+05:00` gives `05:00`), and a value without a zone is taken as UTC. In both, a time without a date and without a zone takes the current UTC date, never the date of the server. In `DateTimeValueObject`, a value with an offset whose UTC instant falls out of the range of `DateTime` (`9999-12-31T23:30-05:00`) throws `FormatException`. Npgsql, without its legacy timestamp switch, does not write a `Utc` value to a `timestamp without time zone` column: store a `DateTimeUtcValueObject` in `timestamp with time zone`.
- `DateTimeUtcValueObject` also has a protected `Convert(DateTime, TimeZoneInfo)`. It reads the value as a wall-clock time in the zone, whatever its `Kind`, and gives the same instant in UTC. A time in the gap of a daylight-saving change does not exist in the zone, so it moves forward by the length of the gap: it is read with the offset in force before the gap, so `2026-03-29 02:30` in `Europe/Madrid` gives `01:30` UTC. This holds on Windows and Linux, and for a gap that comes from a change of the base offset of the zone. An ambiguous time, which occurs two times, is taken as standard time.
- `BoolValueObject.Convert(string)` trims the text and ignores its case. `TRUE`, `1`, `YES`, `Y`, `SI`, `SÍ` and `S` give `true`, and `FALSE`, `0`, `NO` and `N` give `false`. Any other text throws `FormatException`. Its number overloads read only 0 and 1: any other number throws `FormatException`.
- `IntValueObject.Convert(string)` and `LongValueObject.Convert(string)` read the text as a `decimal`. A text with an exponent is read (`"1e3"` gives 1000), and a text with a fraction throws `FormatException`. A `decimal` keeps 28 or 29 significant digits: a fraction after them cannot be seen and is rounded, so `"1.00000000000000000000000000001"` gives 1. A number out of the range of the type throws `OverflowException`.
- `UriValueObject.Convert(string)` trims the text and reads it as a relative or an absolute URI. An empty or whitespace text throws `UriFormatException`.
- A type that represents something else **hides** `Convert` with `private static new`, and its factories use the new one. To keep the base's conversion, call it by the base's name:

  ```csharp
  // The store keeps microseconds: one value in memory, on the wire and in the table.
  private static new DateTime Convert(DateTime value)
  {
      DateTime utc = DateTimeUtcValueObject.Convert(value);

      return new DateTime(utc.Ticks - (utc.Ticks % TimeSpan.TicksPerMicrosecond), utc.Kind);
  }
  ```

- A type that must keep its source's text as it came hides it with `private static new string Convert(string value) => value ?? throw new ArgumentNullException(nameof(value));`.
- Calls inside the base still use the base's `Convert`. Hiding changes only the derived type's factories.
- A conversion never changes a value beyond its rule: it drops no thousands separator and truncates no fraction into an integer. When the input is not of the type, it throws. Every protected `Convert(string)` throws `ArgumentNullException` for a null text, so `StringValueObject.From(null)`, `StringValueObject.Create(null)` and the same calls on the types that derive from it throw `ArgumentNullException`. `FloatValueObject` and `DoubleValueObject` throw `OverflowException` when a finite input is out of their range, which would otherwise give an infinity, and when a text is infinite (`Infinity`). In their range, they give the nearest value that their type can hold, so a conversion can lose precision: a `float` has about 7 significant digits and a `double` about 15 to 17. This applies to `FloatValueObject` from an `int`, a `long`, a `double` or a `decimal` (`16777217` gives `16777216`), and to `DoubleValueObject` from a `long` or a `decimal` (`9007199254740993` gives `9007199254740992`). From a `decimal`, both read its invariant text, which gives the nearest value, the same on .NET 10 and .NET 11. `DecimalValueObject` converts a `double` or a `float` through its shortest round-trip text, the number as it is written: `0.1` gives `0.1`, not the binary error of the double, and the result is the same on .NET 10 and .NET 11. A double has no trailing zeros, so `1.50` gives `1.5`: to keep the scale, read the source as a `decimal`.

## No coercion, no defaults

- **A value object never pulls a value into range.** A value out of range is the caller's mistake, and `Create` throws the typed exception.
- **No `Default` and no public `Max`.** A default is the caller's policy, and a public bound invites code to clamp against it. The bound is a literal in the validator.
- **The primitive bases accept every value of their type, and the bases with a meaning (an email, a page) check that meaning.** The table below lists every check. Any further policy (not empty, a range, a format, a closed list) goes in the validator of your own type. A derived validator can add a rule but never remove one that it includes, so a base never holds a policy: a layer that keeps what its source sent must be able to leave the policy out. [validation.md](validation.md) shows the usual date range and the identifier that is not empty.

## The bases

| Base | Primitive | What its validator checks |
| --- | --- | --- |
| `StringValueObject` | `string` | Nothing: an empty string passes. |
| `IntValueObject`, `LongValueObject`, `DecimalValueObject` | the number | Nothing. |
| `FloatValueObject`, `DoubleValueObject` | the number | Finite (not NaN or infinity). |
| `BoolValueObject` | `bool` | Nothing. |
| `ByteValueObject` | `byte[]`: the public factories take only a `byte[]`, and a Base64 string goes through the protected `Convert` of a derived type | Not null. An empty array passes. |
| `UuidValueObject` | `Guid` | Nothing: `Guid.Empty` passes. |
| `DateTimeValueObject` | `DateTime` | Nothing: `0001-01-01` and `9999-12-31` pass. |
| `DateTimeUtcValueObject` | `DateTime`, in UTC | Nothing, as `DateTimeValueObject`. |
| `DateValueObject` | `DateOnly` | Nothing: `0001-01-01` and `9999-12-31` pass. |
| `TimeValueObject` | `TimeOnly` | Nothing: midnight passes. |
| `EmailValueObject` | `string` | Not empty, and an email address exactly as written: at most 254 characters, at most 64 before the `@` with no dot at the end, and a domain of labels of 1 to 63 characters made of letters of any script with their combining marks, digits and hyphens, that start with a letter or a digit, do not end with a hyphen, and no dot at the end. An IP literal (`a@[192.0.2.1]`) fails: it skips every check on the domain and can make a mail server deliver to a host of the internal network. |
| `Ipv4ValueObject` | `string` | Not empty, and an IPv4 address exactly as written. |
| `JsonValueObject` | `string` | Not empty, and a JSON document. A document nested deeper than 64 levels (the default `MaxDepth` of `JsonDocument`) and a text that is not valid UTF-16, such as a lone surrogate, are validation failures. |
| `UriValueObject` | `Uri`: the public factories take only a `Uri`, and a string goes through the protected `Convert` of a derived type | Not null, and not empty (`OriginalString`). The format is the `Uri` type's own. |
| `PageNumberValueObject`, `PageSizeValueObject` | `int` | Above zero. |
| `GroupByValueObject`, `OrderByValueObject` | `string` | Not empty. |
| `OrderTypeValueObject` | `string` | `ASC` or `DESC`. Another value fails with the error code `OrderTypeValidator`. |

A base that derives from another one (`EmailValueObject : StringValueObject`, `PageSizeValueObject : IntValueObject`, `DateTimeUtcValueObject : DateTimeValueObject`) also runs its parent's checks.

## Paging arithmetic

`PageSizeValueObject` and `PageNumberValueObject` do the two calculations that a paged query otherwise writes by hand:

```csharp
PageSizeValueObject size = PageSizeValueObject.Create(10);
PageNumberValueObject page = PageNumberValueObject.Create(9);

int pages = size.Pages(25);         // 3: the division rounds up, so the last, partial page is kept
int current = page.Within(pages);   // 3: a page after the last one becomes the last one
int offset = size.Offset(current);  // 20: the rows to skip; the first page skips none
```

`Pages` and `Within` accept every input. `Within` gives at least 1: with no pages (`Within(0)`), it gives the first page, which is a valid page number, and its offset is 0. `Offset` throws `OverflowException` when the offset does not fit in an `int`, which cannot happen when the page was first bounded with `Within`, as above. These guarantees hold for a size made with `Create`, which validated its value.

## A composite value object

A value object made of other value objects, such as a range of two page numbers, is a plain `record` that implements `IValueObject` and holds its parts. It does not derive from a base. Its validator runs the validator of each part, and then the rule across them (`start <= end`).
