using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace JorgeCostaMacia.DDD.ValueObject.Tests.Domain;

public sealed class UriValueObjectTests
{
    private static readonly Uri _uri = new Uri("https://example.com/api/v1?x=1");

    [Fact]
    public void Ctor_WithARelativeUri_HydratesItAsGiven()
        => Assert.Equal(
            "relative/path",
            new UriValueObject(new Uri("relative/path", UriKind.Relative)).Value.OriginalString);

    [Fact]
    public void From_WithAnAbsoluteUri_KeepsTheValue()
        => Assert.Equal(_uri, UriValueObject.From(_uri).Value);

    [Fact]
    public void From_OnInvalid_DoesNotThrow()
        => Assert.Null(UriValueObject.From(null!).Value);

    [Fact]
    public void Create_WithAnAbsoluteUri_KeepsTheValue()
        => Assert.Equal(_uri, UriValueObject.Create(_uri).Value);

    [Fact]
    public void Create_OnRelative_KeepsIt()
        => Assert.Equal(
            "relative/path",
            UriValueObject.Create(new Uri("relative/path", UriKind.Relative)).Value.OriginalString);

    [Fact]
    public void Create_OnNull_ThrowsUriValueObjectValidationException()
        => Assert.Throws<UriValueObjectValidationException>(() => UriValueObject.Create(null!));

    // The base takes any scheme: narrowing it is a derived Value Object's job.
    [Theory]
    [InlineData("https://example.com")]
    [InlineData("ftp://files.example.com/a.txt")]
    [InlineData("mailto:someone@example.com")]
    [InlineData("urn:isbn:0451450523")]
    public void Create_OnAnyAbsoluteScheme_Passes(string value)
        => Assert.Equal(value, UriValueObject.Create(new Uri(value)).Value.OriginalString);

    [Fact]
    public void ImplicitOperator_WithAnAbsoluteUri_ReturnsTheUnderlyingValue()
    {
        Uri value = UriValueObject.Create(_uri);
        Assert.Equal(_uri, value);
    }

    // ToString reads back the text as it arrived, not Uri's normalized form (which would add a trailing slash here).
    [Fact]
    public void ToString_WithAnUnnormalizedUri_ShowsTheOriginalText()
        => Assert.Equal("https://EXAMPLE.com", UriValueObject.From(new Uri("https://EXAMPLE.com")).ToString());

    // Equality is the whole normalized URI: the case of the scheme and host and the escaping do not count.
    [Theory]
    [InlineData("HTTPS://HOST/x", "https://host/x")]
    [InlineData("https://host/%41", "https://host/A")]
    [InlineData("relative/path", "relative/path")]
    public void Equals_WithTheSameNormalizedUri_IsEqualWithTheSameHash(string first, string second)
    {
        UriValueObject a = UriValueObject.From(new Uri(first, UriKind.RelativeOrAbsolute));
        UriValueObject b = UriValueObject.From(new Uri(second, UriKind.RelativeOrAbsolute));

        Assert.Equal(a, b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    // Unlike Uri.Equals, the user information and the fragment count: they are another credential, another route.
    [Theory]
    [InlineData("https://alice:pw@host/x", "https://bob@host/x")]
    [InlineData("https://host/app#/orders", "https://host/app#/users")]
    [InlineData("https://host/x", "https://host/x#top")]
    [InlineData("relative/a", "relative/b")]
    public void Equals_WithAnotherUserOrFragment_IsNotEqual(string first, string second)
        => Assert.NotEqual(
            UriValueObject.From(new Uri(first, UriKind.RelativeOrAbsolute)),
            UriValueObject.From(new Uri(second, UriKind.RelativeOrAbsolute)));

    [Fact]
    public void Equals_WithANullUri_EqualsOnlyANullUri()
    {
        Assert.Equal(new UriValueObject(null!), new UriValueObject(null!));
        Assert.NotEqual(new UriValueObject(null!), UriValueObject.From(_uri));
    }

    // The protected Convert family is the toolbox for derived VOs in consuming contexts —
    // exercised through a derived test type, like a real derived VO would.
    [Fact]
    public void Convert_FromAPaddedString_ParsesTheTrimmedUri()
        => Assert.Equal(_uri, TestUri.Convert("  https://example.com/api/v1?x=1  "));

    [Fact]
    public void Convert_FromString_KeepsARelativeUri()
        => Assert.False(TestUri.Convert("relative/path").IsAbsoluteUri);

    [Fact]
    public void Convert_FromInvalidString_Throws()
        => Assert.Throws<UriFormatException>(() => TestUri.Convert("http://"));

    [Fact]
    public void Equals_WithTheSameInstance_IsTrue()
    {
        UriValueObject value = UriValueObject.From(_uri);

        Assert.True(value.Equals(value));
    }

    [Fact]
    public void Equals_WithNull_IsFalse()
        => Assert.False(UriValueObject.From(_uri).Equals((UriValueObject?)null));

    // The same URI in a derived type is another value: equality includes the type.
    [Fact]
    public void Equals_WithADerivedTypeOfTheSameUri_IsFalse()
    {
        Assert.False(UriValueObject.From(_uri).Equals(new TestUri(_uri)));
        Assert.False(new TestUri(_uri).Equals(UriValueObject.From(_uri)));
    }

    // An empty text is not a URI: .NET would build an empty relative URI from it.
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Convert_FromATextWithoutCharacters_Throws(string value)
        => Assert.Throws<UriFormatException>(() => TestUri.Convert(value));

    // An empty relative URI built in code reaches the validator, which rejects it.
    [Fact]
    public void Create_WithAnEmptyRelativeUri_ThrowsUriValueObjectValidationException()
        => Assert.Throws<UriValueObjectValidationException>(
            () => UriValueObject.Create(new Uri("", UriKind.Relative)));

    public sealed record TestUri : UriValueObject
    {
        public TestUri(Uri value) : base(value) { }

        public static new Uri Convert(string value) => UriValueObject.Convert(value);
    }

    // The OrNull pair carries the field's optionality: absence in, absence out — never a second
    // policy for invalid input.
    [Fact]
    public void FromOrNull_WithNoValue_ShortCircuitsToNull()
        => Assert.Null(UriValueObject.FromOrNull(null));

    [Fact]
    public void FromOrNull_WithAValue_MaterializesIt()
        => Assert.Equal(_uri, UriValueObject.FromOrNull(_uri)!.Value);

    [Fact]
    public void CreateOrNull_WithNoValue_ShortCircuitsWithoutValidating()
        => Assert.Null(UriValueObject.CreateOrNull(null));

    [Fact]
    public void CreateOrNull_WithAValue_ReturnsTheValueObject()
        => Assert.Equal(_uri, UriValueObject.CreateOrNull(_uri)!.Value);

    // The base has no invalid non-null URI to supply: a relative one is as valid as an absolute one.
    [Fact]
    public void CreateOrNull_WithARelativeValue_ReturnsIt()
        => Assert.NotNull(UriValueObject.CreateOrNull(new Uri("relative/path", UriKind.Relative)));
}
