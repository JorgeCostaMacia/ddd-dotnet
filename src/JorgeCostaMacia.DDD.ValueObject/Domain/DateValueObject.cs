using System.Globalization;
using FluentValidation;

namespace JorgeCostaMacia.DDD.ValueObject.Domain;

/// <summary>
/// Represents an immutable <b>Value Object</b> that encapsulates a single <see cref="DateOnly"/> value: a calendar
/// date without a time of day.
/// </summary>
/// <remarks>
/// <para>
/// This class serves as the base for domain Value Objects based on calendar dates (e.g., BirthDate, DueDate).
/// A calendar date has no time and no time zone, so there is no UTC counterpart: use
/// <see cref="DateTimeValueObject"/> or <see cref="DateTimeUtcValueObject"/> for a point in time.
/// </para>
/// <para>
/// It exposes a constructor and four factories: the constructor hydrates (raw assignment for ORMs and
/// deserializers), <see cref="From(DateOnly)"/> converts (materializes, unvalidated) and
/// <see cref="Create(DateOnly)"/> fabricates validated (nothing invalid escapes it).
/// <c>FromOrNull</c> and <c>CreateOrNull</c> do the same, and give <see langword="null"/> for a null input.
/// </para>
/// <para>
/// The factories take the type's natural primitive (<see cref="DateOnly"/>). The protected <c>Convert</c>
/// family carries the conversion logic from other representations (a <see cref="DateTime"/>, a string), so
/// Value Objects deriving from this one in consuming contexts can reuse and redefine it.
/// </para>
/// </remarks>
public record DateValueObject : IValueObject
{
    /// <summary>
    /// The immutable <see cref="DateOnly"/> value encapsulated by this Value Object, stored as provided.
    /// </summary>
    public DateOnly Value { get; init; }

    /// <summary>
    /// <b>Hydration Constructor.</b> Assigns the value as-is, bypassing validation.
    /// Reserved for infrastructure (ORMs, deserializers, database mapping).
    /// </summary>
    /// <param name="value">The DateOnly value to encapsulate.</param>
    public DateValueObject(DateOnly value)
    {
        Value = value;
    }

    /// <summary>
    /// Converts: materializes a new <see cref="DateValueObject"/> from the natural primitive through
    /// <see cref="Convert(DateOnly)"/>, <b>without validating it</b>.
    /// This is the path composites use to build their parts.
    /// </summary>
    /// <param name="value">The source <see cref="DateOnly"/> value.</param>
    /// <returns>A new, unvalidated <see cref="DateValueObject"/> instance.</returns>
    public static DateValueObject From(DateOnly value) => new DateValueObject(Convert(value));

    /// <summary>
    /// Converts, propagating absence: gives <see langword="null"/> when <paramref name="value"/> is
    /// <see langword="null"/>, otherwise the same result as <see cref="From(DateOnly)"/> —
    /// <b>without validating it</b>.
    /// </summary>
    /// <param name="value">The DateOnly value to encapsulate, or <see langword="null"/>.</param>
    /// <returns>A new, unvalidated <see cref="DateValueObject"/> instance, or <see langword="null"/>.</returns>
    public static DateValueObject? FromOrNull(DateOnly? value) => value is null ? null : From(value.Value);

    /// <summary>
    /// Creates: materializes the value through <see cref="From(DateOnly)"/> and validates it —
    /// nothing invalid escapes this factory.
    /// </summary>
    /// <param name="value">The source <see cref="DateOnly"/> value.</param>
    /// <returns>A new, validated <see cref="DateValueObject"/> instance.</returns>
    /// <exception cref="DateValueObjectValidationException">Thrown when the resulting value violates a validation
    /// rule.</exception>
    public static DateValueObject Create(DateOnly value)
    {
        DateValueObject vo = From(value);
        vo.Validate();

        return vo;
    }

    /// <summary>
    /// Creates, propagating absence: gives <see langword="null"/> when <paramref name="value"/> is
    /// <see langword="null"/>, otherwise the same result as <see cref="Create(DateOnly)"/>. Absence short-circuits;
    /// a supplied value still has to be valid.
    /// </summary>
    /// <param name="value">The DateOnly value to encapsulate, or <see langword="null"/>.</param>
    /// <returns>A new, validated <see cref="DateValueObject"/> instance, or <see langword="null"/>.</returns>
    /// <exception cref="DateValueObjectValidationException">Thrown when a supplied value violates a validation
    /// rule.</exception>
    public static DateValueObject? CreateOrNull(DateOnly? value)
    {
        DateValueObject? vo = FromOrNull(value);
        vo?.Validate();

        return vo;
    }

    /// <summary>Runs this value object through its own validator, throwing when a rule fails.</summary>
    private void Validate() => DateValueObjectValidator.Create().ValidateAndThrow(this);

    /// <summary>
    /// Returns the <see cref="DateOnly"/> value as-is.
    /// </summary>
    protected static DateOnly Convert(DateOnly value) => value;

    /// <summary>
    /// Takes the date part of a <see cref="DateTime"/>, dropping its time of day and ignoring its
    /// <see cref="DateTimeKind"/>.
    /// </summary>
    protected static DateOnly Convert(DateTime value) => Convert(DateOnly.FromDateTime(value));

    /// <summary>
    /// Parses a string into a <see cref="DateOnly"/> with the invariant culture, trimming whitespace first.
    /// </summary>
    protected static DateOnly Convert(string value)
        => Convert(DateOnly.Parse(TextInput.Trim(value), CultureInfo.InvariantCulture));

    /// <summary>Implicitly converts the value object to its underlying <see cref="DateOnly"/> value.</summary>
    /// <param name="valueObject">The value object to convert.</param>
    public static implicit operator DateOnly(DateValueObject valueObject) => valueObject.Value;

    /// <summary>
    /// Returns the encapsulated date as an ISO 8601 calendar date (<c>yyyy-MM-dd</c>), whatever the current culture.
    /// </summary>
    /// <returns>The internal value (<see cref="Value"/>) as <c>yyyy-MM-dd</c>.</returns>
    public sealed override string ToString() => Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
