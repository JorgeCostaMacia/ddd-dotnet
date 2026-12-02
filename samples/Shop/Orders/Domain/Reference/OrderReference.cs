using FluentValidation;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace Shop.Orders.Domain.Reference;

// The order's reference for people: StringValueObject trims it, and its own rule bounds it.
internal sealed record OrderReference : StringValueObject
{
    // Hydrates: raw assignment, no conversion, no validation. ORMs and deserializers use it.
    public OrderReference(string value) : base(value) { }

    // Converts through Convert, unvalidated: the aggregate's From builds its parts with it.
    public static new OrderReference From(string value) => new OrderReference(Convert(value));

    public static new OrderReference? FromOrNull(string? value) => value is null ? null : From(value);

    // Validates: nothing invalid escapes it.
    public static new OrderReference Create(string value)
    {
        OrderReference vo = From(value);
        vo.Validate();

        return vo;
    }

    public static new OrderReference? CreateOrNull(string? value)
    {
        OrderReference? vo = FromOrNull(value);
        vo?.Validate();

        return vo;
    }

    private void Validate() => OrderReferenceValidator.Create().ValidateAndThrow(this);
}
