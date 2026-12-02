using JorgeCostaMacia.DDD.Exception.Domain;

namespace Shop.Orders.Domain;

internal sealed class OrderNotFoundException : NotFoundException
{
    public OrderNotFoundException(
        Guid aggregateId,
        string aggregateType,
        Guid aggregateCode,
        int aggregateHttpCode,
        DateTime aggregateOccurredAt,
        string? message,
        Exception? innerException
    ) : base(
        aggregateId,
        aggregateType,
        aggregateCode,
        aggregateHttpCode,
        aggregateOccurredAt,
        message,
        innerException
    )
    { }

    // The code is a UUIDv7 minted for this type alone: it traces every occurrence, whatever the message says.
    public OrderNotFoundException(
        Guid orderId,
        Exception? innerException = null
    ) : base(
        null,
        typeof(OrderNotFoundException).FullName ?? typeof(OrderNotFoundException).Name,
        new Guid("01a237e7-1d06-7174-a359-dcfd2a59b3c1"),
        null,
        null,
        $"Order {orderId} was not found.",
        innerException
    )
    { }
}
