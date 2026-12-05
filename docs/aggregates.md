# Aggregates, entities and events

`JorgeCostaMacia.DDD.Aggregate` gives `Aggregate`, the base of an aggregate root, which collects the root's domain events. `JorgeCostaMacia.DDD.DomainEvent` gives the `IDomainEvent` marker, and `JorgeCostaMacia.DDD.Entity` gives the `IEntity` marker. The examples on this page are an `Order` aggregate and its `OrderPlacedEvent`.

## The root

The root is a `sealed class` that derives from `Aggregate`: it has an identity, so it is a class, not a record. The fields that change are `set`. The identity and what never changes after creation are `init`.

```csharp
internal sealed class Order : Aggregate
{
    public Guid Id { get; init; }

    public OrderReference Reference { get; init; }

    public OrderCustomerEmail CustomerEmail { get; set; }

    public OrderQuantity Quantity { get; set; }

    public OrderNote? Note { get; set; }

    public OrderPlacedAt PlacedAt { get; init; }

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

    // ... From, Create and Validate
}
```

## From cascades, Create seals

```csharp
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
```

- **`From` builds every part with its own `From` or `FromOrNull`.** Nothing is validated, so nothing throws yet.
- **`Create` validates the whole aggregate once**, and one exception reports every failure. [validation.md](validation.md) has the aggregate's validator.
- **The aggregate never calls a part's `Create`**: the first invalid part would throw alone, and the caller would get its failures one at a time.
- **The factory call follows the property's nullability**: `FromOrNull` for an optional field, `From` for a required one.

## Events

An event is a `record` that implements `IDomainEvent`, named in the past tense after what happened, with the `Event` suffix (`OrderPlacedEvent`, `OrderCancelledEvent`). `IDomainEvent` has no members and knows no transport. A messaging library can extend it, so its own events fit the root's list and the domain still names no transport.

The root collects its events. `Aggregate` implements `IAggregate`, which declares the three members:

| Member | What it does |
| --- | --- |
| `AddEvent(IDomainEvent)` | Adds one event. A null event throws `ArgumentNullException`. |
| `AddEvents(IEnumerable<IDomainEvent>)` | Adds several events. It reads the sequence once. If one event is null, it throws `ArgumentException` and adds none of them. |
| `PullEvents()` | Returns the pending events and clears the list, so each one is published once. |

Whoever saves the root pulls the events **after** the save succeeds. An event of a failed operation never gets out.

```csharp
order.AddEvent(new OrderPlacedEvent(
    order.Id,
    order.Reference,
    order.PlacedAt));

// ... save the order, then:
foreach (IDomainEvent placed in order.PullEvents())
{
    // publish it
}
```

## Entities

`IEntity` marks a type that has an identity and a lifecycle: two entities with the same identity are the same entity, whatever their other values. It has no members and no equality: the type that implements it compares by its identity itself.
