using FluentValidation;

namespace JorgeCostaMacia.DDD.ValueObject.Domain;

/// <summary>
/// Represents an immutable <b>Value Object</b> that encapsulates an array of bytes (<see cref="byte"/>[]).
/// </summary>
/// <remarks>
/// <para>
/// This class serves as the base for domain Value Objects that handle binary data (e.g., FileContent, Image,
/// Hash/Salt).
/// It exposes a constructor and four factories: the constructor hydrates (raw assignment for ORMs and
/// deserializers), <see cref="From(byte[])"/> converts (materializes, unvalidated) and
/// <see cref="Create(byte[])"/> fabricates validated (nothing invalid escapes it).
/// <c>FromOrNull</c> and <c>CreateOrNull</c> do the same, and give <see langword="null"/> for a null input.
/// </para>
/// <para>
/// The factories take the type's natural primitive (<see cref="byte"/>[]). The protected <c>Convert</c>
/// family carries the conversion logic from other representations (notably Base64 strings), so Value
/// Objects deriving from this one in consuming contexts can reuse and redefine it.
/// </para>
/// <para>
/// Equality is by content: two instances of the same type with the same bytes are equal and have the same hash.
/// The value object keeps the array it receives, without a copy, so neither the code that creates it nor a reader
/// of <see cref="Value"/> must modify that array.
/// </para>
/// </remarks>
public record ByteValueObject : IValueObject
{
    /// <summary>
    /// The array of bytes (<see cref="byte"/>[]) encapsulated by this Value Object. It is the array the value object
    /// received, not a copy: treat it as read-only.
    /// </summary>
    public byte[] Value { get; init; }

    /// <summary>
    /// <b>Hydration Constructor.</b> Assigns the value as-is, bypassing validation.
    /// Reserved for infrastructure (ORMs, deserializers, database mapping).
    /// </summary>
    /// <param name="value">The byte array to encapsulate.</param>
    public ByteValueObject(byte[] value)
    {
        Value = value;
    }

    /// <summary>
    /// Converts: materializes a new <see cref="ByteValueObject"/> from the natural primitive through
    /// <see cref="Convert(byte[])"/>, <b>without validating it</b>. This is the path composites use to build their
    /// parts.
    /// </summary>
    /// <param name="value">The source byte array.</param>
    /// <returns>A new, unvalidated <see cref="ByteValueObject"/> instance.</returns>
    public static ByteValueObject From(byte[] value) => new ByteValueObject(Convert(value));

    /// <summary>
    /// Converts, propagating absence: gives <see langword="null"/> when <paramref name="value"/> is
    /// <see langword="null"/>, otherwise
    /// the same result as <see cref="From(byte[])"/> — <b>without validating it</b>.
    /// </summary>
    /// <param name="value">The byte array to encapsulate, or <see langword="null"/>.</param>
    /// <returns>A new, unvalidated <see cref="ByteValueObject"/> instance, or <see langword="null"/>.</returns>
    public static ByteValueObject? FromOrNull(byte[]? value) => value is null ? null : From(value);

    /// <summary>
    /// Creates: materializes the value through <see cref="From(byte[])"/> and validates it —
    /// nothing invalid escapes this factory.
    /// </summary>
    /// <param name="value">The source byte array.</param>
    /// <returns>A new, validated <see cref="ByteValueObject"/> instance.</returns>
    /// <exception cref="ByteValueObjectValidationException">Thrown when the resulting value violates a validation
    /// rule.</exception>
    public static ByteValueObject Create(byte[] value)
    {
        ByteValueObject vo = From(value);
        vo.Validate();

        return vo;
    }

    /// <summary>
    /// Creates, propagating absence: gives <see langword="null"/> when <paramref name="value"/> is
    /// <see langword="null"/>, otherwise the
    /// same result as <see cref="Create(byte[])"/>. Absence short-circuits; a supplied value still has to be valid.
    /// </summary>
    /// <param name="value">The byte array to encapsulate, or <see langword="null"/>.</param>
    /// <returns>A new, validated <see cref="ByteValueObject"/> instance, or <see langword="null"/>.</returns>
    /// <exception cref="ByteValueObjectValidationException">Thrown when a supplied value violates a validation
    /// rule.</exception>
    public static ByteValueObject? CreateOrNull(byte[]? value)
    {
        ByteValueObject? vo = FromOrNull(value);
        vo?.Validate();

        return vo;
    }

    /// <summary>Runs this value object through its own validator, throwing when a rule fails.</summary>
    private void Validate() => ByteValueObjectValidator.Create().ValidateAndThrow(this);

    /// <summary>
    /// Converts an existing byte array (identity conversion).
    /// </summary>
    protected static byte[] Convert(byte[] value) => value;

    /// <summary>
    /// Converts a Base64 string to a byte array, trimming whitespace before conversion.
    /// </summary>
    /// <param name="value">The Base64 string to convert.</param>
    /// <returns>The resulting byte array.</returns>
    /// <exception cref="FormatException">Thrown if the string is not a valid Base64 string.</exception>
    protected static byte[] Convert(string value) => Convert(System.Convert.FromBase64String(TextInput.Trim(value)));

    /// <summary>Implicitly converts the value object to its underlying <see cref="byte"/>[] value.</summary>
    /// <remarks>
    /// Unlike the scalar value objects, this one wraps a <see cref="byte"/>[] (a binary blob), not a single scalar.
    /// The operator is kept so the raw bytes can be used directly — e.g. binary queries/comparisons against the
    /// database column. The returned reference is the <b>underlying array</b>, as with the public <c>Value</c>:
    /// treat it as read-only, do not mutate it.
    /// </remarks>
    /// <param name="valueObject">The value object to convert.</param>
    public static implicit operator byte[](ByteValueObject valueObject) => valueObject.Value;

    /// <summary>
    /// Compares by content: two byte value objects are equal when they are of the same type and their arrays hold
    /// the same bytes in the same order.
    /// </summary>
    /// <param name="other">The value object to compare with this one.</param>
    /// <returns><see langword="true"/> when both are of the same type and hold the same bytes; otherwise
    /// <see langword="false"/>.</returns>
    public virtual bool Equals(ByteValueObject? other)
        => ReferenceEquals(this, other)
            || (other is not null
                && EqualityContract == other.EqualityContract
                && (Value is null || other.Value is null
                    ? ReferenceEquals(Value, other.Value)
                    : Value.AsSpan().SequenceEqual(other.Value)));

    /// <summary>
    /// Returns a hash code computed from the type and the content of the array, so two equal instances have the
    /// same hash.
    /// </summary>
    /// <returns>The hash code of this value object.</returns>
    public override int GetHashCode()
    {
        HashCode hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddBytes(Value);

        return hash.ToHashCode();
    }

    /// <summary>
    /// Returns the byte array encoded as Base64: the format that the protected <see cref="Convert(string)"/> reads.
    /// </summary>
    /// <returns>The internal byte array (<see cref="Value"/>) as a Base64 string.</returns>
    public sealed override string ToString() => Value is null ? string.Empty : System.Convert.ToBase64String(Value);
}
