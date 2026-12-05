using System.Globalization;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace JorgeCostaMacia.DDD.ValueObject.Tests.Domain;

public sealed class DecimalValueObjectTests
{
    [Fact]
    public void Ctor_WithADecimal_HydratesTheRawValue()
        => Assert.Equal(1.5m, new DecimalValueObject(1.5m).Value);

    [Fact]
    public void From_WithADecimal_KeepsTheValue()
        => Assert.Equal(1.5m, DecimalValueObject.From(1.5m).Value);

    // The validator has no rules, so Create never throws.
    [Fact]
    public void Create_WithADecimal_KeepsTheValue()
        => Assert.Equal(1.5m, DecimalValueObject.Create(1.5m).Value);

    [Fact]
    public void ImplicitOperator_WithADecimal_ReturnsTheUnderlyingValue()
    {
        decimal value = DecimalValueObject.Create(1.5m);
        Assert.Equal(1.5m, value);
    }

    // The protected Convert family is the toolbox for derived VOs in consuming contexts —
    // exercised through a derived test type, like a real derived VO would.
    [Fact]
    public void Convert_FromADotDecimalString_ParsesItWithTheInvariantCulture()
        => Assert.Equal(100.5m, TestDecimal.Convert("100.5"));

    // A comma is not read as a thousands separator: .NET would drop it wherever it sits, so a decimal comma
    // ("12,50") or a misplaced one ("1,2,3") would silently come out as 1250 or 123.
    [Theory]
    [InlineData("1,5")]
    [InlineData("12,50")]
    [InlineData("1,000.5")]
    public void Convert_FromStringWithAComma_Throws(string value)
        => Assert.Throws<FormatException>(() => TestDecimal.Convert(value));

    [Fact]
    public void Convert_FromString_ReadsAnExponent()
        => Assert.Equal(1000m, TestDecimal.Convert("1e3"));

    // A double or a float gives the number as it is written, the same on net10.0 and net11.0: never the 15-digit
    // rounding of .NET 10 nor the exact binary value of .NET 11.
    [Theory]
    [InlineData(0.1, "0.1")]
    [InlineData(0.12301235123, "0.12301235123")]
    [InlineData(1234.5678901234567, "1234.5678901234567")]
    [InlineData(100.05, "100.05")]
    [InlineData(1e-8, "0.00000001")]
    [InlineData(1e20, "100000000000000000000")]
    public void Convert_FromADouble_GivesTheNumberAsItIsWritten(double value, string expected)
        => Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), TestDecimal.Convert(value));

    [Theory]
    [InlineData(0.1f, "0.1")]
    [InlineData(123456792f, "123456790")]
    [InlineData(0.00012301f, "0.00012301")]
    public void Convert_FromAFloat_GivesTheNumberAsItIsWritten(float value, string expected)
        => Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), TestDecimal.Convert(value));

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(1e30)]
    public void Convert_FromADoubleThatIsNotADecimal_Throws(double value)
        => Assert.Throws<OverflowException>(() => TestDecimal.Convert(value));

    [Theory]
    [InlineData(float.NaN)]
    [InlineData(float.NegativeInfinity)]
    [InlineData(1e30f)]
    public void Convert_FromAFloatThatIsNotADecimal_Throws(float value)
        => Assert.Throws<OverflowException>(() => TestDecimal.Convert(value));

    [Fact]
    public void Convert_FromOtherNumericTypesAndBool_ReturnsTheEquivalentValue()
    {
        // Regression: int/long funnel through (decimal) -> root Convert(decimal); must not self-recurse.
        Assert.Equal(5m, TestDecimal.Convert(5));
        Assert.Equal(5m, TestDecimal.Convert(5L));
        Assert.Equal(2.5m, TestDecimal.Convert(2.5f));
        Assert.Equal(2.5m, TestDecimal.Convert(2.5d));
        Assert.Equal(1m, TestDecimal.Convert(true));
        Assert.Equal(0m, TestDecimal.Convert(false));
    }

    public sealed record TestDecimal : DecimalValueObject
    {
        public TestDecimal(decimal value) : base(value) { }

        public static new decimal Convert(string value) => DecimalValueObject.Convert(value);

        public static new decimal Convert(int value) => DecimalValueObject.Convert(value);

        public static new decimal Convert(float value) => DecimalValueObject.Convert(value);

        public static new decimal Convert(bool value) => DecimalValueObject.Convert(value);

        public static new decimal Convert(long value) => DecimalValueObject.Convert(value);

        public static new decimal Convert(double value) => DecimalValueObject.Convert(value);
    }
    // The OrNull pair carries the field's optionality: absence in, absence out — never a second
    // policy for invalid input.
    [Fact]
    public void FromOrNull_WithNoValue_ShortCircuitsToNull()
        => Assert.Null(DecimalValueObject.FromOrNull(null));

    [Fact]
    public void FromOrNull_WithAValue_MaterializesIt()
        => Assert.Equal(1.5m, DecimalValueObject.FromOrNull(1.5m)!.Value);

    [Fact]
    public void CreateOrNull_WithNoValue_ShortCircuitsWithoutValidating()
        => Assert.Null(DecimalValueObject.CreateOrNull(null));

    [Fact]
    public void CreateOrNull_WithAValue_ReturnsTheValueObject()
        => Assert.Equal(1.5m, DecimalValueObject.CreateOrNull(1.5m)!.Value);
    // ToString is culture-invariant: es-ES would write a decimal comma, and sv-SE a Unicode minus sign
    // (U+2212) before a negative number.
    [Fact]
    public void ToString_InAnyCulture_ShowsTheInvariantValue()
    {
        CultureInfo culture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("es-ES");
            Assert.Equal("1234.5", DecimalValueObject.From(1234.5m).ToString());

            CultureInfo.CurrentCulture = new CultureInfo("sv-SE");
            Assert.Equal("-1234.5", DecimalValueObject.From(-1234.5m).ToString());
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }
}
