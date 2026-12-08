using System.Globalization;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace JorgeCostaMacia.DDD.ValueObject.Tests.Domain;

public sealed class DateValueObjectTests
{
    [Fact]
    public void Create_WithACalendarDate_KeepsIt()
        => Assert.Equal(new DateOnly(2026, 3, 15), DateValueObject.Create(new DateOnly(2026, 3, 15)).Value);

    // The base carries no range: the zeros other systems write and the open-end sentinel are values of the type.
    [Theory]
    [InlineData(1, 1, 1)]
    [InlineData(1900, 1, 1)]
    [InlineData(9999, 12, 31)]
    public void Create_WithADateThatAPolicyWouldReject_KeepsIt(
        int year,
        int month,
        int day
    )
        => Assert.Equal(new DateOnly(year, month, day), DateValueObject.Create(new DateOnly(year, month, day)).Value);

    [Fact]
    public void From_OnDefault_KeepsIt()
        => Assert.Equal(default, DateValueObject.From(default).Value);

    // The OrNull pair carries the field's optionality: absence in, absence out — never a second
    // policy for invalid input.
    [Fact]
    public void FromOrNull_WithNoValue_ShortCircuitsToNull()
        => Assert.Null(DateValueObject.FromOrNull(null));

    [Fact]
    public void FromOrNull_WithAValue_MaterializesIt()
        => Assert.Equal(new DateOnly(2026, 3, 15), DateValueObject.FromOrNull(new DateOnly(2026, 3, 15))!.Value);

    [Fact]
    public void CreateOrNull_WithNoValue_ShortCircuitsWithoutValidating()
        => Assert.Null(DateValueObject.CreateOrNull(null));

    [Fact]
    public void CreateOrNull_WithAValue_ReturnsTheValueObject()
        => Assert.Equal(new DateOnly(2026, 3, 15), DateValueObject.CreateOrNull(new DateOnly(2026, 3, 15))?.Value);

    [Fact]
    public void Equals_WithTheSameDate_IsEqual()
        => Assert.Equal(
            DateValueObject.Create(new DateOnly(2026, 3, 15)),
            DateValueObject.Create(new DateOnly(2026, 3, 15)));

    [Fact]
    public void ToString_UnderADayFirstCulture_PrintsTheIsoDate()
    {
        CultureInfo previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("es-ES");
        try
        {
            Assert.Equal("2026-03-15", DateValueObject.Create(new DateOnly(2026, 3, 15)).ToString());
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public void ImplicitOperator_ToDateOnly_ReturnsTheValue()
    {
        DateOnly value = DateValueObject.Create(new DateOnly(2026, 3, 15));

        Assert.Equal(new DateOnly(2026, 3, 15), value);
    }

    // The protected Convert family is the toolbox for derived VOs in consuming contexts —
    // exercised through a derived test type, like a real derived VO would.
    [Fact]
    public void Convert_FromDateOnly_KeepsIt()
        => Assert.Equal(new DateOnly(2026, 3, 15), TestDate.Convert(new DateOnly(2026, 3, 15)));

    [Fact]
    public void Convert_FromDateTime_TakesItsDatePart()
        => Assert.Equal(new DateOnly(2026, 3, 15), TestDate.Convert(new DateTime(2026, 3, 15, 23, 59, 59)));

    [Fact]
    public void Convert_FromAPaddedIsoString_TrimsAndParsesIt()
        => Assert.Equal(new DateOnly(2026, 3, 15), TestDate.Convert(" 2026-03-15 "));

    public sealed record TestDate : DateValueObject
    {
        public TestDate(DateOnly value) : base(value) { }

        public static new DateOnly Convert(DateOnly value) => DateValueObject.Convert(value);

        public static new DateOnly Convert(DateTime value) => DateValueObject.Convert(value);

        public static new DateOnly Convert(string value) => DateValueObject.Convert(value);
    }
}
