using FluentValidation;
using FluentValidation.Results;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace Shop.Orders.Domain.PlacedAt;

internal sealed class OrderPlacedAtValidator : AbstractValidator<OrderPlacedAt>
{
    // The base's checks always run; the field's own rule comes after them.
    public OrderPlacedAtValidator(IValidator<DateTimeUtcValueObject> validator)
    {
        Include(validator);

        // A bound on "now" is read when the validator is built: build one for each validation, never cache it.
        RuleFor(v => v.Value)
            .LessThanOrEqualTo(DateTime.UtcNow);
    }

    public static OrderPlacedAtValidator Create()
        => new OrderPlacedAtValidator(DateTimeUtcValueObjectValidator.Create());

    protected override void RaiseValidationException(
        ValidationContext<OrderPlacedAt> context,
        ValidationResult result
    ) => throw new OrderPlacedAtValidationException(result.Errors);
}
