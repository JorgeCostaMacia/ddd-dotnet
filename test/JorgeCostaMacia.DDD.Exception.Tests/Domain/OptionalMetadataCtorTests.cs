using System.Collections.Immutable;
using FluentValidation.Results;
using JorgeCostaMacia.DDD.Exception.Domain;

namespace JorgeCostaMacia.DDD.Exception.Tests.Domain;

// Each subclass forwards every optional argument, so a test can give a value to any one of them.
file sealed class AnyDomainException : DomainException
{
    public AnyDomainException(Guid? id, string? type, Guid? code, int? httpCode, DateTime? occurredAt)
        : base(id, type, code, httpCode, occurredAt, null, null)
    { }
}

file sealed class AnyExistException : ExistException
{
    public AnyExistException(Guid? id, string? type, Guid? code, int? httpCode, DateTime? occurredAt)
        : base(id, type, code, httpCode, occurredAt, null, null)
    { }
}

file sealed class AnyNotFoundException : NotFoundException
{
    public AnyNotFoundException(Guid? id, string? type, Guid? code, int? httpCode, DateTime? occurredAt)
        : base(id, type, code, httpCode, occurredAt, null, null)
    { }
}

file sealed class AnyErrorException : ErrorException
{
    public AnyErrorException(Guid? id, string? type, Guid? code, int? httpCode, DateTime? occurredAt)
        : base(id, type, code, httpCode, occurredAt, null, null, new string[] { "e" })
    { }

    public AnyErrorException(IEnumerable<string> errors)
        : base(null, null, null, null, null, null, null, errors)
    { }
}

file sealed class AnyValidationException : ValidationException
{
    public AnyValidationException(Guid? id, string? type, Guid? code, int? httpCode, DateTime? occurredAt)
        : base(id, type, code, httpCode, occurredAt, null, null, Array.Empty<ValidationFailure>())
    { }

    public AnyValidationException(IEnumerable<ValidationFailure> validations)
        : base(null, null, null, null, null, null, null, validations)
    { }
}

file sealed class RawExistException : ExistException
{
    public RawExistException(string message)
        : base(Guid.NewGuid(), "T", Guid.NewGuid(), 409, DateTime.UtcNow, message, null)
    { }
}

file sealed class RawNotFoundException : NotFoundException
{
    public RawNotFoundException(string message)
        : base(Guid.NewGuid(), "T", Guid.NewGuid(), 404, DateTime.UtcNow, message, null)
    { }
}

file sealed class RawErrorException : ErrorException
{
    public RawErrorException(string message)
        : base(
            Guid.NewGuid(),
            "T",
            Guid.NewGuid(),
            400,
            DateTime.UtcNow,
            message,
            null,
            ImmutableList.Create("e"))
    { }
}

file sealed class RawValidationException : ValidationException
{
    public RawValidationException(string message)
        : base(
            Guid.NewGuid(),
            "T",
            Guid.NewGuid(),
            400,
            DateTime.UtcNow,
            message,
            null,
            ImmutableList.Create(new ValidationFailure("Name", "is required")))
    { }
}

file sealed class ListErrorException : ErrorException
{
    public ListErrorException(ImmutableList<string> errors)
        : base(Guid.NewGuid(), "T", Guid.NewGuid(), 400, DateTime.UtcNow, "m", null, errors)
    { }
}

file sealed class ListValidationException : ValidationException
{
    public ListValidationException(ImmutableList<ValidationFailure> validations)
        : base(Guid.NewGuid(), "T", Guid.NewGuid(), 400, DateTime.UtcNow, "m", null, validations)
    { }
}

// A sequence that can be read only once, as a stream or a query on a reader.
file sealed class SinglePass<T> : IEnumerable<T>
{
    private readonly IEnumerable<T> _items;
    private bool _read;

    public SinglePass(IEnumerable<T> items)
    {
        _items = items;
    }

    public IEnumerator<T> GetEnumerator()
    {
        if (_read)
        {
            throw new InvalidOperationException("The sequence was already read.");
        }

        _read = true;

        return _items.GetEnumerator();
    }

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}

// The optional-metadata constructor of every exception: a value that the caller gives is kept, a value that the
// caller leaves out takes the default of the exception.
public sealed class OptionalMetadataCtorTests
{
    private static readonly Guid _id = Guid.NewGuid();
    private static readonly Guid _code = Guid.NewGuid();
    private static readonly DateTime _occurredAt = new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc);

    public static TheoryData<string> Kinds => new TheoryData<string>
    {
        "Domain",
        "Exist",
        "NotFound",
        "Error",
        "Validation",
    };

    private static DomainException Build(
        string kind,
        Guid? id = null,
        string? type = null,
        Guid? code = null,
        int? httpCode = null,
        DateTime? occurredAt = null
    ) => kind switch
    {
        "Domain" => new AnyDomainException(id, type, code, httpCode, occurredAt),
        "Exist" => new AnyExistException(id, type, code, httpCode, occurredAt),
        "NotFound" => new AnyNotFoundException(id, type, code, httpCode, occurredAt),
        "Error" => new AnyErrorException(id, type, code, httpCode, occurredAt),
        "Validation" => new AnyValidationException(id, type, code, httpCode, occurredAt),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
    };

    private static string DefaultType(string kind) => kind switch
    {
        "Domain" => DomainExceptionDefaults.AGGREGATE_TYPE,
        "Exist" => ExistExceptionDefaults.AGGREGATE_TYPE,
        "NotFound" => NotFoundExceptionDefaults.AGGREGATE_TYPE,
        "Error" => ErrorExceptionDefaults.AGGREGATE_TYPE,
        "Validation" => ValidationExceptionDefaults.AGGREGATE_TYPE,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
    };

    [Theory]
    [MemberData(nameof(Kinds))]
    public void Ctor_WithEveryValueSupplied_KeepsEachOne(string kind)
    {
        DomainException exception = Build(kind, _id, "Shop.Orders.OrderRejected", _code, 418, _occurredAt);

        Assert.Equal(_id, exception.AggregateId);
        Assert.Equal("Shop.Orders.OrderRejected", exception.AggregateType);
        Assert.Equal(_code, exception.AggregateCode);
        Assert.Equal(418, exception.AggregateHttpCode);
        Assert.Equal(_occurredAt, exception.AggregateOccurredAt);
        Assert.StartsWith($"{_id}/OrderRejected", exception.Message);
    }

    // A type with no text is no type: the exception keeps its default, and the message uses the default's short name.
    [Theory]
    [MemberData(nameof(Kinds))]
    public void Ctor_WithATypeWithoutText_KeepsTheDefaultType(string kind)
    {
        foreach (string type in new string[] { "", "   " })
        {
            DomainException exception = Build(kind, _id, type);

            Assert.Equal(DefaultType(kind), exception.AggregateType);
            Assert.StartsWith($"{_id}/{kind}Exception", exception.Message);
        }
    }

    // The default timestamp is a UTC clock, so it compares with other UTC values without a conversion.
    [Theory]
    [MemberData(nameof(Kinds))]
    public void Ctor_WithNoTimestamp_TakesTheUtcNow(string kind)
    {
        DateTime before = DateTime.UtcNow;

        DomainException exception = Build(kind);

        Assert.Equal(DateTimeKind.Utc, exception.AggregateOccurredAt.Kind);
        Assert.InRange(exception.AggregateOccurredAt, before, DateTime.UtcNow);
    }

    // The message shows the short name as Type.Name does: the namespace, the declaring type of a nested type and the
    // generic arguments of a Type.FullName do not show.
    [Theory]
    [InlineData("Shop.Errors+OrderNotFound", "OrderNotFound")]
    [InlineData("Shop.NotFound`1[[System.Int32, System.Private.CoreLib]]", "NotFound`1")]
    [InlineData("Widget", "Widget")]
    public void Message_WithATypeFullName_ShowsTheShortName(string type, string shortName)
    {
        DomainException exception = Build("Domain", _id, type);

        Assert.Equal($"{_id}/{shortName}", exception.Message);
        Assert.Equal(type, exception.AggregateType);
    }

    [Fact]
    public void Message_WithARealTypeFullName_MatchesTypeName()
    {
        Type type = typeof(Dictionary<string, List<int>>.Enumerator);

        DomainException exception = Build("Domain", _id, type.FullName);

        Assert.Equal($"{_id}/{type.Name}", exception.Message);
    }

    // The explicit constructor hands the message to System.Exception as it is: no id, no type, no arrow.
    [Fact]
    public void Message_FromTheExplicitCtorOfEveryException_IsRaw()
    {
        Assert.Equal("raw", new RawExistException("raw").Message);
        Assert.Equal("raw", new RawNotFoundException("raw").Message);
        Assert.Equal("raw", new RawErrorException("raw").Message);
        Assert.Equal("raw", new RawValidationException("raw").Message);
    }

    // A sequence that can be read only once gives the same errors to the message and to the list.
    [Fact]
    public void ErrorCtor_WithASinglePassSequence_ReadsItOnce()
    {
        AnyErrorException exception = new AnyErrorException(new SinglePass<string>(new string[] { "a", "b" }));

        Assert.Equal(new string[] { "a", "b" }, exception.Errors.ToArray());
        Assert.EndsWith("=> a; b", exception.Message);
    }

    [Fact]
    public void ValidationCtor_WithASinglePassSequence_ReadsItOnce()
    {
        AnyValidationException exception = new AnyValidationException(
            new SinglePass<ValidationFailure>(
                new ValidationFailure[] { new ValidationFailure("Name", "is required") }));

        Assert.Single(exception.Validations);
        Assert.EndsWith("=> Name: is required", exception.Message);
    }

    // A lazy sequence is read once too: a query that counts its reads runs one time.
    [Fact]
    public void ErrorCtor_WithALazySequence_RunsItOnce()
    {
        int reads = 0;
        IEnumerable<string> errors = new string[] { "a" }.Select(e =>
        {
            reads++;

            return e;
        });

        _ = new AnyErrorException(errors);

        Assert.Equal(1, reads);
    }

    // A transport never fails to rebuild an exception: a null list from the wire becomes an empty one.
    [Fact]
    public void FullErrorCtor_WithANullList_GivesAnEmptyList()
        => Assert.Empty(new ListErrorException(null!).Errors);

    [Fact]
    public void FullValidationCtor_WithANullList_GivesAnEmptyList()
        => Assert.Empty(new ListValidationException(null!).Validations);

    // A blank error stays in the list but adds nothing to the message.
    [Fact]
    public void ErrorCtor_WithBlankErrors_LeavesThemOutOfTheMessage()
    {
        AnyErrorException exception = new AnyErrorException(new string[] { "out of stock", "", "  " });

        Assert.Equal(3, exception.Errors.Count);
        Assert.Equal($"{exception.AggregateId}/ErrorException => out of stock", exception.Message);
    }

    [Fact]
    public void ErrorCtor_WithOnlyBlankErrors_HasNoArrow()
    {
        AnyErrorException exception = new AnyErrorException(new string[] { "", "" });

        Assert.Equal($"{exception.AggregateId}/ErrorException", exception.Message);
    }

    [Fact]
    public void ErrorCtor_WithANullList_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>("errors", () => new AnyErrorException((IEnumerable<string>)null!));

    [Fact]
    public void ErrorCtor_WithANullError_ThrowsArgumentException()
        => Assert.Throws<ArgumentException>("errors", () => new AnyErrorException(new string[] { "a", null! }));

    [Fact]
    public void ValidationCtor_WithANullList_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(
            "validations",
            () => new AnyValidationException((IEnumerable<ValidationFailure>)null!));

    [Fact]
    public void ValidationCtor_WithANullFailure_ThrowsArgumentException()
        => Assert.Throws<ArgumentException>(
            "validations",
            () => new AnyValidationException(new ValidationFailure[] { null! }));
}
