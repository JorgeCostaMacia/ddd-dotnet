using System.Collections.Immutable;
using FluentValidation.Results;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace Shop.Orders.Domain.CustomerEmail;

internal sealed class OrderCustomerEmailValidationException : EmailValueObjectValidationException
{
    public OrderCustomerEmailValidationException(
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
    public OrderCustomerEmailValidationException(
        IEnumerable<ValidationFailure> validations,
        Exception? innerException = null
    ) : base(
        null,
        typeof(OrderCustomerEmailValidationException).FullName ?? typeof(OrderCustomerEmailValidationException).Name,
        new Guid("01a237e7-1d01-7bae-8234-42d5134abcb2"),
        null,
        null,
        null,
        innerException,
        validations
    )
    { }
}
