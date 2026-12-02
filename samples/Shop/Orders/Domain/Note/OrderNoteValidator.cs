using FluentValidation;
using FluentValidation.Results;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace Shop.Orders.Domain.Note;

internal sealed class OrderNoteValidator : AbstractValidator<OrderNote>
{
    // The base's checks always run; the field's own rule comes after them.
    public OrderNoteValidator(IValidator<StringValueObject> validator)
    {
        Include(validator);

        RuleFor(v => v.Value)
            .NotEmpty()
            .MaximumLength(500);
    }

    public static OrderNoteValidator Create()
        => new OrderNoteValidator(StringValueObjectValidator.Create());

    protected override void RaiseValidationException(
        ValidationContext<OrderNote> context,
        ValidationResult result
    ) => throw new OrderNoteValidationException(result.Errors);
}
