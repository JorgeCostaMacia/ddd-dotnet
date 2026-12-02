using System.Collections.Immutable;
using FluentValidation.Results;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace Shop.Orders.Domain.Reference;

internal sealed class OrderReferenceValidationException : StringValueObjectValidationException
{
    public OrderReferenceValidationException(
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
    public OrderReferenceValidationException(
        IEnumerable<ValidationFailure> validations,
        Exception? innerException = null
    ) : base(
        null,
        typeof(OrderReferenceValidationException).FullName ?? typeof(OrderReferenceValidationException).Name,
        new Guid("01a237e7-1cfe-71ca-921f-e2f358c223e4"),
        null,
        null,
        null,
        innerException,
        validations
    )
    { }
}
