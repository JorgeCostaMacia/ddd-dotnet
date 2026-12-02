using JorgeCostaMacia.DDD.Exception.Domain;

namespace Shop.Orders.Domain;

internal sealed class OrderExistException : ExistException
{
    public OrderExistException(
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
    public OrderExistException(
        Guid orderId,
        Exception? innerException = null
    ) : base(
        null,
        typeof(OrderExistException).FullName ?? typeof(OrderExistException).Name,
        new Guid("01a237e7-1d07-7720-a124-442d7189e0f4"),
        null,
        null,
        $"Order {orderId} already exists.",
        innerException
    )
    { }
}
