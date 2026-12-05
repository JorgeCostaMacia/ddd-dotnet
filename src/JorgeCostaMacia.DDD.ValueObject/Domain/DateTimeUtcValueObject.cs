using System.Globalization;
using FluentValidation;

namespace JorgeCostaMacia.DDD.ValueObject.Domain;

/// <summary>
/// An immutable UTC <b>Value Object</b>: a <see cref="DateTimeValueObject"/> specialization whose value always
/// carries <see cref="DateTimeKind.Utc"/>.
/// </summary>
/// <remarks>
/// <para>
/// The factories bring the value to UTC through <see cref="Convert(DateTime)"/>: a <see cref="DateTimeKind.Local"/>
/// value is converted, since it knows its instant; any other is <b>assumed to already represent UTC</b> and only
/// tagged as such, never shifted. To convert a wall-clock value from a known time zone into UTC, derived types can use
/// the
/// protected <see cref="Convert(DateTime, TimeZoneInfo)"/> helper, which handles daylight-saving gaps.
/// </para>
/// <para>
/// It exposes a constructor and four factories: the constructor hydrates (stores the value <b>as-is</b>, e.g.
/// ORM materialization), <see cref="From(DateTime)"/> converts (brings it to UTC, unvalidated) and
/// <see cref="Create(DateTime)"/> fabricates validated.
/// <c>FromOrNull</c> and <c>CreateOrNull</c> do the same, and give <see langword="null"/> for a null input.
/// </para>
/// </remarks>
public record DateTimeUtcValueObject : DateTimeValueObject
{
    /// <summary>
    /// <b>Hydration Constructor.</b> Stores the value as-is, bypassing normalization and validation.
    /// Reserved for infrastructure (ORMs, deserializers, database mapping).
    /// </summary>
    /// <param name="value">The DateTime value to encapsulate.</param>
    public DateTimeUtcValueObject(DateTime value) : base(value) { }

    /// <summary>
    /// Converts: brings the value to <see cref="DateTimeKind.Utc"/> through <see cref="Convert(DateTime)"/> (a Local
    /// value
    /// is converted, any other is tagged <b>without shifting it</b>) and materializes a new
    /// <see cref="DateTimeUtcValueObject"/>, unvalidated. This is the path composites use to build their parts.
    /// </summary>
    /// <param name="value">The source <see cref="DateTime"/> value; unless Local, assumed to already represent
    /// UTC.</param>
    /// <returns>A new, UTC but unvalidated <see cref="DateTimeUtcValueObject"/> instance.</returns>
    public static new DateTimeUtcValueObject From(DateTime value) => new DateTimeUtcValueObject(Convert(value));

    /// <summary>
    /// Converts, propagating absence: gives <see langword="null"/> when <paramref name="value"/> is
    /// <see langword="null"/>, otherwise
    /// the same result as <see cref="From(DateTime)"/> — <b>without validating it</b>.
    /// </summary>
    /// <param name="value">The DateTime value to encapsulate, or <see langword="null"/>.</param>
    /// <returns>A new, unvalidated <see cref="DateTimeUtcValueObject"/> instance, or <see langword="null"/>.</returns>
    public static new DateTimeUtcValueObject? FromOrNull(DateTime? value) => value is null ? null : From(value.Value);

    /// <summary>
    /// Creates: materializes the value through <see cref="From(DateTime)"/> and validates it —
    /// nothing invalid escapes this factory.
    /// </summary>
    /// <param name="value">The source <see cref="DateTime"/> value; unless Local, assumed to already represent
    /// UTC.</param>
    /// <returns>A new, validated <see cref="DateTimeUtcValueObject"/> instance.</returns>
    /// <exception cref="DateTimeUtcValueObjectValidationException">Thrown when the resulting value violates a
    /// validation rule.</exception>
    public static new DateTimeUtcValueObject Create(DateTime value)
    {
        DateTimeUtcValueObject vo = From(value);
        vo.Validate();

        return vo;
    }

    /// <summary>
    /// Creates, propagating absence: gives <see langword="null"/> when <paramref name="value"/> is
    /// <see langword="null"/>, otherwise the
    /// same result as <see cref="Create(DateTime)"/>. Absence short-circuits; a supplied value still has to be valid.
    /// </summary>
    /// <param name="value">The DateTime value to encapsulate, or <see langword="null"/>.</param>
    /// <returns>A new, validated <see cref="DateTimeUtcValueObject"/> instance, or <see langword="null"/>.</returns>
    /// <exception cref="DateTimeUtcValueObjectValidationException">Thrown when a supplied value violates a validation
    /// rule.</exception>
    public static new DateTimeUtcValueObject? CreateOrNull(DateTime? value)
    {
        DateTimeUtcValueObject? vo = FromOrNull(value);
        vo?.Validate();

        return vo;
    }

    /// <summary>Runs this value object through its own validator, throwing when a rule fails.</summary>
    private void Validate() => DateTimeUtcValueObjectValidator.Create().ValidateAndThrow(this);

    /// <summary>
    /// Brings the value to <see cref="DateTimeKind.Utc"/>. A <see cref="DateTimeKind.Local"/> value knows its instant,
    /// so it is converted with <see cref="DateTime.ToUniversalTime"/>; relabelling it would move it by the host's
    /// offset.
    /// Any other value is tagged without shifting, on the assumption that it already represents UTC: an
    /// <see cref="DateTimeKind.Unspecified"/> one (text without a zone, a <c>timestamp</c> column) carries nothing to
    /// convert from.
    /// On a UTC host the two branches give the same result.
    /// </summary>
    protected static new DateTime Convert(DateTime value)
        => value.Kind == DateTimeKind.Local ? value.ToUniversalTime() : DateTime.SpecifyKind(value, DateTimeKind.Utc);

    /// <summary>
    /// Combines the date part of the first parameter with the time of day of the second parameter, exact to the
    /// tick, and brings the result to UTC through <see cref="Convert(DateTime)"/>, by the
    /// <see cref="DateTimeKind"/> of <paramref name="valueDate"/>.
    /// </summary>
    protected static new DateTime Convert(DateTime valueDate, DateTime valueTime)
        => Convert(valueDate.Date + valueTime.TimeOfDay);

    /// <summary>
    /// Combines a <see cref="DateOnly"/> and a <see cref="TimeOnly"/>, taken as a UTC date and time, into a
    /// <see cref="DateTime"/> of kind <see cref="DateTimeKind.Utc"/>.
    /// </summary>
    protected static new DateTime Convert(DateOnly valueDate, TimeOnly valueTime)
        => Convert(valueDate.ToDateTime(valueTime));

    /// <summary>
    /// Parses a string into a UTC <see cref="DateTime"/>, trimming whitespace first, in the invariant culture. A
    /// value with a zone (<c>Z</c> or an offset) gives the same instant in UTC. A value without a zone is taken as
    /// UTC, with the clock time as written. The time zone of the server never takes part.
    /// </summary>
    protected static new DateTime Convert(string value) => Convert(Parse(value));

    /// <summary>
    /// Parses separate date and time strings, trimming whitespace first, in the invariant culture, and combines the
    /// date as written with the clock time of the second into one moment in the zone of the time, then gives that
    /// moment in UTC: <c>2026-06-01</c> and <c>02:00+05:00</c> give <c>2026-05-31T21:00Z</c>. A time without a zone
    /// is taken as UTC. The time zone of the server never takes part.
    /// </summary>
    protected static new DateTime Convert(string valueDate, string valueTime)
    {
        DateOnly date = DateOnly.FromDateTime(
            DateTimeOffset
                .Parse(TextInput.Trim(valueDate), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal)
                .DateTime);
        DateTimeOffset time = DateTimeOffset.Parse(
            TextInput.Trim(valueTime),
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal);

        return Convert(
            new DateTimeOffset(date.ToDateTime(TimeOnly.FromTimeSpan(time.TimeOfDay)), time.Offset).UtcDateTime);
    }

    /// <summary>
    /// Treats <paramref name="value"/> as a local time in <paramref name="fromTimeZone"/> and converts it to UTC.
    /// A value in a gap (a local time that does not exist, as in a spring-forward change or a change of the base
    /// offset) is moved forward by the length of the gap: it is read with the offset in force before the gap, so
    /// <c>2026-03-29 02:30</c> in <c>Europe/Madrid</c> gives <c>01:30</c> UTC, whatever the adjustment rules of the
    /// platform say. An ambiguous value, which occurs two times, is taken as standard time.
    /// </summary>
    /// <param name="value">The wall-clock value to convert.</param>
    /// <param name="fromTimeZone">The time zone the wall-clock value is expressed in.</param>
    /// <returns>The equivalent UTC <see cref="DateTime"/>.</returns>
    protected static DateTime Convert(
        DateTime value,
        TimeZoneInfo fromTimeZone
    )
    {
        DateTime local = DateTime.SpecifyKind(value, DateTimeKind.Unspecified);

        // A gap is at most one day long, so one day earlier is before it.
        return fromTimeZone.IsInvalidTime(local)
            ? DateTime.SpecifyKind(local - fromTimeZone.GetUtcOffset(local.AddDays(-1)), DateTimeKind.Utc)
            : TimeZoneInfo.ConvertTimeToUtc(local, fromTimeZone);
    }

    /// <summary>
    /// Parses a trimmed string in the invariant culture through <see cref="DateTimeOffset"/> with
    /// <see cref="DateTimeStyles.AssumeUniversal"/>: a value with a zone gives the same instant in UTC, and a value
    /// without one is taken as UTC with its clock time. A time without a date takes the current UTC date, never the
    /// date of the server.
    /// </summary>
    private static DateTime Parse(string value)
        => DateTimeOffset
            .Parse(
                TextInput.Trim(value),
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal)
            .UtcDateTime;

    /// <summary>
    /// Returns the daylight-saving delta of the first adjustment rule of <paramref name="fromTimeZone"/> whose dates
    /// contain <paramref name="value"/>, or one hour when no rule does. Where two rules meet on the same date, as on
    /// Linux, it is the earlier rule. <see cref="Convert(DateTime, TimeZoneInfo)"/> does not use it: the length of a
    /// gap is not always the daylight delta.
    /// </summary>
    /// <param name="fromTimeZone">The time zone whose adjustment rules are inspected.</param>
    /// <param name="value">The value whose applicable daylight delta is looked up.</param>
    /// <returns>The applicable daylight-saving <see cref="TimeSpan"/> delta.</returns>
    protected static TimeSpan DaylightDelta(
        TimeZoneInfo fromTimeZone,
        DateTime value
    )
    {
        foreach (TimeZoneInfo.AdjustmentRule rule in fromTimeZone.GetAdjustmentRules())
        {
            if (value.Date >= rule.DateStart && value.Date <= rule.DateEnd)
            {
                return rule.DaylightDelta;
            }
        }

        return TimeSpan.FromHours(1);
    }
}
