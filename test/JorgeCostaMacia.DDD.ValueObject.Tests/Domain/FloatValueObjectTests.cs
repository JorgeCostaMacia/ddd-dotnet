using System.Globalization;
using FluentValidation.Results;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace JorgeCostaMacia.DDD.ValueObject.Tests.Domain;

public sealed class FloatValueObjectTests
{
    [Fact]
    public void Ctor_WithAFloat_HydratesTheRawValue()
        => Assert.Equal(2.5f, new FloatValueObject(2.5f).Value);

    [Fact]
    public void From_WithAFloat_KeepsTheValue()
        => Assert.Equal(2.5f, FloatValueObject.From(2.5f).Value);

    // The only rule is a finite value, so a finite float passes.
    [Fact]
    public void Create_WithAFloat_KeepsTheValue()
        => Assert.Equal(2.5f, FloatValueObject.Create(2.5f).Value);

    [Fact]
    public void ImplicitOperator_WithAFloat_ReturnsTheUnderlyingValue()
    {
        float value = FloatValueObject.Create(2.5f);
        Assert.Equal(2.5f, value);
    }

    // The protected Convert family is the toolbox for derived VOs in consuming contexts —
    // exercised through a derived test type, like a real derived VO would.
    [Fact]
    public void Convert_FromADotDecimalString_ParsesItWithTheInvariantCulture()
        => Assert.Equal(3.5f, TestFloat.Convert("3.5"));

    // A comma is not read as a thousands separator: .NET would drop it wherever it sits, so a decimal comma
    // ("12,50") or a misplaced one ("1,2,3") would silently come out as 1250 or 123.
    [Theory]
    [InlineData("1,5")]
    [InlineData("12,50")]
    [InlineData("1,000.5")]
    public void Convert_FromStringWithAComma_Throws(string value)
        => Assert.Throws<FormatException>(() => TestFloat.Convert(value));

    [Fact]
    public void Convert_FromString_ReadsAnExponent()
        => Assert.Equal(1000f, TestFloat.Convert("1e3"));

    // A number out of the float range would come out as an infinity: it throws instead.
    [Theory]
    [InlineData("1e39")]
    [InlineData("-1e39")]
    [InlineData("Infinity")]
    [InlineData("-Infinity")]
    public void Convert_FromAnOutOfRangeString_Throws(string value)
        => Assert.Throws<OverflowException>(() => TestFloat.Convert(value));

    [Theory]
    [InlineData(1e39)]
    [InlineData(-1e39)]
    [InlineData(double.MaxValue)]
    public void Convert_FromAnOutOfRangeDouble_Throws(double value)
        => Assert.Throws<OverflowException>(() => TestFloat.Convert(value));

    // An infinity was already one: the cast does not create it, so it goes on to the validator.
    [Fact]
    public void Convert_FromAnInfiniteDouble_KeepsTheInfinity()
        => Assert.Equal(float.PositiveInfinity, TestFloat.Convert(double.PositiveInfinity));

    [Fact]
    public void Convert_FromOtherNumericTypesAndBool_ReturnsTheEquivalentValue()
    {
        // Regression: int/long funnel through (float) -> root Convert(float); must not self-recurse.
        Assert.Equal(5f, TestFloat.Convert(5));
        Assert.Equal(5f, TestFloat.Convert(5L));
        Assert.Equal(2f, TestFloat.Convert(2m));
        Assert.Equal(2.5f, TestFloat.Convert(2.5d));
        Assert.Equal(1f, TestFloat.Convert(true));
        Assert.Equal(0f, TestFloat.Convert(false));
    }

    // The cast from decimal rounds differently on .NET 10 (5.6181684E+26) and .NET 11; the text gives the nearest
    // float on both.
    [Fact]
    public void Convert_FromADecimal_GivesTheNearestFloatOnEveryTarget()
        => Assert.Equal(5.6181688E+26f, TestFloat.Convert(561816859860741381881136781.7m));

    public sealed record TestFloat : FloatValueObject
    {
        public TestFloat(float value) : base(value) { }

        public static new float Convert(string value) => FloatValueObject.Convert(value);

        public static new float Convert(int value) => FloatValueObject.Convert(value);

        public static new float Convert(decimal value) => FloatValueObject.Convert(value);

        public static new float Convert(bool value) => FloatValueObject.Convert(value);

        public static new float Convert(long value) => FloatValueObject.Convert(value);

        public static new float Convert(double value) => FloatValueObject.Convert(value);
    }
    // The OrNull pair carries the field's optionality: absence in, absence out — never a second
    // policy for invalid input.
    [Fact]
    public void FromOrNull_WithNoValue_ShortCircuitsToNull()
        => Assert.Null(FloatValueObject.FromOrNull(null));

    [Fact]
    public void FromOrNull_WithAValue_MaterializesIt()
        => Assert.Equal(1.5f, FloatValueObject.FromOrNull(1.5f)!.Value);

    [Fact]
    public void CreateOrNull_WithNoValue_ShortCircuitsWithoutValidating()
        => Assert.Null(FloatValueObject.CreateOrNull(null));

    [Fact]
    public void CreateOrNull_WithAValue_ReturnsTheValueObject()
        => Assert.Equal(1.5f, FloatValueObject.CreateOrNull(1.5f)!.Value);

    // Absence short-circuits, invalidity does not: a supplied value still goes through the rules.
    [Fact]
    public void CreateOrNull_WithAnInvalidValue_StillThrows()
        => Assert.Throws<FloatValueObjectValidationException>(() => FloatValueObject.CreateOrNull(float.NaN));
    // ToString is culture-invariant: es-ES would write a decimal comma, and sv-SE a Unicode minus sign
    // (U+2212) before a negative number.
    [Fact]
    public void ToString_InAnyCulture_ShowsTheInvariantValue()
    {
        CultureInfo culture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("es-ES");
            Assert.Equal("1234.5", FloatValueObject.From(1234.5f).ToString());

            CultureInfo.CurrentCulture = new CultureInfo("sv-SE");
            Assert.Equal("-1234.5", FloatValueObject.From(-1234.5f).ToString());
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    // NaN and the infinities are values of the type but no number: the validator rejects them.
    [Theory]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    [InlineData(float.NegativeInfinity)]
    public void Create_WithANonFiniteValue_ThrowsTheFiniteFailure(float value)
    {
        FloatValueObjectValidationException exception =
            Assert.Throws<FloatValueObjectValidationException>(() => FloatValueObject.Create(value));

        ValidationFailure failure = Assert.Single(exception.Validations);
        Assert.Equal("FiniteValidator", failure.ErrorCode);
        Assert.Equal("Value must be a finite number", failure.ErrorMessage);
    }

    [Fact]
    public void From_WithNaN_DoesNotValidate()
        => Assert.True(float.IsNaN(FloatValueObject.From(float.NaN).Value));
}
