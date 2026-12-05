using System.Collections.Immutable;
using FluentValidation.Results;

namespace JorgeCostaMacia.DDD.Exception.Domain;

/// <summary>
/// Represents a domain exception that occurs due to validation constraints violations.
/// Contains details of all failed validations.
/// </summary>
/// <remarks>
/// <para>
/// Inherit from this class for exceptions that need to capture validation errors,
/// typically using <see cref="ValidationFailure"/> or related validation libraries.
/// </para>
///
/// <para>Properties include:</para>
/// <list type="bullet">
///    <item><description><see cref="Validations"/>: Immutable list of <see cref="ValidationFailure"/> objects that
///    triggered this exception.</description></item>
///    <item><description>Inherited metadata from <see cref="DomainException"/>:
///    <see cref="DomainException.AggregateId"/>, <see cref="DomainException.AggregateType"/>,
///    <see cref="DomainException.AggregateCode"/>, <see cref="DomainException.AggregateHttpCode"/>, and
///    <see cref="DomainException.AggregateOccurredAt"/>.</description></item>
/// </list>
///
/// <para>
/// The optional constructor automatically formats the exception message to include
/// all validation errors, as well as optional automatic generation of metadata
/// such as IDs, timestamps, and HTTP codes, defaulting to <b>400 (Bad Request)</b>.
/// </para>
/// </remarks>
public abstract class ValidationException : DomainException
{
    /// <summary>
    /// Immutable list of validation failures that caused this exception.
    /// Each item typically contains the member name and the error message.
    /// </summary>
    /// <remarks>Never <see langword="null"/>: a null list given to the full constructor becomes an empty list. An empty
    /// list means that the exception carries no detail, not that nothing failed: the exception itself is the error.
    /// Read <c>Count</c> to know whether there is detail.</remarks>
    public ImmutableList<ValidationFailure> Validations { get; init; }

    /// <summary>
    /// Constructor with explicit metadata and validation failures.
    /// Provides full control over all base exception properties and the list of constraints.
    /// </summary>
    /// <param name="aggregateId">Unique identifier of this exception instance. (Required)</param>
    /// <param name="aggregateType">Full type name of the exception. (Required)</param>
    /// <param name="aggregateCode">Unique code representing the specific domain error. (Required)</param>
    /// <param name="aggregateHttpCode">HTTP status code associated with this error (e.g., 400).</param>
    /// <param name="aggregateOccurredAt">Timestamp of when this exception occurred.</param>
    /// <param name="message">Optional exception message passed to the base <see cref="System.Exception"/>.</param>
    /// <param name="innerException">Inner exception, if any.</param>
    /// <param name="validations">Immutable list of validation failures to be stored in the <see cref="Validations"/>
    /// property, as given; <see langword="null"/> becomes an empty list, so a transport never fails to rebuild the
    /// exception.</param>
    protected ValidationException(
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
        innerException
    )
    {
        Validations = validations ?? ImmutableList<ValidationFailure>.Empty;
    }

    /// <summary>
    /// Constructor with optional metadata, automatically generating IDs and formatting the message
    /// from the validation failures, leveraging <see cref="ValidationExceptionDefaults"/>.
    /// </summary>
    /// <param name="aggregateId">Optional unique identifier of this exception instance. Defaults to a new GUID using
    /// <see cref="Guid.CreateVersion7()"/> if null.</param>
    /// <param name="aggregateType">Optional full type name of the exception. Defaults to
    /// <see cref="ValidationExceptionDefaults.AGGREGATE_TYPE"/> if null.</param>
    /// <param name="aggregateCode">Optional unique code representing the specific domain error. Defaults to the fixed
    /// GUID from <see cref="ValidationExceptionDefaults.AGGREGATE_CODE"/> if null.</param>
    /// <param name="aggregateHttpCode">Optional HTTP status code associated with this error. Defaults to 400 (Bad
    /// Request) from <see cref="ValidationExceptionDefaults.AGGREGATE_HTTP_CODE"/> if null.</param>
    /// <param name="aggregateOccurredAt">Optional timestamp of when this exception occurred. Defaults to
    /// <see cref="DateTime.UtcNow"/> if null.</param>
    /// <param name="message">
    /// Optional exception message. If omitted, null, empty or whitespace, the message is generated by concatenating
    /// each validation failure's <see cref="ValidationFailure.PropertyName"/> and
    /// <see cref="ValidationFailure.ErrorMessage"/> (separated by a colon), joining multiple validation failures with
    /// semicolons.
    /// </param>
    /// <param name="innerException">Inner exception, if any.</param>
    /// <param name="validations">List of validation failures used to initialize the <see cref="Validations"/> property
    /// and format the exception message. It is read once; a null list throws <see cref="ArgumentNullException"/>, and
    /// a null failure throws <see cref="ArgumentException"/>.</param>
    protected ValidationException(
        Guid? aggregateId,
        string? aggregateType,
        Guid? aggregateCode,
        int? aggregateHttpCode,
        DateTime? aggregateOccurredAt,
        string? message,
        System.Exception? innerException,
        IEnumerable<ValidationFailure> validations
    ) : this(
        aggregateId,
        aggregateType,
        aggregateCode,
        aggregateHttpCode,
        aggregateOccurredAt,
        message,
        innerException,
        Materialize(validations)
    )
    { }

    /// <summary>
    /// Applies the defaults and builds the message from the failure list, which the public path has already read
    /// once.
    /// </summary>
    private ValidationException(
        Guid? aggregateId,
        string? aggregateType,
        Guid? aggregateCode,
        int? aggregateHttpCode,
        DateTime? aggregateOccurredAt,
        string? message,
        System.Exception? innerException,
        ImmutableList<ValidationFailure> validations
    ) : base(
        aggregateId,
        string.IsNullOrWhiteSpace(aggregateType) ? ValidationExceptionDefaults.AGGREGATE_TYPE : aggregateType,
        aggregateCode ?? ValidationExceptionDefaults.AGGREGATE_CODE,
        aggregateHttpCode ?? ValidationExceptionDefaults.AGGREGATE_HTTP_CODE,
        aggregateOccurredAt,
        Describe(message, validations),
        innerException
    )
    {
        Validations = validations;
    }

    /// <summary>
    /// Reads <paramref name="validations"/> once into an immutable list, so a lazy or single-pass sequence gives the
    /// same failures to the message and to <see cref="Validations"/>.
    /// </summary>
    /// <param name="validations">The validation failures.</param>
    /// <returns>The validation failures as an immutable list.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="validations"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when a validation failure is null.</exception>
    private static ImmutableList<ValidationFailure> Materialize(IEnumerable<ValidationFailure> validations)
    {
        ArgumentNullException.ThrowIfNull(validations);
        ImmutableList<ValidationFailure> list = validations.ToImmutableList();

        return list.Contains(null!)
            ? throw new ArgumentException("A validation failure is null.", nameof(validations))
            : list;
    }

    /// <summary>
    /// Gives the message of the exception: <paramref name="message"/> when it has text, otherwise each failure's
    /// <see cref="ValidationFailure.PropertyName"/> and <see cref="ValidationFailure.ErrorMessage"/>, joined with
    /// semicolons.
    /// </summary>
    /// <param name="message">The message that the caller gave, or <see langword="null"/>.</param>
    /// <param name="validations">The validation failures to describe when the message has no text.</param>
    /// <returns>The message of the exception.</returns>
    private static string Describe(
        string? message,
        IEnumerable<ValidationFailure> validations
    ) => string.IsNullOrWhiteSpace(message)
        ? string.Join("; ", validations.Select(e => e.PropertyName + ": " + e.ErrorMessage))
        : message;
}
