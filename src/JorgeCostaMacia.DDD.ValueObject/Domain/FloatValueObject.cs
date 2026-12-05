using System.Globalization;
using FluentValidation;

namespace JorgeCostaMacia.DDD.ValueObject.Domain;

/// <summary>
/// Represents an immutable <b>Value Object</b> that encapsulates a single <see cref="float"/> (single-precision
/// floating-point) value.
/// </summary>
/// <remarks>
/// <para>
/// This class serves as the base for domain Value Objects based on numeric values that require floating-point
/// arithmetic (e.g., coordinates, physical measurements).
/// It exposes a constructor and four factories: the constructor hydrates (raw assignment for ORMs and
/// deserializers), <see cref="From(float)"/> converts (materializes, unvalidated) and
/// <see cref="Create(float)"/> fabricates validated (nothing invalid escapes it).
/// <c>FromOrNull</c> and <c>CreateOrNull</c> do the same, and give <see langword="null"/> for a null input.
/// </para>
/// <para>
/// The factories take the type's natural primitive (<see cref="float"/>). The protected <c>Convert</c>
/// family carries the conversion logic from other primitive types, so Value Objects deriving from this one
/// in consuming contexts can reuse and redefine it.
/// </para>
/// </remarks>
public record FloatValueObject : IValueObject
{
    /// <summary>
    /// The immutable <see cref="float"/> value encapsulated by this Value Object.
    /// </summary>
    public float Value { get; init; }

    /// <summary>
    /// <b>Hydration Constructor.</b> Assigns the value as-is, bypassing validation.
    /// Reserved for infrastructure (ORMs, deserializers, database mapping).
    /// </summary>
    /// <param name="value">The float value to encapsulate.</param>
    public FloatValueObject(float value)
    {
        Value = value;
    }

    /// <summary>
    /// Converts: materializes a new <see cref="FloatValueObject"/> from the natural primitive through
    /// <see cref="Convert(float)"/>, <b>without validating it</b>. This is the path composites use to build their
    /// parts.
    /// </summary>
    /// <param name="value">The source float value.</param>
    /// <returns>A new, unvalidated <see cref="FloatValueObject"/> instance.</returns>
    public static FloatValueObject From(float value) => new FloatValueObject(Convert(value));

    /// <summary>
    /// Converts, propagating absence: gives <see langword="null"/> when <paramref name="value"/> is
    /// <see langword="null"/>, otherwise
    /// the same result as <see cref="From(float)"/> — <b>without validating it</b>.
    /// </summary>
    /// <param name="value">The float value to encapsulate, or <see langword="null"/>.</param>
    /// <returns>A new, unvalidated <see cref="FloatValueObject"/> instance, or <see langword="null"/>.</returns>
    public static FloatValueObject? FromOrNull(float? value) => value is null ? null : From(value.Value);

    /// <summary>
    /// Creates: materializes the value through <see cref="From(float)"/> and validates it —
    /// nothing invalid escapes this factory.
    /// </summary>
    /// <param name="value">The source float value.</param>
    /// <returns>A new, validated <see cref="FloatValueObject"/> instance.</returns>
    /// <exception cref="FloatValueObjectValidationException">Thrown when the resulting value violates a validation
    /// rule.</exception>
    public static FloatValueObject Create(float value)
    {
        FloatValueObject vo = From(value);
        vo.Validate();

        return vo;
    }

    /// <summary>
    /// Creates, propagating absence: gives <see langword="null"/> when <paramref name="value"/> is
    /// <see langword="null"/>, otherwise the
    /// same result as <see cref="Create(float)"/>. Absence short-circuits; a supplied value still has to be valid.
    /// </summary>
    /// <param name="value">The float value to encapsulate, or <see langword="null"/>.</param>
    /// <returns>A new, validated <see cref="FloatValueObject"/> instance, or <see langword="null"/>.</returns>
    /// <exception cref="FloatValueObjectValidationException">Thrown when a supplied value violates a validation
    /// rule.</exception>
    public static FloatValueObject? CreateOrNull(float? value)
    {
        FloatValueObject? vo = FromOrNull(value);
        vo?.Validate();

        return vo;
    }

    /// <summary>Runs this value object through its own validator, throwing when a rule fails.</summary>
    private void Validate() => FloatValueObjectValidator.Create().ValidateAndThrow(this);

    /// <summary>
    /// Converts a float value (identity conversion).
    /// </summary>
    protected static float Convert(float value) => value;

    /// <summary>
    /// Parses a string into a float value, trimming whitespace first. A comma is rejected rather than read as a
    /// thousands separator: .NET would drop it wherever it sits, so <c>"12,50"</c> would come out as 1250.
    /// Throws <see cref="OverflowException"/> when the result is an infinity: an infinite text, or a number out of the
    /// <see cref="float"/> range would otherwise come out as one.
    /// </summary>
    protected static float Convert(string value)
    {
        float result = float.Parse(TextInput.Trim(value), NumberStyles.Float, CultureInfo.InvariantCulture);

        return float.IsInfinity(result)
            ? throw new OverflowException($"{value} is out of the float range")
            : Convert(result);
    }

    /// <summary>
    /// Converts an integer to a float value.
    /// </summary>
    protected static float Convert(int value) => Convert((float)value);

    /// <summary>
    /// Converts a decimal to the nearest float value, through its invariant text: the cast rounds differently on
    /// .NET 10 and .NET 11, and the text gives the nearest value on both. A float keeps about 7 significant digits,
    /// so the conversion can lose precision.
    /// </summary>
    protected static float Convert(decimal value)
        => Convert(float.Parse(
            value.ToString(CultureInfo.InvariantCulture),
            NumberStyles.Float,
            CultureInfo.InvariantCulture));

    /// <summary>
    /// Converts a boolean to a float value (true = 1, false = 0).
    /// </summary>
    protected static float Convert(bool value) => Convert(value ? 1 : 0);

    /// <summary>
    /// Converts a long to a float value.
    /// </summary>
    protected static float Convert(long value) => Convert((float)value);

    /// <summary>
    /// Converts a double to a float value (may lose precision). Throws <see cref="OverflowException"/> when a finite
    /// value is out of the <see cref="float"/> range, which the cast would turn into an infinity.
    /// </summary>
    protected static float Convert(double value)
        => float.IsInfinity((float)value) && !double.IsInfinity(value)
            ? throw new OverflowException($"{value} is out of the float range")
            : Convert((float)value);

    /// <summary>Implicitly converts the value object to its underlying <see cref="float"/> value.</summary>
    /// <param name="valueObject">The value object to convert.</param>
    public static implicit operator float(FloatValueObject valueObject) => valueObject.Value;

    /// <summary>
    /// Returns the string representation of the encapsulated float value, in the invariant culture: the same text
    /// whatever the culture of the thread. To format the value for display, use
    /// <c>Value.ToString(format, culture)</c>.
    /// </summary>
    /// <returns>The internal value (<see cref="Value"/>) as a culture-invariant string.</returns>
    public sealed override string ToString() => Value.ToString(CultureInfo.InvariantCulture);
}
