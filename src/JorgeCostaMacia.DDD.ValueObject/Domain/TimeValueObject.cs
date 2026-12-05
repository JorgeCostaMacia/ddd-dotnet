using System.Globalization;
using FluentValidation;

namespace JorgeCostaMacia.DDD.ValueObject.Domain;

/// <summary>
/// Represents an immutable <b>Value Object</b> that encapsulates a single <see cref="TimeOnly"/> value: a time of day
/// without a date.
/// </summary>
/// <remarks>
/// <para>
/// This class serves as the base for domain Value Objects based on times of day (e.g., OpeningTime, ShiftStart).
/// It is a local wall-clock time, the pair of <see cref="DateValueObject"/>: the time zone, when the domain needs one,
/// is another field. There is no UTC counterpart, because converting a time of day to UTC needs a date (a zone's
/// offset changes with daylight saving time): use <see cref="DateTimeUtcValueObject"/> for a point in time.
/// </para>
/// <para>
/// It exposes a constructor and four factories: the constructor hydrates (raw assignment for ORMs and
/// deserializers), <see cref="From(TimeOnly)"/> converts (materializes, unvalidated) and
/// <see cref="Create(TimeOnly)"/> fabricates validated (nothing invalid escapes it).
/// <c>FromOrNull</c> and <c>CreateOrNull</c> do the same, and give <see langword="null"/> for a null input.
/// </para>
/// <para>
/// The factories take the type's natural primitive (<see cref="TimeOnly"/>). The protected <c>Convert</c>
/// family carries the conversion logic from other representations (a <see cref="DateTime"/>, a
/// <see cref="TimeSpan"/>, a string), so
/// Value Objects deriving from this one in consuming contexts can reuse and redefine it.
/// </para>
/// </remarks>
public record TimeValueObject : IValueObject
{
    /// <summary>
    /// The immutable <see cref="TimeOnly"/> value encapsulated by this Value Object, stored as provided.
    /// </summary>
    public TimeOnly Value { get; init; }

    /// <summary>
    /// <b>Hydration Constructor.</b> Assigns the value as-is, bypassing validation.
    /// Reserved for infrastructure (ORMs, deserializers, database mapping).
    /// </summary>
    /// <param name="value">The TimeOnly value to encapsulate.</param>
    public TimeValueObject(TimeOnly value)
    {
        Value = value;
    }

    /// <summary>
    /// Converts: materializes a new <see cref="TimeValueObject"/> from the natural primitive through
    /// <see cref="Convert(TimeOnly)"/>, <b>without validating it</b>.
    /// This is the path composites use to build their parts.
    /// </summary>
    /// <param name="value">The source <see cref="TimeOnly"/> value.</param>
    /// <returns>A new, unvalidated <see cref="TimeValueObject"/> instance.</returns>
    public static TimeValueObject From(TimeOnly value) => new TimeValueObject(Convert(value));

    /// <summary>
    /// Converts, propagating absence: gives <see langword="null"/> when <paramref name="value"/> is
    /// <see langword="null"/>, otherwise the same result as <see cref="From(TimeOnly)"/> —
    /// <b>without validating it</b>.
    /// </summary>
    /// <param name="value">The TimeOnly value to encapsulate, or <see langword="null"/>.</param>
    /// <returns>A new, unvalidated <see cref="TimeValueObject"/> instance, or <see langword="null"/>.</returns>
    public static TimeValueObject? FromOrNull(TimeOnly? value) => value is null ? null : From(value.Value);

    /// <summary>
    /// Creates: materializes the value through <see cref="From(TimeOnly)"/> and validates it —
    /// nothing invalid escapes this factory.
    /// </summary>
    /// <param name="value">The source <see cref="TimeOnly"/> value.</param>
    /// <returns>A new, validated <see cref="TimeValueObject"/> instance.</returns>
    /// <exception cref="TimeValueObjectValidationException">Thrown when the resulting value violates a validation
    /// rule.</exception>
    public static TimeValueObject Create(TimeOnly value)
    {
        TimeValueObject vo = From(value);
        vo.Validate();

        return vo;
    }

    /// <summary>
    /// Creates, propagating absence: gives <see langword="null"/> when <paramref name="value"/> is
    /// <see langword="null"/>, otherwise the same result as <see cref="Create(TimeOnly)"/>. Absence short-circuits;
    /// a supplied value still has to be valid.
    /// </summary>
    /// <param name="value">The TimeOnly value to encapsulate, or <see langword="null"/>.</param>
    /// <returns>A new, validated <see cref="TimeValueObject"/> instance, or <see langword="null"/>.</returns>
    /// <exception cref="TimeValueObjectValidationException">Thrown when a supplied value violates a validation
    /// rule.</exception>
    public static TimeValueObject? CreateOrNull(TimeOnly? value)
    {
        TimeValueObject? vo = FromOrNull(value);
        vo?.Validate();

        return vo;
    }

    /// <summary>Runs this value object through its own validator, throwing when a rule fails.</summary>
    private void Validate() => TimeValueObjectValidator.Create().ValidateAndThrow(this);

    /// <summary>
    /// Returns the <see cref="TimeOnly"/> value as-is.
    /// </summary>
    protected static TimeOnly Convert(TimeOnly value) => value;

    /// <summary>
    /// Takes the time of day of a <see cref="DateTime"/>, dropping its date and ignoring its
    /// <see cref="DateTimeKind"/>.
    /// </summary>
    protected static TimeOnly Convert(DateTime value) => Convert(TimeOnly.FromDateTime(value));

    /// <summary>
    /// Takes a <see cref="TimeSpan"/> as the time elapsed since midnight. Throws
    /// <see cref="ArgumentOutOfRangeException"/> when it is negative or one day or longer, as
    /// <see cref="TimeOnly.FromTimeSpan(TimeSpan)"/> does, instead of wrapping around midnight.
    /// </summary>
    protected static TimeOnly Convert(TimeSpan value) => Convert(TimeOnly.FromTimeSpan(value));

    /// <summary>
    /// Parses a string into a <see cref="TimeOnly"/> with the invariant culture, trimming whitespace first.
    /// </summary>
    protected static TimeOnly Convert(string value)
        => Convert(TimeOnly.Parse(TextInput.Trim(value), CultureInfo.InvariantCulture));

    /// <summary>Implicitly converts the value object to its underlying <see cref="TimeOnly"/> value.</summary>
    /// <param name="valueObject">The value object to convert.</param>
    public static implicit operator TimeOnly(TimeValueObject valueObject) => valueObject.Value;

    /// <summary>
    /// Returns the encapsulated time as an ISO 8601 time (<c>HH:mm:ss</c>, then the fraction of a second only when it
    /// is not zero, without trailing zeros), whatever the current culture.
    /// </summary>
    /// <returns>The internal value (<see cref="Value"/>) as <c>HH:mm:ss.FFFFFFF</c>.</returns>
    public sealed override string ToString() => Value.ToString("HH:mm:ss.FFFFFFF", CultureInfo.InvariantCulture);
}
