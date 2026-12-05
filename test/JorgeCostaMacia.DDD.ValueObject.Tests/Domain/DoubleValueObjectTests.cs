using System.Globalization;
using FluentValidation.Results;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace JorgeCostaMacia.DDD.ValueObject.Tests.Domain;

public sealed class DoubleValueObjectTests
{
    [Fact]
    public void Ctor_WithADouble_HydratesTheRawValue()
        => Assert.Equal(2.5d, new DoubleValueObject(2.5d).Value);

    [Fact]
    public void From_WithADouble_KeepsTheValue()
        => Assert.Equal(2.5d, DoubleValueObject.From(2.5d).Value);

    // The only rule is a finite value, so a finite double passes.
    [Fact]
    public void Create_WithADouble_KeepsTheValue()
        => Assert.Equal(2.5d, DoubleValueObject.Create(2.5d).Value);

    [Fact]
    public void ImplicitOperator_WithADouble_ReturnsTheUnderlyingValue()
    {
        double value = DoubleValueObject.Create(2.5d);
        Assert.Equal(2.5d, value);
    }

    // The protected Convert family is the toolbox for derived VOs in consuming contexts —
    // exercised through a derived test type, like a real derived VO would.
    [Fact]
    public void Convert_FromADotDecimalString_ParsesItWithTheInvariantCulture()
        => Assert.Equal(3.5d, TestDouble.Convert("3.5"));

    // A comma is not read as a thousands separator: .NET would drop it wherever it sits, so a decimal comma
    // ("12,50") or a misplaced one ("1,2,3") would silently come out as 1250 or 123.
    [Theory]
    [InlineData("1,5")]
    [InlineData("12,50")]
    [InlineData("1,000.5")]
    public void Convert_FromStringWithAComma_Throws(string value)
        => Assert.Throws<FormatException>(() => TestDouble.Convert(value));

    [Fact]
    public void Convert_FromString_ReadsAnExponent()
        => Assert.Equal(1000d, TestDouble.Convert("1e3"));

    // A number out of the double range would parse as an infinity: it throws instead.
    [Theory]
    [InlineData("1e309")]
    [InlineData("-1e309")]
    [InlineData("Infinity")]
    [InlineData("-Infinity")]
    public void Convert_FromAnOutOfRangeString_Throws(string value)
        => Assert.Throws<OverflowException>(() => TestDouble.Convert(value));

    [Fact]
    public void Convert_FromOtherNumericTypesAndBool_ReturnsTheEquivalentValue()
    {
        // Regression: int/long funnel through (double) -> root Convert(double); must not self-recurse.
        Assert.Equal(5d, TestDouble.Convert(5));
        Assert.Equal(5d, TestDouble.Convert(5L));
        Assert.Equal(2d, TestDouble.Convert(2m));
        Assert.Equal(2.5d, TestDouble.Convert(2.5f));
        Assert.Equal(1d, TestDouble.Convert(true));
        Assert.Equal(0d, TestDouble.Convert(false));
    }

    // The cast from decimal rounds differently on .NET 10 (0.33333333333333337) and .NET 11; the text gives the
    // nearest double on both.
    [Fact]
    public void Convert_FromADecimal_GivesTheNearestDoubleOnEveryTarget()
        => Assert.Equal(0.3333333333333333d, TestDouble.Convert(0.3333333333333333333333333333m));

    public sealed record TestDouble : DoubleValueObject
    {
        public TestDouble(double value) : base(value) { }

        public static new double Convert(string value) => DoubleValueObject.Convert(value);

        public static new double Convert(int value) => DoubleValueObject.Convert(value);

        public static new double Convert(long value) => DoubleValueObject.Convert(value);

        public static new double Convert(float value) => DoubleValueObject.Convert(value);

        public static new double Convert(decimal value) => DoubleValueObject.Convert(value);

        public static new double Convert(bool value) => DoubleValueObject.Convert(value);
    }
    // The OrNull pair carries the field's optionality: absence in, absence out — never a second
    // policy for invalid input.
    [Fact]
    public void FromOrNull_WithNoValue_ShortCircuitsToNull()
        => Assert.Null(DoubleValueObject.FromOrNull(null));

    [Fact]
    public void FromOrNull_WithAValue_MaterializesIt()
        => Assert.Equal(1.5d, DoubleValueObject.FromOrNull(1.5d)!.Value);

    [Fact]
    public void CreateOrNull_WithNoValue_ShortCircuitsWithoutValidating()
        => Assert.Null(DoubleValueObject.CreateOrNull(null));

    [Fact]
    public void CreateOrNull_WithAValue_ReturnsTheValueObject()
        => Assert.Equal(1.5d, DoubleValueObject.CreateOrNull(1.5d)!.Value);

    // Absence short-circuits, invalidity does not: a supplied value still goes through the rules.
    [Fact]
    public void CreateOrNull_WithAnInvalidValue_StillThrows()
        => Assert.Throws<DoubleValueObjectValidationException>(() => DoubleValueObject.CreateOrNull(double.NaN));
    // ToString is culture-invariant: es-ES would write a decimal comma, and sv-SE a Unicode minus sign
    // (U+2212) before a negative number.
    [Fact]
    public void ToString_InAnyCulture_ShowsTheInvariantValue()
    {
        CultureInfo culture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("es-ES");
            Assert.Equal("1234.5", DoubleValueObject.From(1234.5d).ToString());

            CultureInfo.CurrentCulture = new CultureInfo("sv-SE");
            Assert.Equal("-1234.5", DoubleValueObject.From(-1234.5d).ToString());
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    // NaN and the infinities are values of the type but no number: the validator rejects them.
    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Create_WithANonFiniteValue_ThrowsTheFiniteFailure(double value)
    {
        DoubleValueObjectValidationException exception =
            Assert.Throws<DoubleValueObjectValidationException>(() => DoubleValueObject.Create(value));

        ValidationFailure failure = Assert.Single(exception.Validations);
        Assert.Equal("FiniteValidator", failure.ErrorCode);
        Assert.Equal("Value must be a finite number", failure.ErrorMessage);
    }

    [Fact]
    public void From_WithNaN_DoesNotValidate()
        => Assert.True(double.IsNaN(DoubleValueObject.From(double.NaN).Value));
}
