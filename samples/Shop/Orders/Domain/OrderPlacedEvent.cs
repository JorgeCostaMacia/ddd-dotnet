using JorgeCostaMacia.DDD.DomainEvent.Domain;

namespace Shop.Orders.Domain;

// What happened, in the past tense. In a service, the use case builds it and adds it to the order.
internal sealed record OrderPlacedEvent : IDomainEvent
{
    public Guid OrderId { get; init; }

    public string Reference { get; init; }

    public DateTime PlacedAt { get; init; }

    public OrderPlacedEvent(
        Guid orderId,
        string reference,
        DateTime placedAt)
    {
        OrderId = orderId;
        Reference = reference;
        PlacedAt = placedAt;
    }
}
