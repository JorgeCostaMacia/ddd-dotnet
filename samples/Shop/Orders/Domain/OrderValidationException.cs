using System.Collections.Immutable;
using FluentValidation.Results;
using JorgeCostaMacia.DDD.Exception.Domain;

namespace Shop.Orders.Domain;

internal sealed class OrderValidationException : ValidationException
{
    public OrderValidationException(
        Guid aggregateId,
        string aggregateType,
        Guid aggregateCode,
        int aggregateHttpCode,
        DateTime aggregateOccurredAt,
        string? message,
        Exception? innerException,
        ImmutableList<ValidationFailure> validations
    ) : base(
        aggregateId,
        aggregateType,
        aggregateCode,
        aggregateHttpCode,
        aggregateOccurredAt,
        message,
        innerException,
        validations
    )
    { }

    // The code is a UUIDv7 minted for this type alone: it traces every occurrence, whatever the message says.
    public OrderValidationException(
        IEnumerable<ValidationFailure> validations,
        Exception? innerException = null
    ) : base(
        null,
        typeof(OrderValidationException).FullName ?? typeof(OrderValidationException).Name,
        new Guid("01a237e7-1d05-7faa-9940-a08aa4b488f7"),
        null,
        null,
        null,
        innerException,
        validations
    )
    { }
}
