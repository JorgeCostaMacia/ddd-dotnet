using System.Globalization;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace JorgeCostaMacia.DDD.ValueObject.Tests.Domain;

public sealed class TimeValueObjectTests
{
    [Fact]
    public void Create_WithATimeOfDay_KeepsIt()
        => Assert.Equal(new TimeOnly(8, 30), TimeValueObject.Create(new TimeOnly(8, 30)).Value);

    // Midnight is default(TimeOnly) and a real time of day: the validator carries no rule that would reject it.
    [Fact]
    public void Create_AtMidnight_AcceptsIt()
        => Assert.Equal(new TimeOnly(0, 0), TimeValueObject.Create(new TimeOnly(0, 0)).Value);

    [Fact]
    public void Create_AtTheLastInstantOfTheDay_AcceptsIt()
        => Assert.Equal(TimeOnly.MaxValue, TimeValueObject.Create(TimeOnly.MaxValue).Value);

    // The OrNull pair carries the field's optionality: absence in, absence out.
    [Fact]
    public void FromOrNull_WithNoValue_ShortCircuitsToNull()
        => Assert.Null(TimeValueObject.FromOrNull(null));

    [Fact]
    public void CreateOrNull_WithNoValue_ShortCircuitsWithoutValidating()
        => Assert.Null(TimeValueObject.CreateOrNull(null));

    [Fact]
    public void FromOrNull_WithAValue_ReturnsTheValueObject()
        => Assert.Equal(new TimeOnly(8, 30), TimeValueObject.FromOrNull(new TimeOnly(8, 30))?.Value);

    [Fact]
    public void CreateOrNull_WithAValue_ReturnsTheValueObject()
        => Assert.Equal(new TimeOnly(8, 30), TimeValueObject.CreateOrNull(new TimeOnly(8, 30))?.Value);

    [Fact]
    public void Equals_WithTheSameTime_IsEqual()
        => Assert.Equal(TimeValueObject.Create(new TimeOnly(8, 30)), TimeValueObject.Create(new TimeOnly(8, 30)));

    [Fact]
    public void ToString_UnderAnotherCulture_PrintsTheIsoTime()
    {
        CultureInfo previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("es-ES");
        try
        {
            Assert.Equal("08:30:00", TimeValueObject.Create(new TimeOnly(8, 30)).ToString());
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public void ToString_WithAFraction_PrintsItWithoutTrailingZeros()
        => Assert.Equal("08:30:00.5", TimeValueObject.Create(new TimeOnly(8, 30, 0, 500)).ToString());

    [Fact]
    public void ImplicitOperator_ToTimeOnly_ReturnsTheValue()
    {
        TimeOnly value = TimeValueObject.Create(new TimeOnly(8, 30));

        Assert.Equal(new TimeOnly(8, 30), value);
    }

    // The protected Convert family is the toolbox for derived VOs in consuming contexts —
    // exercised through a derived test type, like a real derived VO would.
    [Fact]
    public void Convert_FromTimeOnly_KeepsIt()
        => Assert.Equal(new TimeOnly(8, 30), TestTime.Convert(new TimeOnly(8, 30)));

    [Fact]
    public void Convert_FromDateTime_TakesItsTimeOfDay()
        => Assert.Equal(new TimeOnly(8, 30), TestTime.Convert(new DateTime(2026, 3, 15, 8, 30, 0)));

    [Fact]
    public void Convert_FromTimeSpan_TakesItAsATimeOfDay()
        => Assert.Equal(new TimeOnly(8, 30), TestTime.Convert(new TimeSpan(8, 30, 0)));

    [Fact]
    public void Convert_FromAPaddedIsoString_TrimsAndParsesIt()
        => Assert.Equal(new TimeOnly(8, 30), TestTime.Convert(" 08:30:00 "));

    public sealed record TestTime : TimeValueObject
    {
        public TestTime(TimeOnly value) : base(value) { }

        public static new TimeOnly Convert(TimeOnly value) => TimeValueObject.Convert(value);

        public static new TimeOnly Convert(DateTime value) => TimeValueObject.Convert(value);

        public static new TimeOnly Convert(TimeSpan value) => TimeValueObject.Convert(value);

        public static new TimeOnly Convert(string value) => TimeValueObject.Convert(value);
    }
}
