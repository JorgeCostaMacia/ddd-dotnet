using FluentValidation;
using JorgeCostaMacia.DDD.Aggregate.Domain;
using Shop.Orders.Domain.CustomerEmail;
using Shop.Orders.Domain.Note;
using Shop.Orders.Domain.PlacedAt;
using Shop.Orders.Domain.Quantity;
using Shop.Orders.Domain.Reference;

namespace Shop.Orders.Domain;

// The aggregate root: a class, because it has an identity. Aggregate collects its events.
internal sealed class Order : Aggregate
{
    public Guid Id { get; init; }

    public OrderReference Reference { get; init; }

    public OrderCustomerEmail CustomerEmail { get; set; }

    public OrderQuantity Quantity { get; set; }

    public OrderNote? Note { get; set; }

    public OrderPlacedAt PlacedAt { get; init; }

    // Hydrates from parts that already exist.
    public Order(
        Guid id,
        OrderReference reference,
        OrderCustomerEmail customerEmail,
        OrderQuantity quantity,
        OrderNote? note,
        OrderPlacedAt placedAt)
    {
        Id = id;
        Reference = reference;
        CustomerEmail = customerEmail;
        Quantity = quantity;
        Note = note;
        PlacedAt = placedAt;
    }

    // From cascades: every part through its own From or FromOrNull. Nothing is validated, so nothing throws yet.
    public static Order From(
        Guid id,
        string reference,
        string customerEmail,
        int quantity,
        string? note,
        DateTime placedAt)
        => new Order(
            id,
            OrderReference.From(reference),
            OrderCustomerEmail.From(customerEmail),
            OrderQuantity.From(quantity),
            OrderNote.FromOrNull(note),
            OrderPlacedAt.From(placedAt));

    // Create seals: one validation of the whole order, one exception with every failure.
    public static Order Create(
        Guid id,
        string reference,
        string customerEmail,
        int quantity,
        string? note,
        DateTime placedAt)
    {
        Order aggregate = From(
            id,
            reference,
            customerEmail,
            quantity,
            note,
            placedAt);
        aggregate.Validate();

        return aggregate;
    }

    private void Validate() => OrderValidator.Create().ValidateAndThrow(this);
}
