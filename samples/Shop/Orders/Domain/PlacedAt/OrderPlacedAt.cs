using FluentValidation;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace Shop.Orders.Domain.PlacedAt;

// When the order was placed: an instant in UTC, kept to the microsecond like the store keeps it.
internal sealed record OrderPlacedAt : DateTimeUtcValueObject
{
    // Hydrates: raw assignment, no conversion, no validation. ORMs and deserializers use it.
    public OrderPlacedAt(DateTime value) : base(value) { }

    // Converts through Convert, unvalidated: the aggregate's From builds its parts with it.
    public static new OrderPlacedAt From(DateTime value) => new OrderPlacedAt(Convert(value));

    public static new OrderPlacedAt? FromOrNull(DateTime? value) => value is null ? null : From(value.Value);

    // Validates: nothing invalid escapes it.
    public static new OrderPlacedAt Create(DateTime value)
    {
        OrderPlacedAt vo = From(value);
        vo.Validate();

        return vo;
    }

    public static new OrderPlacedAt? CreateOrNull(DateTime? value)
    {
        OrderPlacedAt? vo = FromOrNull(value);
        vo?.Validate();

        return vo;
    }

    // Hides the base's Convert: every factory takes the instant to UTC, then to the microsecond.
    private static new DateTime Convert(DateTime value)
    {
        DateTime utc = DateTimeUtcValueObject.Convert(value);

        return new DateTime(utc.Ticks - (utc.Ticks % TimeSpan.TicksPerMicrosecond), utc.Kind);
    }

    private void Validate() => OrderPlacedAtValidator.Create().ValidateAndThrow(this);
}
