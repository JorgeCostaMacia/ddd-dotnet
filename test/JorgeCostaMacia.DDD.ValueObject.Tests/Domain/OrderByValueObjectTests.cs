using System.Globalization;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace JorgeCostaMacia.DDD.ValueObject.Tests.Domain;

public sealed class OrderByValueObjectTests
{
    [Fact]
    public void Ctor_WithAPaddedLowercaseName_HydratesItWithoutNormalizing()
        => Assert.Equal("  name  ", new OrderByValueObject("  name  ").Value);

    [Fact]
    public void From_WithAPaddedLowercaseName_TrimsAndUppercases()
        => Assert.Equal("NAME", OrderByValueObject.From("  name  ").Value);

    [Fact]
    public void From_OnInvalid_DoesNotThrow()
        => Assert.Equal("", OrderByValueObject.From("").Value);

    [Fact]
    public void Create_WithAPaddedLowercaseName_TrimsAndUppercases()
        => Assert.Equal("NAME", OrderByValueObject.Create("  name  ").Value);

    [Fact]
    public void Create_OnInvalid_ThrowsOrderByValueObjectValidationException()
        => Assert.Throws<OrderByValueObjectValidationException>(() => OrderByValueObject.Create(""));
    // Upper-casing ignores the process culture: under tr-TR, ToUpper turns an "i" into a dotted "İ".
    [Fact]
    public void From_UnderTheTurkishCulture_UppercasesInvariantly()
    {
        CultureInfo culture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

        try
        {
            Assert.Equal("ID", OrderByValueObject.From("id").Value);
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    // The OrNull pair carries the field's optionality: absence in, absence out — never a second
    // policy for invalid input.
    [Fact]
    public void FromOrNull_WithNoValue_ShortCircuitsToNull()
        => Assert.Null(OrderByValueObject.FromOrNull(null));

    [Fact]
    public void FromOrNull_WithAValue_MaterializesIt()
        => Assert.Equal("NAME", OrderByValueObject.FromOrNull("  name  ")!.Value);

    [Fact]
    public void CreateOrNull_WithNoValue_ShortCircuitsWithoutValidating()
        => Assert.Null(OrderByValueObject.CreateOrNull(null));

    [Fact]
    public void CreateOrNull_WithAValue_ReturnsTheValueObject()
        => Assert.Equal("NAME", OrderByValueObject.CreateOrNull("  name  ")!.Value);

    // Absence short-circuits, invalidity does not: a supplied value still goes through the rules.
    [Fact]
    public void CreateOrNull_WithAnInvalidValue_StillThrows()
        => Assert.Throws<OrderByValueObjectValidationException>(() => OrderByValueObject.CreateOrNull(""));
    // A record generates a ToString() that prints the type and its properties; the override replaces
    // it with the bare value, which is what a log line or an interpolated string should show.
    // Convert upper-cases: these are SQL fragments
    [Fact]
    public void ToString_WithALowercaseName_ShowsTheBareUppercasedValue()
        => Assert.Equal("NAME", OrderByValueObject.From("name").ToString());
}
