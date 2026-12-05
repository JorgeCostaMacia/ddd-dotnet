using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace JorgeCostaMacia.DDD.ValueObject.Tests.Domain;

// Each record opens the protected Convert(string) of one base, as a Value Object of a consuming context would use it.
file sealed record NullBool(bool Value) : BoolValueObject(Value)
{
    public static new bool Convert(string value) => BoolValueObject.Convert(value);
}

file sealed record NullByte(byte[] Value) : ByteValueObject(Value)
{
    public static new byte[] Convert(string value) => ByteValueObject.Convert(value);
}

file sealed record NullDate(DateOnly Value) : DateValueObject(Value)
{
    public static new DateOnly Convert(string value) => DateValueObject.Convert(value);
}

file sealed record NullDateTime(DateTime Value) : DateTimeValueObject(Value)
{
    public static new DateTime Convert(string value) => DateTimeValueObject.Convert(value);

    public static new DateTime Convert(string valueDate, string valueTime)
        => DateTimeValueObject.Convert(valueDate, valueTime);
}

file sealed record NullDateTimeUtc(DateTime Value) : DateTimeUtcValueObject(Value)
{
    public static new DateTime Convert(string value) => DateTimeUtcValueObject.Convert(value);

    public static new DateTime Convert(string valueDate, string valueTime)
        => DateTimeUtcValueObject.Convert(valueDate, valueTime);
}

file sealed record NullDecimal(decimal Value) : DecimalValueObject(Value)
{
    public static new decimal Convert(string value) => DecimalValueObject.Convert(value);
}

file sealed record NullDouble(double Value) : DoubleValueObject(Value)
{
    public static new double Convert(string value) => DoubleValueObject.Convert(value);
}

file sealed record NullFloat(float Value) : FloatValueObject(Value)
{
    public static new float Convert(string value) => FloatValueObject.Convert(value);
}

file sealed record NullInt(int Value) : IntValueObject(Value)
{
    public static new int Convert(string value) => IntValueObject.Convert(value);
}

file sealed record NullLong(long Value) : LongValueObject(Value)
{
    public static new long Convert(string value) => LongValueObject.Convert(value);
}

file sealed record NullTime(TimeOnly Value) : TimeValueObject(Value)
{
    public static new TimeOnly Convert(string value) => TimeValueObject.Convert(value);
}

file sealed record NullUri(Uri Value) : UriValueObject(Value)
{
    public static new Uri Convert(string value) => UriValueObject.Convert(value);
}

file sealed record NullUuid(Guid Value) : UuidValueObject(Value)
{
    public static new Guid Convert(string value) => UuidValueObject.Convert(value);
}

// A null text is not of the type, like any other text that does not parse: every Convert(string) throws
// ArgumentNullException with the name of its parameter, never a NullReferenceException from inside the parser.
public sealed class NullTextTests
{
    public static TheoryData<string> Bases => new TheoryData<string>
    {
        "Bool",
        "Byte",
        "Date",
        "DateTime",
        "DateTimeUtc",
        "Decimal",
        "Double",
        "Float",
        "Int",
        "Long",
        "Time",
        "Uri",
        "Uuid",
    };

    private static object Convert(string kind, string value) => kind switch
    {
        "Bool" => NullBool.Convert(value),
        "Byte" => NullByte.Convert(value),
        "Date" => NullDate.Convert(value),
        "DateTime" => NullDateTime.Convert(value),
        "DateTimeUtc" => NullDateTimeUtc.Convert(value),
        "Decimal" => NullDecimal.Convert(value),
        "Double" => NullDouble.Convert(value),
        "Float" => NullFloat.Convert(value),
        "Int" => NullInt.Convert(value),
        "Long" => NullLong.Convert(value),
        "Time" => NullTime.Convert(value),
        "Uri" => NullUri.Convert(value),
        "Uuid" => NullUuid.Convert(value),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
    };

    [Theory]
    [MemberData(nameof(Bases))]
    public void Convert_WithANullText_ThrowsArgumentNullException(string kind)
        => Assert.Throws<ArgumentNullException>("value", () => Convert(kind, null!));

    [Fact]
    public void ConvertDateAndTime_WithANullPart_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>("valueDate", () => NullDateTime.Convert(null!, "10:00"));
        Assert.Throws<ArgumentNullException>("valueTime", () => NullDateTime.Convert("2026-01-01", null!));
        Assert.Throws<ArgumentNullException>("valueDate", () => NullDateTimeUtc.Convert(null!, "10:00"));
        Assert.Throws<ArgumentNullException>("valueTime", () => NullDateTimeUtc.Convert("2026-01-01", null!));
    }

    // The string bases take text as their natural primitive, so their public factories show the same rule.
    [Fact]
    public void From_OnEveryStringBase_WithANullText_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => StringValueObject.From(null!));
        Assert.Throws<ArgumentNullException>(() => EmailValueObject.From(null!));
        Assert.Throws<ArgumentNullException>(() => Ipv4ValueObject.From(null!));
        Assert.Throws<ArgumentNullException>(() => JsonValueObject.From(null!));
        Assert.Throws<ArgumentNullException>(() => GroupByValueObject.From(null!));
        Assert.Throws<ArgumentNullException>(() => OrderByValueObject.From(null!));
        Assert.Throws<ArgumentNullException>(() => OrderTypeValueObject.From(null!));
    }

    [Fact]
    public void Create_OnAStringBase_WithANullText_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => StringValueObject.Create(null!));

    // A value object hydrated with null still prints, as an empty text, so a log line never throws.
    [Fact]
    public void ToString_OfAHydratedNull_IsEmpty()
    {
        Assert.Equal(string.Empty, new StringValueObject(null!).ToString());
        Assert.Equal(string.Empty, new ByteValueObject(null!).ToString());
        Assert.Equal(string.Empty, new UriValueObject(null!).ToString());
        Assert.Equal(string.Empty, $"{UriValueObject.From(null!)}");
    }

    // Absence is still not an error: the OrNull pair gives null for a null text.
    [Fact]
    public void FromOrNull_OnAStringBase_WithANullText_GivesNull()
        => Assert.Null(StringValueObject.FromOrNull(null));
}
