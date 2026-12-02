using System.Collections.Immutable;
using FluentValidation.Results;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace Shop.Orders.Domain.PlacedAt;

internal sealed class OrderPlacedAtValidationException : DateTimeUtcValueObjectValidationException
{
    public OrderPlacedAtValidationException(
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
    public OrderPlacedAtValidationException(
        IEnumerable<ValidationFailure> validations,
        Exception? innerException = null
    ) : base(
        null,
        typeof(OrderPlacedAtValidationException).FullName ?? typeof(OrderPlacedAtValidationException).Name,
        new Guid("01a237e7-1d04-7144-a914-97e4a9e04734"),
        null,
        null,
        null,
        innerException,
        validations
    )
    { }
}
