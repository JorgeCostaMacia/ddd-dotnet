using System.Globalization;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace JorgeCostaMacia.DDD.ValueObject.Tests.Domain;

public sealed class DateTimeValueObjectTests
{
    [Fact]
    public void Ctor_WithTheDefaultDate_HydratesItWithoutValidating()
        => Assert.Equal(default, new DateTimeValueObject(default).Value);

    [Fact]
    public void From_WithALocalKind_PreservesItWithoutForcingUtc()
    {
        DateTime local = new DateTime(2026, 6, 29, 12, 0, 0, DateTimeKind.Local);

        DateTimeValueObject valueObject = DateTimeValueObject.From(local);

        Assert.Equal(DateTimeKind.Local, valueObject.Value.Kind);   // not forced to UTC
        Assert.Equal(local, valueObject.Value);                     // not shifted
    }

    // Equality follows DateTime.Equals and ignores the kind, so a value read back from a database with another kind
    // is still equal to itself.
    [Fact]
    public void Equals_WithTheSameClockAndAnotherKind_IsEqual()
        => Assert.Equal(
            DateTimeValueObject.From(new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc)),
            DateTimeValueObject.From(new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Unspecified)));

    [Fact]
    public void From_OnInvalid_DoesNotThrow()
        => Assert.Equal(default, DateTimeValueObject.From(default).Value);

    [Fact]
    public void Create_WithALocalKind_PreservesItWithoutForcingUtc()
    {
        DateTime local = new DateTime(2026, 6, 29, 12, 0, 0, DateTimeKind.Local);

        DateTimeValueObject valueObject = DateTimeValueObject.Create(local);

        Assert.Equal(DateTimeKind.Local, valueObject.Value.Kind);
        Assert.Equal(local, valueObject.Value);
    }

    [Fact]
    public void Create_FromUnspecified_StaysUnspecified()
    {
        DateTime unspecified = new DateTime(2026, 6, 29, 12, 0, 0);

        Assert.Equal(DateTimeKind.Unspecified, DateTimeValueObject.Create(unspecified).Value.Kind);
    }

    // The ceiling is a whole day: any time of the day a hundred years from today passes. The value is read before
    // the validator, so a midnight in between only moves the ceiling further away.
    [Fact]
    public void Create_AtNoonOnTheCeilingDay_AcceptsIt()
    {
        DateTime noon = DateTime.UtcNow.Date.AddYears(100).AddHours(12);

        Assert.Equal(noon, DateTimeValueObject.Create(noon).Value);
    }

    [Fact]
    public void Create_AtTheLastTickOfTheCeilingDay_AcceptsIt()
    {
        DateTime last = DateTime.UtcNow.Date.AddYears(100).AddDays(1).AddTicks(-1);

        Assert.Equal(last, DateTimeValueObject.Create(last).Value);
    }

    // The ceiling is exclusive: midnight after the ceiling day fails. A midnight during the test skips it.
    [Fact]
    public void Create_AtTheFirstTickAfterTheCeilingDay_Throws()
    {
        DateTime today = DateTime.UtcNow.Date;

        System.Exception? thrown = Record.Exception(() => DateTimeValueObject.Create(today.AddYears(100).AddDays(1)));

        Assert.SkipWhen(DateTime.UtcNow.Date != today, "A midnight passed during the test.");
        Assert.IsType<DateTimeValueObjectValidationException>(thrown);
    }

    [Fact]
    public void Create_OnInvalid_ThrowsDateTimeValueObjectValidationException()
        => Assert.Throws<DateTimeValueObjectValidationException>(
            () => DateTimeValueObject.Create(new DateTime(1800, 1, 1)));

    [Fact]
    public void Create_OnDefault_ReportsAllFailuresInOneException()
    {
        // default(DateTime) violates both NotEmpty and the 1900 minimum — one exception, the complete failure list.
        DateTimeValueObjectValidationException exception =
            Assert.Throws<DateTimeValueObjectValidationException>(() => DateTimeValueObject.Create(default));

        Assert.Equal(2, exception.Validations.Count);
    }

    [Fact]
    public void ImplicitOperator_WithAUtcMoment_ReturnsTheUnderlyingValue()
    {
        DateTime moment = new DateTime(2020, 1, 1, 12, 0, 0, DateTimeKind.Utc);
        DateTime value = DateTimeValueObject.Create(moment);
        Assert.Equal(moment, value);
    }

    // ToString is the ISO 8601 round-trip format in the invariant culture: the same text whatever the culture of
    // the thread, with the kind written as Z, an offset or nothing.
    [Fact]
    public void ToString_InAnyCulture_ShowsTheRoundTripFormat()
    {
        CultureInfo culture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("es-ES");
            Assert.Equal(
                "2020-01-01T12:00:00.0000000Z",
                DateTimeValueObject.From(new DateTime(2020, 1, 1, 12, 0, 0, DateTimeKind.Utc)).ToString());

            CultureInfo.CurrentCulture = new CultureInfo("sv-SE");
            Assert.Equal(
                "2020-01-01T12:00:00.0000000",
                DateTimeValueObject.From(new DateTime(2020, 1, 1, 12, 0, 0)).ToString());
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    // The protected Convert family is the toolbox for derived VOs in consuming contexts —
    // exercised through a derived test type, like a real derived VO would.
    [Fact]
    public void Convert_FromDateAndTime_TakesDateFromFirstAndTimeFromSecond()
    {
        DateTime date = new DateTime(2026, 3, 15, 9, 8, 7);
        DateTime time = new DateTime(2001, 1, 1, 14, 30, 45);

        // hour is 14 (from time), not 9 (from date)
        Assert.Equal(new DateTime(2026, 3, 15, 14, 30, 45), TestDateTime.Convert(date, time));
    }

    // The time of day is taken whole, to the tick, and the result keeps the kind of the date.
    [Fact]
    public void Convert_FromDateAndTime_KeepsTheTicksAndTheKindOfTheDate()
    {
        DateTime date = new DateTime(2026, 3, 15, 0, 0, 0, DateTimeKind.Utc);
        DateTime time = new DateTime(2001, 1, 1, 14, 30, 45).AddTicks(1234567);

        DateTime result = TestDateTime.Convert(date, time);

        Assert.Equal(new DateTime(2026, 3, 15, 14, 30, 45).AddTicks(1234567), result);
        Assert.Equal(DateTimeKind.Utc, result.Kind);
    }

    [Fact]
    public void Convert_FromDateOnlyAndTimeOnly_Combines()
    {
        DateOnly date = new DateOnly(2026, 3, 15);
        TimeOnly time = new TimeOnly(14, 30, 45);

        Assert.Equal(new DateTime(2026, 3, 15, 14, 30, 45), TestDateTime.Convert(date, time));
    }

    [Fact]
    public void Convert_FromAnIsoString_ParsesItWithTheInvariantCulture()
        => Assert.Equal(new DateTime(2026, 3, 15, 14, 30, 45), TestDateTime.Convert("2026-03-15T14:30:45"));

    [Fact]
    public void Convert_FromDateAndTimeStrings_Combines()
        => Assert.Equal(new DateTime(2026, 3, 15, 14, 30, 45), TestDateTime.Convert("2026-03-15", "14:30:45"));

    // The string rule never reads the time zone of the machine: Z is UTC, an offset is dropped and the wall-clock
    // time stays as written, and no zone stays unspecified.
    [Fact]
    public void Convert_FromAStringInUtc_KeepsTheClockAndTheUtcKind()
    {
        DateTime result = TestDateTime.Convert("2026-03-15T10:00:00Z");

        Assert.Equal(new DateTime(2026, 3, 15, 10, 0, 0), result);
        Assert.Equal(DateTimeKind.Utc, result.Kind);
    }

    [Fact]
    public void Convert_FromAStringWithAnOffset_KeepsTheWallClockAsUnspecified()
    {
        DateTime result = TestDateTime.Convert("2026-03-15T10:00:00+05:00");

        Assert.Equal(new DateTime(2026, 3, 15, 10, 0, 0), result);
        Assert.Equal(DateTimeKind.Unspecified, result.Kind);
    }

    [Fact]
    public void Convert_FromAStringWithoutAZone_KeepsItUnspecified()
    {
        DateTime result = TestDateTime.Convert("2026-03-15T10:00:00");

        Assert.Equal(new DateTime(2026, 3, 15, 10, 0, 0), result);
        Assert.Equal(DateTimeKind.Unspecified, result.Kind);
    }

    // A late time with a negative offset is the next day in UTC: dropping the offset keeps the day as written.
    [Fact]
    public void Convert_FromALateTimeWithANegativeOffset_KeepsTheSameDay()
    {
        Assert.Equal(new DateTime(2026, 3, 15, 23, 30, 0), TestDateTime.Convert("2026-03-15T23:30:00-03:00"));
        Assert.Equal(new DateTime(2026, 3, 15, 23, 30, 0), TestDateTime.Convert("2026-03-15", "23:30-03:00"));
    }

    // Near the end of the range the result must not depend on the zone of the server: a conversion through local
    // time would overflow on a host east of UTC.
    [Fact]
    public void Convert_FromTheLastHourOfTheRange_KeepsTheWallClock()
    {
        DateTime result = TestDateTime.Convert("9999-12-31T23:30:00+00:00");

        Assert.Equal(new DateTime(9999, 12, 31, 23, 30, 0), result);
        Assert.Equal(DateTimeKind.Unspecified, result.Kind);
    }

    // Only Z gives Utc: GMT is a zone like any offset, so it is dropped.
    [Fact]
    public void Convert_FromAStringInGmt_KeepsTheWallClockAsUnspecified()
    {
        DateTime result = TestDateTime.Convert("Sun, 15 Mar 2026 10:00:00 GMT");

        Assert.Equal(new DateTime(2026, 3, 15, 10, 0, 0), result);
        Assert.Equal(DateTimeKind.Unspecified, result.Kind);
    }

    public sealed record TestDateTime : DateTimeValueObject
    {
        public TestDateTime(DateTime value) : base(value) { }

        public static new DateTime Convert(DateTime valueDate, DateTime valueTime)
            => DateTimeValueObject.Convert(valueDate, valueTime);

        public static new DateTime Convert(DateOnly valueDate, TimeOnly valueTime)
            => DateTimeValueObject.Convert(valueDate, valueTime);

        public static new DateTime Convert(string value) => DateTimeValueObject.Convert(value);

        public static new DateTime Convert(string valueDate, string valueTime)
            => DateTimeValueObject.Convert(valueDate, valueTime);
    }
    // The OrNull pair carries the field's optionality: absence in, absence out — never a second
    // policy for invalid input.
    [Fact]
    public void FromOrNull_WithNoValue_ShortCircuitsToNull()
        => Assert.Null(DateTimeValueObject.FromOrNull(null));

    [Fact]
    public void FromOrNull_WithAValue_MaterializesIt()
        => Assert.Equal(new DateTime(2026, 1, 1), DateTimeValueObject.FromOrNull(new DateTime(2026, 1, 1))!.Value);

    [Fact]
    public void CreateOrNull_WithNoValue_ShortCircuitsWithoutValidating()
        => Assert.Null(DateTimeValueObject.CreateOrNull(null));

    [Fact]
    public void CreateOrNull_WithAValue_ReturnsTheValueObject()
        => Assert.Equal(new DateTime(2026, 1, 1), DateTimeValueObject.CreateOrNull(new DateTime(2026, 1, 1))!.Value);

    // Absence short-circuits, invalidity does not: a supplied value still goes through the rules.
    [Fact]
    public void CreateOrNull_WithAnInvalidValue_StillThrows()
        => Assert.Throws<DateTimeValueObjectValidationException>(
            () => DateTimeValueObject.CreateOrNull(new DateTime(1800, 1, 1)));
}
