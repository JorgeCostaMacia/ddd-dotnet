using System.Collections.Immutable;
using FluentValidation.Results;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace Shop.Orders.Domain.Note;

internal sealed class OrderNoteValidationException : StringValueObjectValidationException
{
    public OrderNoteValidationException(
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
    public OrderNoteValidationException(
        IEnumerable<ValidationFailure> validations,
        Exception? innerException = null
    ) : base(
        null,
        typeof(OrderNoteValidationException).FullName ?? typeof(OrderNoteValidationException).Name,
        new Guid("01a237e7-1d03-7452-ad78-e9f64d4e4515"),
        null,
        null,
        null,
        innerException,
        validations
    )
    { }
}
