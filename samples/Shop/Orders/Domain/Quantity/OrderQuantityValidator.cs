using FluentValidation;
using FluentValidation.Results;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace Shop.Orders.Domain.Quantity;

internal sealed class OrderQuantityValidator : AbstractValidator<OrderQuantity>
{
    // The base's checks always run; the field's own rule comes after them.
    public OrderQuantityValidator(IValidator<IntValueObject> validator)
    {
        Include(validator);

        RuleFor(v => v.Value)
            .GreaterThan(0)
            .LessThanOrEqualTo(100);
    }

    public static OrderQuantityValidator Create()
        => new OrderQuantityValidator(IntValueObjectValidator.Create());

    protected override void RaiseValidationException(
        ValidationContext<OrderQuantity> context,
        ValidationResult result
    ) => throw new OrderQuantityValidationException(result.Errors);
}
