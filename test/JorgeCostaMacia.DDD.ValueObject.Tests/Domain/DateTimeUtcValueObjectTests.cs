using System.Globalization;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace JorgeCostaMacia.DDD.ValueObject.Tests.Domain;

public sealed class DateTimeUtcValueObjectTests
{
    [Fact]
    public void Ctor_WithALocalValue_HydratesItWithoutTaggingUtc()
    {
        DateTime local = new DateTime(2026, 6, 29, 12, 0, 0, DateTimeKind.Local);

        Assert.Equal(DateTimeKind.Local, new DateTimeUtcValueObject(local).Value.Kind);   // stored as-is
    }

    [Fact]
    public void From_WithAnUnspecifiedKind_TagsItUtcWithoutShifting()
    {
        DateTime noon = new DateTime(2026, 6, 29, 12, 0, 0);   // unspecified

        DateTimeUtcValueObject valueObject = DateTimeUtcValueObject.From(noon);

        Assert.Equal(DateTimeKind.Utc, valueObject.Value.Kind);
        Assert.Equal(12, valueObject.Value.Hour);   // tagged UTC, not shifted
    }

    // A Local value knows its instant, so it is converted rather than relabelled: tagging 10:00 (+02:00) as UTC
    // would move it two hours. On a UTC host both give the same result, so the test cannot fail there and says so
    // as a skip instead of a pass.
    [Fact]
    public void From_WithALocalValue_ConvertsItToTheSameUtcInstant()
    {
        DateTime local = new DateTime(2026, 6, 29, 12, 0, 0, DateTimeKind.Local);
        Assert.SkipWhen(
            TimeZoneInfo.Local.GetUtcOffset(local) == TimeSpan.Zero,
            "The local zone of this host is UTC on this date, so converting and relabelling give the same value.");

        DateTimeUtcValueObject valueObject = DateTimeUtcValueObject.From(local);

        Assert.Equal(DateTimeKind.Utc, valueObject.Value.Kind);
        Assert.Equal(local.ToUniversalTime(), valueObject.Value);
    }

    [Fact]
    public void From_WithAUtcValue_KeepsIt()
    {
        DateTime utc = new DateTime(2026, 6, 29, 12, 0, 0, DateTimeKind.Utc);

        Assert.Equal(utc, DateTimeUtcValueObject.From(utc).Value);
    }

    [Fact]
    public void From_OnDefault_KeepsIt()
        => Assert.Equal(DateTimeKind.Utc, DateTimeUtcValueObject.From(default).Value.Kind);

    [Fact]
    public void Create_WithAnUnspecifiedKind_TagsItUtcWithoutShifting()
    {
        DateTime noon = new DateTime(2026, 6, 29, 12, 0, 0);   // unspecified

        DateTimeUtcValueObject valueObject = DateTimeUtcValueObject.Create(noon);

        Assert.Equal(DateTimeKind.Utc, valueObject.Value.Kind);
        Assert.Equal(12, valueObject.Value.Hour);
    }

    // The base carries no range: a date before 1900 is a value of the type.
    [Fact]
    public void Create_WithADateBefore1900_KeepsIt()
        => Assert.Equal(
            new DateTime(1800, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            DateTimeUtcValueObject.Create(new DateTime(1800, 1, 1, 0, 0, 0, DateTimeKind.Utc)).Value);

    // Convert(value, fromTimeZone) is protected — exercised through a derived test type, like a real derived VO would.
    [Fact]
    public void Convert_FromTimeZone_ConvertsToUtc()
    {
        // Fixed UTC+2 zone (no DST) — deterministic, independent of system time zone data.
        TimeZoneInfo plus2 = TimeZoneInfo.CreateCustomTimeZone("test+2", TimeSpan.FromHours(2), "test+2", "test+2");

        DateTime result = TestUtc.ConvertToUtc(new DateTime(2026, 6, 29, 12, 0, 0), plus2);

        Assert.Equal(new DateTime(2026, 6, 29, 10, 0, 0, DateTimeKind.Utc), result);   // 12:00 (+2) => 10:00 UTC
    }

    [Fact]
    public void Convert_FromATimeInTheDaylightGap_ConvertsToUtcWithoutThrowing()
    {
        // The IANA id needs ICU on Windows; the Windows id works under NLS too.
        TimeZoneInfo madrid = TimeZoneInfo.FindSystemTimeZoneById(
            OperatingSystem.IsWindows() ? "Romance Standard Time" : "Europe/Madrid");
        DateTime gap = new DateTime(2026, 3, 29, 2, 30, 0);   // Spain springs forward 02:00 -> 03:00 on 2026-03-29

        Assert.True(madrid.IsInvalidTime(gap));   // sanity: this local time does not exist

        DateTime result = TestUtc.ConvertToUtc(gap, madrid);   // must not throw

        // Shifted forward one hour to 03:30 (+02:00), which is 01:30 UTC.
        Assert.Equal(new DateTime(2026, 3, 29, 1, 30, 0, DateTimeKind.Utc), result);
        Assert.Equal(DateTimeKind.Utc, result.Kind);
    }

    [Fact]
    public void Convert_FromAnAmbiguousTime_TakesItAsStandardTime()
    {
        // The IANA id needs ICU on Windows; the Windows id works under NLS too.
        TimeZoneInfo madrid = TimeZoneInfo.FindSystemTimeZoneById(
            OperatingSystem.IsWindows() ? "Romance Standard Time" : "Europe/Madrid");
        DateTime ambiguous = new DateTime(2026, 10, 25, 2, 30, 0);   // Spain falls back 03:00 -> 02:00 on 2026-10-25

        Assert.True(madrid.IsAmbiguousTime(ambiguous));   // sanity: this local time occurs two times

        DateTime result = TestUtc.ConvertToUtc(ambiguous, madrid);

        // Standard time, +01:00, so 01:30 UTC; daylight time would give 00:30 UTC.
        Assert.Equal(new DateTime(2026, 10, 25, 1, 30, 0, DateTimeKind.Utc), result);
        Assert.Equal(DateTimeKind.Utc, result.Kind);
    }

    // On Linux the rules of America/Indiana/Winamac meet on 2007-03-11, and the earlier one has no daylight delta. The
    // gap (CST, UTC-6, to EDT, UTC-4) is moved by its length, read with the offset before it, not by a delta of zero,
    // which threw.
    [Fact]
    public void Convert_FromAGapWhereTwoRulesMeet_ConvertsToUtcWithoutThrowing()
    {
        Assert.SkipUnless(OperatingSystem.IsLinux(), "Rules that meet on one date come from the Linux zone data.");
        TimeZoneInfo winamac = TimeZoneInfo.FindSystemTimeZoneById("America/Indiana/Winamac");
        DateTime gap = new DateTime(2007, 3, 11, 2, 30, 0);
        Assert.True(winamac.IsInvalidTime(gap));   // sanity: this local time does not exist

        DateTime result = TestUtc.ConvertToUtc(gap, winamac);

        Assert.Equal(new DateTime(2007, 3, 11, 8, 30, 0, DateTimeKind.Utc), result);
    }

    // A time without a date takes the current UTC date, never the date of the server.
    [Fact]
    public void Convert_FromATimeWithoutADate_TakesTheUtcDate()
    {
        DateTime before = DateTime.UtcNow.Date;

        DateTime result = TestUtc.Convert("10:15");

        Assert.InRange(result.Date, before, DateTime.UtcNow.Date);
        Assert.Equal(new TimeSpan(10, 15, 0), result.TimeOfDay);
        Assert.Equal(DateTimeKind.Utc, result.Kind);
    }

    // The string rule of the UTC base: a zone gives the same instant in UTC, no zone is taken as UTC. The time zone
    // of the machine never takes part.
    [Fact]
    public void Convert_FromAStringWithAnOffset_GivesTheSameInstantInUtc()
    {
        DateTime result = TestUtc.Convert("2026-03-15T10:00:00+05:00");

        Assert.Equal(new DateTime(2026, 3, 15, 5, 0, 0), result);
        Assert.Equal(DateTimeKind.Utc, result.Kind);
    }

    [Fact]
    public void Convert_FromAStringInUtc_KeepsIt()
    {
        DateTime result = TestUtc.Convert("2026-03-15T10:00:00Z");

        Assert.Equal(new DateTime(2026, 3, 15, 10, 0, 0), result);
        Assert.Equal(DateTimeKind.Utc, result.Kind);
    }

    [Fact]
    public void Convert_FromAStringWithoutAZone_TakesItAsUtc()
    {
        DateTime result = TestUtc.Convert("2026-03-15T10:00:00");

        Assert.Equal(new DateTime(2026, 3, 15, 10, 0, 0), result);
        Assert.Equal(DateTimeKind.Utc, result.Kind);
    }

    [Fact]
    public void Convert_FromDateAndTimeStrings_GivesUtc()
    {
        DateTime result = TestUtc.Convert("2026-03-15", "10:00:00+05:00");

        Assert.Equal(new DateTime(2026, 3, 15, 5, 0, 0), result);
        Assert.Equal(DateTimeKind.Utc, result.Kind);
    }

    // The date and the time are one moment in the zone of the time, so the UTC instant can fall on another day.
    [Theory]
    [InlineData("2026-03-15", "02:00:00+05:00", "2026-03-14T21:00:00")]
    [InlineData("2026-03-15", "22:00:00-03:00", "2026-03-16T01:00:00")]
    [InlineData("2026-03-15", "10:00:00Z", "2026-03-15T10:00:00")]
    [InlineData("2026-03-15", "10:00:00", "2026-03-15T10:00:00")]
    public void Convert_FromDateAndTimeStrings_CrossesMidnightWithTheOffset(
        string date,
        string time,
        string expected
    )
    {
        DateTime result = TestUtc.Convert(date, time);

        Assert.Equal(DateTime.Parse(expected, CultureInfo.InvariantCulture), result);
        Assert.Equal(DateTimeKind.Utc, result.Kind);
    }

    // The time of day is taken whole, to the tick, and an unspecified date is taken as UTC.
    [Fact]
    public void Convert_FromDateAndTime_KeepsTheTicksAndGivesUtc()
    {
        DateTime date = new DateTime(2026, 3, 15);
        DateTime time = new DateTime(2001, 1, 1, 14, 30, 45).AddTicks(1234567);

        DateTime result = TestUtc.Convert(date, time);

        Assert.Equal(new DateTime(2026, 3, 15, 14, 30, 45).AddTicks(1234567), result);
        Assert.Equal(DateTimeKind.Utc, result.Kind);
    }

    [Fact]
    public void Convert_FromDateOnlyAndTimeOnly_GivesUtc()
    {
        DateTime result = TestUtc.Convert(new DateOnly(2026, 3, 15), new TimeOnly(14, 30, 45));

        Assert.Equal(new DateTime(2026, 3, 15, 14, 30, 45), result);
        Assert.Equal(DateTimeKind.Utc, result.Kind);
    }

    public record TestUtc : DateTimeUtcValueObject
    {
        public TestUtc(DateTime value) : base(value) { }

        public static new DateTime Convert(string value) => DateTimeUtcValueObject.Convert(value);

        public static new DateTime Convert(string valueDate, string valueTime)
            => DateTimeUtcValueObject.Convert(valueDate, valueTime);

        public static new DateTime Convert(DateTime valueDate, DateTime valueTime)
            => DateTimeUtcValueObject.Convert(valueDate, valueTime);

        public static new DateTime Convert(DateOnly valueDate, TimeOnly valueTime)
            => DateTimeUtcValueObject.Convert(valueDate, valueTime);

        public static DateTime ConvertToUtc(
            DateTime value,
            TimeZoneInfo fromTimeZone
        ) => Convert(value, fromTimeZone);

        public static TimeSpan Delta(
            TimeZoneInfo fromTimeZone,
            DateTime value
        ) => DaylightDelta(fromTimeZone, value);
    }
    // The OrNull pair carries the field's optionality: absence in, absence out — never a second
    // policy for invalid input.
    [Fact]
    public void FromOrNull_WithNoValue_ShortCircuitsToNull()
        => Assert.Null(DateTimeUtcValueObject.FromOrNull(null));

    [Fact]
    public void FromOrNull_WithAValue_MaterializesIt()
        => Assert.Equal(
            new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc),
            DateTimeUtcValueObject.FromOrNull(new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc))!.Value);

    [Fact]
    public void CreateOrNull_WithNoValue_ShortCircuitsWithoutValidating()
        => Assert.Null(DateTimeUtcValueObject.CreateOrNull(null));

    [Fact]
    public void CreateOrNull_WithAValue_ReturnsTheValueObject()
        => Assert.Equal(
            new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc),
            DateTimeUtcValueObject.CreateOrNull(new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc))!.Value);

    // The daylight delta is read off the adjustment rule covering the date. Both paths matter: a zone
    // with a rule for that date reports the rule's own delta, and a zone with no rule at all — UTC has
    // none — falls back to one hour. The library does not use it (the invalid-time correction reads the offset of
    // the day before): it is a helper for derived Value Objects.
    [Fact]
    public void DaylightDelta_WithARuleCoveringTheDate_ReturnsTheRuleDelta()
    {
        TimeZoneInfo madrid = TimeZoneInfo.FindSystemTimeZoneById(
            OperatingSystem.IsWindows() ? "Romance Standard Time" : "Europe/Madrid");
        TimeZoneInfo.AdjustmentRule[] rules = madrid.GetAdjustmentRules();
        Assert.NotEmpty(rules);   // guard: the assertion below is meaningless on a zone without rules

        TimeZoneInfo.AdjustmentRule rule = rules[^1];
        DateTime inside = rule.DateStart.Date.AddDays(1);

        Assert.Equal(rule.DaylightDelta, TestUtc.Delta(madrid, inside));
    }

    // The window is an && of two comparisons, so a date has to miss on each side. A real zone will not
    // do: its current rule runs from DateTime.MinValue to MaxValue, so nothing falls outside it. A custom
    // zone with one bounded rule is what exercises both halves of the condition.
    [Fact]
    public void DaylightDelta_WithADateOutsideTheRuleWindow_FallsBackToOneHour()
    {
        TimeZoneInfo.AdjustmentRule rule = TimeZoneInfo.AdjustmentRule.CreateAdjustmentRule(
            new DateTime(2020, 1, 1),
            new DateTime(2020, 12, 31),
            TimeSpan.FromHours(2),
            TimeZoneInfo.TransitionTime.CreateFixedDateRule(new DateTime(1, 1, 1, 2, 0, 0), 3, 1),
            TimeZoneInfo.TransitionTime.CreateFixedDateRule(new DateTime(1, 1, 1, 3, 0, 0), 10, 1));

        TimeZoneInfo bounded = TimeZoneInfo.CreateCustomTimeZone(
            "bounded-test",
            TimeSpan.FromHours(1),
            "Bounded",
            "Bounded Standard",
            "Bounded Daylight",
            new TimeZoneInfo.AdjustmentRule[] { rule });

        // inside the window: the rule answers
        Assert.Equal(TimeSpan.FromHours(2), TestUtc.Delta(bounded, new DateTime(2020, 6, 1)));

        // before it starts, and after it ends: each half of the && misses in turn
        Assert.Equal(TimeSpan.FromHours(1), TestUtc.Delta(bounded, new DateTime(2019, 6, 1)));
        Assert.Equal(TimeSpan.FromHours(1), TestUtc.Delta(bounded, new DateTime(2021, 6, 1)));
    }

    [Fact]
    public void DaylightDelta_WithNoRuleAtAll_FallsBackToOneHour()
    {
        Assert.Empty(TimeZoneInfo.Utc.GetAdjustmentRules());   // guard: UTC never adjusts

        Assert.Equal(TimeSpan.FromHours(1), TestUtc.Delta(TimeZoneInfo.Utc, new DateTime(2026, 6, 1)));
    }
}
