using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace JorgeCostaMacia.DDD.ValueObject.Tests.Domain;

public sealed class PageNumberValueObjectTests
{
    [Fact]
    public void Ctor_WithZero_HydratesItWithoutValidating()
        => Assert.Equal(0, new PageNumberValueObject(0).Value);

    [Fact]
    public void From_WithAPositiveNumber_KeepsTheValue()
        => Assert.Equal(5, PageNumberValueObject.From(5).Value);

    [Fact]
    public void From_OnInvalid_DoesNotThrow()
        => Assert.Equal(0, PageNumberValueObject.From(0).Value);

    [Fact]
    public void Create_WithAPositiveNumber_KeepsTheValue()
        => Assert.Equal(5, PageNumberValueObject.Create(5).Value);

    [Fact]
    public void Create_OnInvalid_ThrowsPageNumberValueObjectValidationException()
        => Assert.Throws<PageNumberValueObjectValidationException>(() => PageNumberValueObject.Create(0));
    // The OrNull pair carries the field's optionality: absence in, absence out — never a second
    // policy for invalid input.
    [Fact]
    public void FromOrNull_WithNoValue_ShortCircuitsToNull()
        => Assert.Null(PageNumberValueObject.FromOrNull(null));

    [Fact]
    public void FromOrNull_WithAValue_MaterializesIt()
        => Assert.Equal(1, PageNumberValueObject.FromOrNull(1)!.Value);

    [Fact]
    public void CreateOrNull_WithNoValue_ShortCircuitsWithoutValidating()
        => Assert.Null(PageNumberValueObject.CreateOrNull(null));

    [Fact]
    public void CreateOrNull_WithAValue_ReturnsTheValueObject()
        => Assert.Equal(1, PageNumberValueObject.CreateOrNull(1)!.Value);

    // Absence short-circuits, invalidity does not: a supplied value still goes through the rules.
    [Fact]
    public void CreateOrNull_WithAnInvalidValue_StillThrows()
        => Assert.Throws<PageNumberValueObjectValidationException>(() => PageNumberValueObject.CreateOrNull(0));
    // A record generates a ToString() that prints the type and its properties; the override replaces
    // it with the bare value, which is what a log line or an interpolated string should show.
    [Fact]
    public void ToString_WithAPageNumber_ShowsTheBareValue()
        => Assert.Equal("3", PageNumberValueObject.From(3).ToString());

    // Within bounds against runtime data, so each outcome is pinned: inside the data it is untouched,
    // past it collapses onto the last page, and the boundary itself stays put.
    [Fact]
    public void Within_WhenThePageIsInsideTheData_KeepsIt()
        => Assert.Equal(2, PageNumberValueObject.From(2).Within(7));

    [Fact]
    public void Within_WhenThePageReachedPastTheData_BecomesTheLastPage()
        => Assert.Equal(7, PageNumberValueObject.From(99).Within(7));

    [Fact]
    public void Within_OnTheLastPage_LeavesItAlone()
        => Assert.Equal(7, PageNumberValueObject.From(7).Within(7));

    // With no pages the result is still a page number that the validator accepts: the first page, which skips
    // nothing, so an empty source reads as page 1 of 0.
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Within_OnFewerThanOnePage_IsTheFirstPage(int pages)
    {
        int page = PageNumberValueObject.From(2).Within(pages);

        Assert.Equal(1, page);
        Assert.Equal(1, PageNumberValueObject.Create(page).Value);
    }
}
