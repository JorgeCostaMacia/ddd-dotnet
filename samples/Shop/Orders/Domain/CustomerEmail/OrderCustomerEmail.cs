using FluentValidation;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace Shop.Orders.Domain.CustomerEmail;

// The buyer's email: EmailValueObject checks the format, and this type adds the length the store keeps.
internal sealed record OrderCustomerEmail : EmailValueObject
{
    // Hydrates: raw assignment, no conversion, no validation. ORMs and deserializers use it.
    public OrderCustomerEmail(string value) : base(value) { }

    // Converts through Convert, unvalidated: the aggregate's From builds its parts with it.
    public static new OrderCustomerEmail From(string value) => new OrderCustomerEmail(Convert(value));

    public static new OrderCustomerEmail? FromOrNull(string? value) => value is null ? null : From(value);

    // Validates: nothing invalid escapes it.
    public static new OrderCustomerEmail Create(string value)
    {
        OrderCustomerEmail vo = From(value);
        vo.Validate();

        return vo;
    }

    public static new OrderCustomerEmail? CreateOrNull(string? value)
    {
        OrderCustomerEmail? vo = FromOrNull(value);
        vo?.Validate();

        return vo;
    }

    private void Validate() => OrderCustomerEmailValidator.Create().ValidateAndThrow(this);
}
