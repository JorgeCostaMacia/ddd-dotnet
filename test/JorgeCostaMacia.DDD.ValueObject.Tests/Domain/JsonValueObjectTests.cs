using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace JorgeCostaMacia.DDD.ValueObject.Tests.Domain;

public sealed class JsonValueObjectTests
{
    [Fact]
    public void Ctor_WithPaddedNonJsonText_HydratesItWithoutNormalizingOrValidating()
        => Assert.Equal("  notjson  ", new JsonValueObject("  notjson  ").Value);

    [Fact]
    public void From_WithAPaddedDocument_TrimsIt()
        => Assert.Equal("{\"a\":1}", JsonValueObject.From("  {\"a\":1}  ").Value);

    [Fact]
    public void From_OnInvalid_DoesNotThrow()
        => Assert.Equal("notjson", JsonValueObject.From("notjson").Value);

    [Fact]
    public void Create_WithAValidDocument_KeepsTheValue()
        => Assert.Equal("{\"a\":1}", JsonValueObject.Create("{\"a\":1}").Value);

    [Fact]
    public void Create_OnInvalid_ThrowsJsonValueObjectValidationException()
        => Assert.Throws<JsonValueObjectValidationException>(() => JsonValueObject.Create("notjson"));
    // The OrNull pair carries the field's optionality: absence in, absence out — never a second
    // policy for invalid input.
    [Fact]
    public void FromOrNull_WithNoValue_ShortCircuitsToNull()
        => Assert.Null(JsonValueObject.FromOrNull(null));

    [Fact]
    public void FromOrNull_WithAValue_MaterializesIt()
        => Assert.Equal("{}", JsonValueObject.FromOrNull("  {}  ")!.Value);

    [Fact]
    public void CreateOrNull_WithNoValue_ShortCircuitsWithoutValidating()
        => Assert.Null(JsonValueObject.CreateOrNull(null));

    [Fact]
    public void CreateOrNull_WithAValue_ReturnsTheValueObject()
        => Assert.Equal("{}", JsonValueObject.CreateOrNull("  {}  ")!.Value);

    // Absence short-circuits, invalidity does not: a supplied value still goes through the rules.
    [Fact]
    public void CreateOrNull_WithAnInvalidValue_StillThrows()
        => Assert.Throws<JsonValueObjectValidationException>(() => JsonValueObject.CreateOrNull("notjson"));
    // A record generates a ToString() that prints the type and its properties; the override replaces
    // it with the bare value, which is what a log line or an interpolated string should show.
    [Fact]
    public void ToString_WithADocument_ShowsTheBareValue()
        => Assert.Equal("{}", JsonValueObject.From("{}").ToString());
}
