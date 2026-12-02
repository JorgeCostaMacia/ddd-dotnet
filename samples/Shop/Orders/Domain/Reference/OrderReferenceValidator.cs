using FluentValidation;
using FluentValidation.Results;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace Shop.Orders.Domain.Reference;

internal sealed class OrderReferenceValidator : AbstractValidator<OrderReference>
{
    // The base's checks always run; the field's own rule comes after them.
    public OrderReferenceValidator(IValidator<StringValueObject> validator)
    {
        Include(validator);

        RuleFor(v => v.Value)
            .NotEmpty()
            .MaximumLength(20);
    }

    public static OrderReferenceValidator Create()
        => new OrderReferenceValidator(StringValueObjectValidator.Create());

    protected override void RaiseValidationException(
        ValidationContext<OrderReference> context,
        ValidationResult result
    ) => throw new OrderReferenceValidationException(result.Errors);
}
