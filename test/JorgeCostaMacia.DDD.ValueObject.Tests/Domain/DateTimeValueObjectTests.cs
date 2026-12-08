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
    public void From_OnDefault_KeepsIt()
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

    // The base carries no range: every DateTime is a value of the type, from its minimum to its maximum.
    [Fact]
    public void Create_WithTheExtremesOfTheType_KeepsThem()
    {
        Assert.Equal(DateTime.MinValue, DateTimeValueObject.Create(DateTime.MinValue).Value);
        Assert.Equal(new DateTime(1800, 1, 1), DateTimeValueObject.Create(new DateTime(1800, 1, 1)).Value);
        Assert.Equal(DateTime.MaxValue, DateTimeValueObject.Create(DateTime.MaxValue).Value);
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
}
