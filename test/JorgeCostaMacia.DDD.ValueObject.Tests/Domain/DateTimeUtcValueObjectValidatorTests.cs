using FluentValidation;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace JorgeCostaMacia.DDD.ValueObject.Tests.Domain;

public sealed class DateTimeUtcValueObjectValidatorTests
{
    [Fact]
    public void Validate_WithADateWithinRange_Passes()
        => Assert.True(
            DateTimeUtcValueObjectValidator.Create().Validate(
                DateTimeUtcValueObject.From(new DateTime(2020, 6, 15, 0, 0, 0, DateTimeKind.Utc))).IsValid);

    [Fact]
    public void Validate_WithADateBefore1900_Fails()
        => Assert.False(
            DateTimeUtcValueObjectValidator.Create().Validate(
                DateTimeUtcValueObject.From(new DateTime(1800, 1, 1, 0, 0, 0, DateTimeKind.Utc))).IsValid);

    // The zeros other systems write when they have no date: .NET's default, SQL Server's datetime minimum,
    // Delphi/OLE/Excel's zero and SQL Server's CAST(0 AS datetime).
    [Theory]
    [InlineData(1, 1, 1)]
    [InlineData(1753, 1, 1)]
    [InlineData(1899, 12, 30)]
    [InlineData(1900, 1, 1)]
    public void Validate_WithTheZeroDateOfAnotherSystem_Fails(
        int year,
        int month,
        int day
    )
        => Assert.False(
            DateTimeUtcValueObjectValidator.Create().Validate(
                DateTimeUtcValueObject.From(new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc))).IsValid);

    [Fact]
    public void ValidateAndThrow_WithADateBefore1900_ThrowsTheTypedException()
        => Assert.Throws<DateTimeUtcValueObjectValidationException>(
            () => DateTimeUtcValueObjectValidator.Create().ValidateAndThrow(
                DateTimeUtcValueObject.From(new DateTime(1800, 1, 1, 0, 0, 0, DateTimeKind.Utc))));

    // The floor is strict: midnight on 1900-01-01 is a zero, any later instant of that day is a date.
    [Fact]
    public void Validate_WithADateJustAfterTheFloor_Passes()
        => Assert.True(
            DateTimeUtcValueObjectValidator.Create().Validate(
                DateTimeUtcValueObject.From(new DateTime(1900, 1, 1, 0, 0, 1, DateTimeKind.Utc))).IsValid);

    // The ceiling reads the clock when the validator is built. Each test reads the value first and builds the
    // validator after it, so a midnight in between only moves the ceiling further away.
    [Fact]
    public void Validate_WithADateAtTheMaxBoundary_Passes()
    {
        DateTimeUtcValueObject value = DateTimeUtcValueObject.From(DateTime.UtcNow.Date.AddYears(100));
        DateTimeUtcValueObjectValidator validator = DateTimeUtcValueObjectValidator.Create();

        Assert.True(validator.Validate(value).IsValid);
    }

    // Two days past the ceiling, so that the case still fails when a midnight passes between the two reads.
    [Fact]
    public void Validate_WithADateAfterTheMaxBoundary_Fails()
    {
        DateTimeUtcValueObject value = DateTimeUtcValueObject.From(DateTime.UtcNow.Date.AddYears(100).AddDays(2));
        DateTimeUtcValueObjectValidator validator = DateTimeUtcValueObjectValidator.Create();

        Assert.False(validator.Validate(value).IsValid);
    }

    // The ceiling binds every date: a far-future sentinel does not pass.
    [Fact]
    public void Validate_WithAnOpenEndSentinel_Fails()
        => Assert.False(
            DateTimeUtcValueObjectValidator.Create().Validate(
                DateTimeUtcValueObject.From(new DateTime(9999, 12, 31, 0, 0, 0, DateTimeKind.Utc))).IsValid);
}
