using System.Collections.Immutable;
using FluentValidation.Results;
using JorgeCostaMacia.DDD.Exception.Domain;

namespace JorgeCostaMacia.DDD.ValueObject.Domain;

/// <summary>
/// Represents a domain exception thrown when one or more constraints fail validation
/// on a <see cref="UuidValueObject"/> or any derived Value Object.
/// </summary>
/// <remarks>
/// <para>
/// This exception inherits from <see cref="ValidationException"/> and is used to signal
/// a violation of the domain's business rules related to GUID/UUID-based Value Objects (e.g., an empty GUID for an
/// identifier whose derived Value Object does not accept it).
/// It carries the specific validation failures from FluentValidation.
/// </para>
/// <para>
/// Its constructors give it a consistent error code and a self-identifying aggregate type. All three are public:
/// a transport rebuilds it with the full one, and a derived exception calls the one with optional metadata.
/// </para>
/// </remarks>
public class UuidValueObjectValidationException : ValidationException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UuidValueObjectValidationException"/> class with full context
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
    public UuidValueObjectValidationException(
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
    public UuidValueObjectValidationException(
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
    /// Initializes a new instance of the <see cref="UuidValueObjectValidationException"/> class from the given
    /// validation failures, applying the default error code for this type.
    /// </summary>
    /// <param name="validations">The validation failures that triggered this exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception, or null.</param>
    public UuidValueObjectValidationException(
        IEnumerable<ValidationFailure> validations,
        System.Exception? innerException = null
    ) : base(
        null,
        typeof(UuidValueObjectValidationException).FullName ?? typeof(UuidValueObjectValidationException).Name,
        new Guid("01951f44-5081-7a24-a1c8-fcd7b5d9f1ed"),
        null,
        null,
        null,
        innerException,
        validations
    )
    { }
}
