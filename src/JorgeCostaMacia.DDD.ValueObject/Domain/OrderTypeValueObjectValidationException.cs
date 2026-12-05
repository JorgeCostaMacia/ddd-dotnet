using System.Collections.Immutable;
using FluentValidation.Results;

namespace JorgeCostaMacia.DDD.ValueObject.Domain;

/// <summary>
/// Represents a domain exception thrown when one or more constraints fail validation
/// on an <c>OrderTypeValueObject</c>.
/// </summary>
/// <remarks>
/// <para>
/// This exception inherits from <see cref="StringValueObjectValidationException"/> and is used to signal
/// a violation of the domain's business rules specific to order direction/type (e.g., unsupported 'ASC' or 'DESC'
/// value).
/// It carries the specific validation failures from FluentValidation.
/// </para>
/// <para>
/// Its constructors give it a consistent error code and a self-identifying aggregate type. All three are public:
/// a transport rebuilds it with the full one, and a derived exception calls the one with optional metadata.
/// </para>
/// </remarks>
public class OrderTypeValueObjectValidationException : StringValueObjectValidationException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OrderTypeValueObjectValidationException"/> class with full context
    /// information.
    /// </summary>
    /// <param name="aggregateId">The identifier of this occurrence of the exception.</param>
    /// <param name="aggregateType">The full name of the exception type.</param>
    /// <param name="aggregateCode">A specific code identifying the exception type (a UUIDv7).</param>
    /// <param name="aggregateHttpCode">The recommended HTTP status code for this exception type.</param>
    /// <param name="aggregateOccurredAt">The date and time the exception occurred, kept as given (not converted to
    /// UTC).</param>
    /// <param name="message">A user-friendly description of the error.</param>
    /// <param name="innerException">The exception that is the cause of the current exception, or null.</param>
    /// <param name="validations">A list of specific validation failures associated with the constraint
    /// violation.</param>
    public OrderTypeValueObjectValidationException(
        Guid aggregateId,
        string aggregateType,
        Guid aggregateCode,
        int aggregateHttpCode,
        DateTime aggregateOccurredAt,
        string? message,
        System.Exception? innerException,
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

    /// <summary>
    /// Forwarding constructor with nullable metadata; used by derived value-object exceptions to set their own code and
    /// type.
    /// </summary>
    /// <param name="aggregateId">The identifier of this occurrence of the exception, or null to generate a UUIDv7.
    /// </param>
    /// <param name="aggregateType">The full name of the exception type, or null to use the default.</param>
    /// <param name="aggregateCode">A specific code identifying the exception type, or null to use the default.</param>
    /// <param name="aggregateHttpCode">The recommended HTTP status code for this exception type, or null to use the
    /// default.</param>
    /// <param name="aggregateOccurredAt">The date and time the exception occurred, kept as given, or null to use
    /// <see cref="DateTime.UtcNow"/>.</param>
    /// <param name="message">A user-friendly description of the error, or null to build one from the
    /// validations.</param>
    /// <param name="innerException">The exception that is the cause of the current exception, or null.</param>
    /// <param name="validations">The validation failures that triggered this exception.</param>
    public OrderTypeValueObjectValidationException(
        Guid? aggregateId,
        string? aggregateType,
        Guid? aggregateCode,
        int? aggregateHttpCode,
        DateTime? aggregateOccurredAt,
        string? message,
        System.Exception? innerException,
        IEnumerable<ValidationFailure> validations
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

    /// <summary>
    /// Initializes a new instance of the <see cref="OrderTypeValueObjectValidationException"/> class from the given
    /// validation failures, applying the default error code for this type.
    /// </summary>
    /// <param name="validations">The validation failures that triggered this exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception, or null.</param>
    public OrderTypeValueObjectValidationException(
        IEnumerable<ValidationFailure> validations,
        System.Exception? innerException = null
    ) : base(
        null,
        typeof(OrderTypeValueObjectValidationException).FullName
            ?? typeof(OrderTypeValueObjectValidationException).Name,
        new Guid("01951f42-bb30-7ebe-8bf5-c6ee31b6789a"),
        null,
        null,
        null,
        innerException,
        validations
    )
    { }
}
