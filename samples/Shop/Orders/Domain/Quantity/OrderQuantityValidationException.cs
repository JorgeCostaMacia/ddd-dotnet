using System.Collections.Immutable;
using FluentValidation.Results;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace Shop.Orders.Domain.Quantity;

internal sealed class OrderQuantityValidationException : IntValueObjectValidationException
{
    public OrderQuantityValidationException(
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
    public OrderQuantityValidationException(
        IEnumerable<ValidationFailure> validations,
        Exception? innerException = null
    ) : base(
        null,
        typeof(OrderQuantityValidationException).FullName ?? typeof(OrderQuantityValidationException).Name,
        new Guid("01a237e7-1d02-711e-bd89-615f528378bb"),
        null,
        null,
        null,
        innerException,
        validations
    )
    { }
}
