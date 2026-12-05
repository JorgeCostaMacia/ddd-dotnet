using System.Globalization;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace JorgeCostaMacia.DDD.ValueObject.Tests.Domain;

public sealed class DateValueObjectTests
{
    [Fact]
    public void Create_WithACalendarDate_KeepsIt()
        => Assert.Equal(new DateOnly(2026, 3, 15), DateValueObject.Create(new DateOnly(2026, 3, 15)).Value);

    // The floor is strict, as in the DateTime validator: 1900-01-01 is a sentinel other systems write, the day
    // after it is the first real date.
    [Fact]
    public void Create_OnTheDayAfterTheFloor_AcceptsIt()
        => Assert.Equal(new DateOnly(1900, 1, 2), DateValueObject.Create(new DateOnly(1900, 1, 2)).Value);

    // The test reads the clock before the validator does, so a midnight in between only moves the ceiling further
    // away: the ceiling of the test is never after the validator's.
    [Fact]
    public void Create_OnTheCeiling_AcceptsIt()
    {
        DateOnly ceiling = DateOnly.FromDateTime(DateTime.UtcNow).AddYears(100);

        Assert.Equal(ceiling, DateValueObject.Create(ceiling).Value);
    }

    [Fact]
    public void Create_OnTheFloor_ThrowsDateValueObjectValidationException()
        => Assert.Throws<DateValueObjectValidationException>(() => DateValueObject.Create(new DateOnly(1900, 1, 1)));

    // Exactly one day past the ceiling fails. The date is read before and after the call: when a midnight passes in
    // between, the ceiling moved, and the case is skipped instead of passing for the wrong reason.
    [Fact]
    public void Create_OneDayAfterTheCeiling_ThrowsDateValueObjectValidationException()
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);

        System.Exception? thrown = Record.Exception(() => DateValueObject.Create(today.AddYears(100).AddDays(1)));

        Assert.SkipWhen(DateOnly.FromDateTime(DateTime.UtcNow) != today, "A midnight passed during the test.");
        Assert.IsType<DateValueObjectValidationException>(thrown);
    }

    // Two days past the ceiling, so that the case still fails when a midnight passes between the test's read of the
    // clock and the validator's.
    [Fact]
    public void Create_AfterTheCeiling_ThrowsDateValueObjectValidationException()
    {
        DateOnly afterCeiling = DateOnly.FromDateTime(DateTime.UtcNow).AddYears(100).AddDays(2);

        Assert.Throws<DateValueObjectValidationException>(() => DateValueObject.Create(afterCeiling));
    }

    [Fact]
    public void Create_OnDefault_ReportsAllFailuresInOneException()
    {
        // default(DateOnly) violates both NotEmpty and the 1900 minimum — one exception, the complete failure list.
        DateValueObjectValidationException exception =
            Assert.Throws<DateValueObjectValidationException>(() => DateValueObject.Create(default));

        Assert.Equal(2, exception.Validations.Count);
    }

    [Fact]
    public void From_OnInvalid_DoesNotThrow()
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

    // Absence short-circuits, invalidity does not: a supplied value still goes through the rules.
    [Fact]
    public void CreateOrNull_WithAnInvalidValue_StillThrows()
        => Assert.Throws<DateValueObjectValidationException>(
            () => DateValueObject.CreateOrNull(new DateOnly(1800, 1, 1)));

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
