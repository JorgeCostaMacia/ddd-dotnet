using System.Globalization;
using FluentValidation;

namespace JorgeCostaMacia.DDD.ValueObject.Domain;

/// <summary>
/// Represents an immutable <b>Value Object</b> that encapsulates a single <see cref="DateTime"/> value.
/// </summary>
/// <remarks>
/// <para>
/// This class serves as the base for domain Value Objects based on time points (e.g., CreatedAt, EventDate).
/// It <b>preserves the supplied value's <see cref="DateTimeKind"/> as-is</b> — it does not convert the timezone.
/// Use <see cref="DateTimeUtcValueObject"/> when you need a UTC guarantee. Equality follows
/// <see cref="DateTime.Equals(DateTime)"/>, which ignores the kind: a value that a database reads back with another
/// kind is still equal to itself.
/// </para>
/// <para>
/// It exposes a constructor and four factories: the constructor hydrates (raw assignment for ORMs and
/// deserializers), <see cref="From(DateTime)"/> converts (materializes, unvalidated) and
/// <see cref="Create(DateTime)"/> fabricates validated (nothing invalid escapes it).
/// <c>FromOrNull</c> and <c>CreateOrNull</c> do the same, and give <see langword="null"/> for a null input.
/// </para>
/// <para>
/// The factories take the type's natural primitive (<see cref="DateTime"/>). The protected <c>Convert</c>
/// family carries the conversion logic from other representations (strings, date/time parts), so
/// Value Objects deriving from this one in consuming contexts can reuse and redefine it.
/// </para>
/// </remarks>
public record DateTimeValueObject : IValueObject
{
    /// <summary>
    /// The immutable <see cref="DateTime"/> value encapsulated by this Value Object, stored as provided.
    /// </summary>
    public DateTime Value { get; init; }

    /// <summary>
    /// <b>Hydration Constructor.</b> Assigns the value as-is, bypassing validation.
    /// Reserved for infrastructure (ORMs, deserializers, database mapping).
    /// </summary>
    /// <param name="value">The DateTime value to encapsulate.</param>
    public DateTimeValueObject(DateTime value)
    {
        Value = value;
    }

    /// <summary>
    /// Converts: materializes a new <see cref="DateTimeValueObject"/> from the natural primitive through
    /// <see cref="Convert(DateTime)"/>, preserving its <see cref="DateTimeKind"/> and <b>without validating it</b>.
    /// This is the path composites use to build their parts.
    /// </summary>
    /// <param name="value">The source <see cref="DateTime"/> value.</param>
    /// <returns>A new, unvalidated <see cref="DateTimeValueObject"/> instance.</returns>
    public static DateTimeValueObject From(DateTime value) => new DateTimeValueObject(Convert(value));

    /// <summary>
    /// Converts, propagating absence: gives <see langword="null"/> when <paramref name="value"/> is
    /// <see langword="null"/>, otherwise
    /// the same result as <see cref="From(DateTime)"/> — <b>without validating it</b>.
    /// </summary>
    /// <param name="value">The DateTime value to encapsulate, or <see langword="null"/>.</param>
    /// <returns>A new, unvalidated <see cref="DateTimeValueObject"/> instance, or <see langword="null"/>.</returns>
    public static DateTimeValueObject? FromOrNull(DateTime? value) => value is null ? null : From(value.Value);

    /// <summary>
    /// Creates: materializes the value through <see cref="From(DateTime)"/> and validates it —
    /// nothing invalid escapes this factory.
    /// </summary>
    /// <param name="value">The source <see cref="DateTime"/> value.</param>
    /// <returns>A new, validated <see cref="DateTimeValueObject"/> instance.</returns>
    /// <exception cref="DateTimeValueObjectValidationException">Thrown when the resulting value violates a validation
    /// rule.</exception>
    public static DateTimeValueObject Create(DateTime value)
    {
        DateTimeValueObject vo = From(value);
        vo.Validate();

        return vo;
    }

    /// <summary>
    /// Creates, propagating absence: gives <see langword="null"/> when <paramref name="value"/> is
    /// <see langword="null"/>, otherwise the
    /// same result as <see cref="Create(DateTime)"/>. Absence short-circuits; a supplied value still has to be valid.
    /// </summary>
    /// <param name="value">The DateTime value to encapsulate, or <see langword="null"/>.</param>
    /// <returns>A new, validated <see cref="DateTimeValueObject"/> instance, or <see langword="null"/>.</returns>
    /// <exception cref="DateTimeValueObjectValidationException">Thrown when a supplied value violates a validation
    /// rule.</exception>
    public static DateTimeValueObject? CreateOrNull(DateTime? value)
    {
        DateTimeValueObject? vo = FromOrNull(value);
        vo?.Validate();

        return vo;
    }

    /// <summary>Runs this value object through its own validator, throwing when a rule fails.</summary>
    private void Validate() => DateTimeValueObjectValidator.Create().ValidateAndThrow(this);

    /// <summary>
    /// Returns the <see cref="DateTime"/> value as-is, preserving its <see cref="DateTimeKind"/>.
    /// </summary>
    protected static DateTime Convert(DateTime value) => value;

    /// <summary>
    /// Combines the date part of the first parameter with the time of day of the second parameter, exact to the
    /// tick. The result keeps the <see cref="DateTimeKind"/> of <paramref name="valueDate"/>.
    /// </summary>
    protected static DateTime Convert(DateTime valueDate, DateTime valueTime)
        => Convert(valueDate.Date + valueTime.TimeOfDay);

    /// <summary>
    /// Combines a <see cref="DateOnly"/> and a <see cref="TimeOnly"/> into a <see cref="DateTime"/> (kind unspecified).
    /// </summary>
    protected static DateTime Convert(DateOnly valueDate, TimeOnly valueTime)
        => Convert(valueDate.ToDateTime(valueTime));

    /// <summary>
    /// Parses a string into a <see cref="DateTime"/>, trimming whitespace first, in the invariant culture. A value
    /// that ends in <c>Z</c> gives <see cref="DateTimeKind.Utc"/> with the same clock time. A value with an offset or
    /// with <c>GMT</c> gives the wall-clock time as written, with <see cref="DateTimeKind.Unspecified"/>: the zone is
    /// dropped, not applied. A value without a zone gives the time as written, with
    /// <see cref="DateTimeKind.Unspecified"/>. The time zone of the server never takes part. A value with an offset
    /// whose UTC instant falls out of the range of <see cref="DateTime"/> (a few hours from <c>0001-01-01</c> or from
    /// <c>9999-12-31</c>, such as <c>9999-12-31T23:30-05:00</c>) throws <see cref="FormatException"/>, also when the
    /// date and time as written are a value of the type.
    /// </summary>
    protected static DateTime Convert(string value) => Convert(Parse(value));

    /// <summary>
    /// Parses separate date and time strings, each with the rule of <see cref="Convert(string)"/>, and combines the
    /// date of the first with the time of day of the second through <see cref="Convert(DateTime, DateTime)"/>. The
    /// result keeps the <see cref="DateTimeKind"/> of the date.
    /// </summary>
    protected static DateTime Convert(string valueDate, string valueTime)
        => Convert(Parse(TextInput.Trim(valueDate)), Parse(TextInput.Trim(valueTime)));

    /// <summary>
    /// Parses a trimmed string in the invariant culture through <see cref="DateTimeOffset"/>, which keeps the
    /// wall-clock time as written and never converts it to local time: a value that ends in <c>Z</c> gives
    /// <see cref="DateTimeKind.Utc"/>, and any other value, with an offset, with <c>GMT</c> or without a zone, gives
    /// <see cref="DateTimeKind.Unspecified"/>.
    /// </summary>
    private static DateTime Parse(string value)
    {
        string text = TextInput.Trim(value);
        DateTime wallClock = DateTimeOffset
            .Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal)
            .DateTime;

        return text.EndsWith('Z') || text.EndsWith('z')
            ? DateTime.SpecifyKind(wallClock, DateTimeKind.Utc)
            : wallClock;
    }

    /// <summary>Implicitly converts the value object to its underlying <see cref="DateTime"/> value.</summary>
    /// <param name="valueObject">The value object to convert.</param>
    public static implicit operator DateTime(DateTimeValueObject valueObject) => valueObject.Value;

    /// <summary>
    /// Returns the string representation of the encapsulated <see cref="DateTime"/> value in the ISO 8601 round-trip
    /// format (<c>"O"</c>), in the invariant culture: the same text whatever the culture of the thread, with the
    /// <see cref="DateTimeKind"/> written as <c>Z</c>, an offset or nothing. To format the value for display, use
    /// <c>Value.ToString(format, culture)</c>.
    /// </summary>
    /// <returns>The internal value (<see cref="Value"/>) as a culture-invariant ISO 8601 string.</returns>
    public sealed override string ToString() => Value.ToString("O", CultureInfo.InvariantCulture);
}
