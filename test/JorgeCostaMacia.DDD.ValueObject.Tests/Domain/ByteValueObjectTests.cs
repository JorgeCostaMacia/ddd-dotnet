using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace JorgeCostaMacia.DDD.ValueObject.Tests.Domain;

public sealed class ByteValueObjectTests
{
    [Fact]
    public void Ctor_WithAByteArray_HydratesTheSameInstance()
    {
        byte[] data = { 1, 2, 3 };
        Assert.Same(data, new ByteValueObject(data).Value);
    }

    [Fact]
    public void From_WithAByteArray_KeepsTheValue()
    {
        byte[] data = { 1, 2, 3 };
        Assert.Equal(data, ByteValueObject.From(data).Value);
    }

    // The validator has no rules, so Create never throws.
    [Fact]
    public void Create_WithAByteArray_KeepsTheValue()
    {
        byte[] data = { 1, 2, 3 };
        Assert.Equal(data, ByteValueObject.Create(data).Value);
    }

    [Fact]
    public void ImplicitOperator_WithAByteArray_ReturnsTheUnderlyingValue()
    {
        byte[] data = { 1, 2, 3 };
        byte[] value = ByteValueObject.Create(data);
        Assert.Equal(data, value);
    }

    // ToString is Base64, the format that Convert(string) reads, so the text goes back to the same bytes.
    [Fact]
    public void ToString_WithBytes_RoundTripsThroughConvert()
    {
        byte[] data = { 104, 105, 0, 255 };

        string text = ByteValueObject.Create(data).ToString();

        Assert.Equal("aGkA/w==", text);
        Assert.Equal(data, TestByte.Convert(text));
    }

    // Equality is by content, not by the reference of the array.
    [Fact]
    public void Equals_WithTheSameContentInAnotherArray_IsEqualWithTheSameHash()
    {
        ByteValueObject first = ByteValueObject.From(new byte[] { 1, 2, 3 });
        ByteValueObject second = ByteValueObject.From(new byte[] { 1, 2, 3 });

        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Equals_WithADifferentContent_IsNotEqual()
    {
        ByteValueObject first = ByteValueObject.From(new byte[] { 1, 2, 3 });
        ByteValueObject second = ByteValueObject.From(new byte[] { 1, 2, 4 });

        Assert.NotEqual(first, second);
        Assert.True(first != second);
    }

    // A hydrated null array is not the same value as an empty one.
    [Fact]
    public void Equals_WithANullArray_EqualsOnlyANullArray()
    {
        Assert.NotEqual(new ByteValueObject(null!), ByteValueObject.From(Array.Empty<byte>()));
        Assert.NotEqual(ByteValueObject.From(Array.Empty<byte>()), new ByteValueObject(null!));
        Assert.Equal(new ByteValueObject(null!), new ByteValueObject(null!));
    }

    // The type is part of equality, as in any record: a derived value object is never equal to its base.
    [Fact]
    public void Equals_WithTheSameContentInADerivedType_IsNotEqual()
        => Assert.NotEqual(ByteValueObject.From(new byte[] { 1 }), new TestByte(new byte[] { 1 }));

    // The protected Convert family is the toolbox for derived VOs in consuming contexts —
    // exercised through a derived test type, like a real derived VO would.
    [Fact]
    public void Convert_FromBase64String_Decodes()
        // "hi" => bytes { 104, 105 } => base64 "aGk="
        => Assert.Equal(new byte[] { 104, 105 }, TestByte.Convert("aGk="));

    [Fact]
    public void Convert_FromInvalidBase64_Throws()
        => Assert.Throws<FormatException>(() => TestByte.Convert("not-base64!"));

    public sealed record TestByte : ByteValueObject
    {
        public TestByte(byte[] value) : base(value) { }

        public static new byte[] Convert(string value) => ByteValueObject.Convert(value);
    }
    // The OrNull pair carries the field's optionality: absence in, absence out — never a second
    // policy for invalid input.
    [Fact]
    public void FromOrNull_WithNoValue_ShortCircuitsToNull()
        => Assert.Null(ByteValueObject.FromOrNull(null));

    [Fact]
    public void FromOrNull_WithAValue_MaterializesIt()
        => Assert.Equal(new byte[] { 1, 2 }, ByteValueObject.FromOrNull(new byte[] { 1, 2 })!.Value);

    [Fact]
    public void CreateOrNull_WithNoValue_ShortCircuitsWithoutValidating()
        => Assert.Null(ByteValueObject.CreateOrNull(null));

    [Fact]
    public void CreateOrNull_WithAValue_ReturnsTheValueObject()
        => Assert.Equal(new byte[] { 1, 2 }, ByteValueObject.CreateOrNull(new byte[] { 1, 2 })!.Value);

    // A null array is not a value: Create rejects it, while an empty array is valid.
    [Fact]
    public void Create_WithANullArray_ThrowsByteValueObjectValidationException()
        => Assert.Throws<ByteValueObjectValidationException>(() => ByteValueObject.Create(null!));

    [Fact]
    public void Create_WithAnEmptyArray_KeepsIt()
        => Assert.Empty(ByteValueObject.Create(Array.Empty<byte>()).Value);
}
