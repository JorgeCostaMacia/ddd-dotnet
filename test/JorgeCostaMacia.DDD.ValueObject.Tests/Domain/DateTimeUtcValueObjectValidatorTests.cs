using FluentValidation;
using FluentValidation.Results;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace JorgeCostaMacia.DDD.ValueObject.Tests.Domain;

public sealed class DateTimeUtcValueObjectValidatorTests
{
    [Fact]
    public void Validate_WithADate_Passes()
        => Assert.True(
            DateTimeUtcValueObjectValidator.Create().Validate(
                DateTimeUtcValueObject.From(new DateTime(2020, 6, 15, 0, 0, 0, DateTimeKind.Utc))).IsValid);

    // The base carries no range: the zeros other systems write when they have no date and the open-end sentinel are
    // values of the type. A range is the policy of the Value Object that has it.
    [Theory]
    [InlineData(1, 1, 1)]
    [InlineData(1753, 1, 1)]
    [InlineData(1899, 12, 30)]
    [InlineData(1900, 1, 1)]
    [InlineData(9999, 12, 31)]
    public void Validate_WithADateThatAPolicyWouldReject_Passes(
        int year,
        int month,
        int day
    )
        => Assert.True(
            DateTimeUtcValueObjectValidator.Create().Validate(
                DateTimeUtcValueObject.From(new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc))).IsValid);

    // The range of docs/validation.md, added by a derived validator on top of the base it includes.
    [Theory]
    [InlineData(1, 1, 1, false)]
    [InlineData(1900, 1, 1, false)]
    [InlineData(2020, 6, 15, true)]
    [InlineData(9999, 12, 31, false)]
    public void Validate_WithTheDocumentedRange_RejectsTheZerosAndTheSentinels(
        int year,
        int month,
        int day,
        bool valid
    )
        => Assert.Equal(
            valid,
            new RangedValidator().Validate(
                DateTimeUtcValueObject.From(new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc))).IsValid);

    private sealed class RangedValidator : AbstractValidator<DateTimeUtcValueObject>
    {
        public RangedValidator()
        {
            Include(DateTimeUtcValueObjectValidator.Create());

            RuleFor(v => v.Value)
                .GreaterThan(new DateTime(1900, 1, 1, 0, 0, 0, DateTimeKind.Utc))
                .LessThan(DateTime.UtcNow.Date.AddYears(100).AddDays(1));
        }

        protected override void RaiseValidationException(
            ValidationContext<DateTimeUtcValueObject> context,
            ValidationResult result
        ) => throw new DateTimeUtcValueObjectValidationException(result.Errors);
    }
}
