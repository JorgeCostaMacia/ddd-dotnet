using FluentValidation;
using FluentValidation.Results;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace Shop.Orders.Domain.CustomerEmail;

internal sealed class OrderCustomerEmailValidator : AbstractValidator<OrderCustomerEmail>
{
    // The base's checks always run; the field's own rule comes after them.
    public OrderCustomerEmailValidator(IValidator<EmailValueObject> validator)
    {
        Include(validator);

        RuleFor(v => v.Value)
            .MaximumLength(254);
    }

    public static OrderCustomerEmailValidator Create()
        => new OrderCustomerEmailValidator(EmailValueObjectValidator.Create());

    protected override void RaiseValidationException(
        ValidationContext<OrderCustomerEmail> context,
        ValidationResult result
    ) => throw new OrderCustomerEmailValidationException(result.Errors);
}
