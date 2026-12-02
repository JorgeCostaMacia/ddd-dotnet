using FluentValidation;
using FluentValidation.Results;
using Shop.Orders.Domain.CustomerEmail;
using Shop.Orders.Domain.Note;
using Shop.Orders.Domain.PlacedAt;
using Shop.Orders.Domain.Quantity;
using Shop.Orders.Domain.Reference;

namespace Shop.Orders.Domain;

internal sealed class OrderValidator : AbstractValidator<Order>
{
    // Composes the validator of each part, then adds the order's own cross-field rule.
    public OrderValidator(
        IValidator<OrderReference> reference,
        IValidator<OrderCustomerEmail> customerEmail,
        IValidator<OrderQuantity> quantity,
        IValidator<OrderNote> note,
        IValidator<OrderPlacedAt> placedAt)
    {
        RuleFor(v => v.Reference)
            .SetValidator(reference);

        RuleFor(v => v.CustomerEmail)
            .SetValidator(customerEmail);

        RuleFor(v => v.Quantity)
            .SetValidator(quantity);

        RuleFor(v => v.Note!)
            .SetValidator(note)
            .When(v => v.Note is not null);

        RuleFor(v => v.PlacedAt)
            .SetValidator(placedAt);

        RuleFor(v => v.Note)
            .NotNull()
            .When(v => v.Quantity.Value > 10)
            .WithMessage("{PropertyName} must explain an order of more than 10 units");
    }

    public static OrderValidator Create()
        => new OrderValidator(
            OrderReferenceValidator.Create(),
            OrderCustomerEmailValidator.Create(),
            OrderQuantityValidator.Create(),
            OrderNoteValidator.Create(),
            OrderPlacedAtValidator.Create());

    protected override void RaiseValidationException(
        ValidationContext<Order> context,
        ValidationResult result
    ) => throw new OrderValidationException(result.Errors);
}
