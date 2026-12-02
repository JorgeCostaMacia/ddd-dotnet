using FluentValidation;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace Shop.Orders.Domain.Note;

// An optional note: the order holds it as OrderNote?, built with FromOrNull.
internal sealed record OrderNote : StringValueObject
{
    // Hydrates: raw assignment, no conversion, no validation. ORMs and deserializers use it.
    public OrderNote(string value) : base(value) { }

    // Converts through Convert, unvalidated: the aggregate's From builds its parts with it.
    public static new OrderNote From(string value) => new OrderNote(Convert(value));

    public static new OrderNote? FromOrNull(string? value) => value is null ? null : From(value);

    // Validates: nothing invalid escapes it.
    public static new OrderNote Create(string value)
    {
        OrderNote vo = From(value);
        vo.Validate();

        return vo;
    }

    public static new OrderNote? CreateOrNull(string? value)
    {
        OrderNote? vo = FromOrNull(value);
        vo?.Validate();

        return vo;
    }

    private void Validate() => OrderNoteValidator.Create().ValidateAndThrow(this);
}
