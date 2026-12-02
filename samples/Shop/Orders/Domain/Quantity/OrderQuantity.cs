using FluentValidation;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace Shop.Orders.Domain.Quantity;

// The units ordered: IntValueObject checks nothing, so the range is this type's own rule.
internal sealed record OrderQuantity : IntValueObject
{
    // Hydrates: raw assignment, no conversion, no validation. ORMs and deserializers use it.
    public OrderQuantity(int value) : base(value) { }

    // Converts through Convert, unvalidated: the aggregate's From builds its parts with it.
    public static new OrderQuantity From(int value) => new OrderQuantity(Convert(value));

    public static new OrderQuantity? FromOrNull(int? value) => value is null ? null : From(value.Value);

    // Validates: nothing invalid escapes it.
    public static new OrderQuantity Create(int value)
    {
        OrderQuantity vo = From(value);
        vo.Validate();

        return vo;
    }

    public static new OrderQuantity? CreateOrNull(int? value)
    {
        OrderQuantity? vo = FromOrNull(value);
        vo?.Validate();

        return vo;
    }

    private void Validate() => OrderQuantityValidator.Create().ValidateAndThrow(this);
}
