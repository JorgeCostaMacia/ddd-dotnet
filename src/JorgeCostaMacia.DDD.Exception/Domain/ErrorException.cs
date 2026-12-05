using System.Collections.Immutable;

namespace JorgeCostaMacia.DDD.Exception.Domain;

/// <summary>
/// Represents a domain exception that encapsulates one or more general error messages.
/// Typically used for aggregated, business, or service-level domain errors
/// that are not related to validation constraints.
/// </summary>
/// <remarks>
/// <para>
/// Inherit from this class for exceptions that need to capture multiple generic
/// or business logic errors occurring during domain or application operations.
/// </para>
///
/// <para>Properties include:</para>
/// <list type="bullet">
///    <item><description><see cref="Errors"/>: Immutable list of string messages that describe the
///    errors.</description></item>
///    <item><description>Inherited metadata from <see cref="DomainException"/>:
///    <see cref="DomainException.AggregateId"/>, <see cref="DomainException.AggregateType"/>,
///    <see cref="DomainException.AggregateCode"/>, <see cref="DomainException.AggregateHttpCode"/>, and
///    <see cref="DomainException.AggregateOccurredAt"/>.</description></item>
/// </list>
///
/// <para>
/// Constructors allow automatic formatting of the exception message to include
/// all error messages using the semi-colon (;) separator, as well as optional automatic generation of metadata
/// such as IDs, timestamps, and HTTP codes, leveraging the <see cref="DomainExceptionDefaults"/> and
/// <see cref="ErrorExceptionDefaults"/> classes.
/// </para>
/// </remarks>
public abstract class ErrorException : DomainException
{
    /// <summary>
    /// Immutable list of error messages describing the reasons for this exception.
    /// </summary>
    /// <remarks>Never <see langword="null"/>: a null list given to the full constructor becomes an empty list. An empty
    /// list means that the exception carries no detail, not that nothing failed: the exception itself is the error.
    /// Read <c>Count</c> to know whether there is detail.</remarks>
    public ImmutableList<string> Errors { get; init; }

    /// <summary>
    /// Constructor with explicit metadata and error messages.
    /// </summary>
    /// <param name="aggregateId">Unique identifier of this exception instance.</param>
    /// <param name="aggregateType">Full type name of the exception.</param>
    /// <param name="aggregateCode">Unique code representing the specific domain error.</param>
    /// <param name="aggregateHttpCode">HTTP status code associated with this error.</param>
    /// <param name="aggregateOccurredAt">Timestamp of when this exception occurred.</param>
    /// <param name="message">Optional exception message passed to the base <see cref="System.Exception"/>.</param>
    /// <param name="innerException">Inner exception, if any.</param>
    /// <param name="errors">Immutable list of error messages to be stored in the <see cref="Errors"/> property, as
    /// given; <see langword="null"/> becomes an empty list, so a transport never fails to rebuild the
    /// exception.</param>
    protected ErrorException(
        Guid aggregateId,
        string aggregateType,
        Guid aggregateCode,
        int aggregateHttpCode,
        DateTime aggregateOccurredAt,
        string? message,
        System.Exception? innerException,
        ImmutableList<string> errors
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
        Errors = errors ?? ImmutableList<string>.Empty;
    }

    /// <summary>
    /// Constructor with optional metadata, automatically generating IDs and formatting the message
    /// from the provided list of errors.
    /// </summary>
    /// <param name="aggregateId">Optional unique identifier of this exception instance. Defaults to a new GUID using
    /// <see cref="Guid.CreateVersion7()"/> if null.</param>
    /// <param name="aggregateType">Optional full type name of the exception. Defaults to the constant
    /// <see cref="ErrorExceptionDefaults.AGGREGATE_TYPE"/> if null.</param>
    /// <param name="aggregateCode">Optional unique code representing the specific domain error. Defaults to the
    /// constant <see cref="ErrorExceptionDefaults.AGGREGATE_CODE"/> if null.</param>
    /// <param name="aggregateHttpCode">Optional HTTP status code associated with this error. Defaults to the constant
    /// <see cref="ErrorExceptionDefaults.AGGREGATE_HTTP_CODE"/> (400) if null.</param>
    /// <param name="aggregateOccurredAt">Optional timestamp of when this exception occurred. Defaults to
    /// <see cref="DateTime.UtcNow"/> if null.</param>
    /// <param name="message">Optional exception message. If it is null, empty or whitespace, the message is generated
    /// by joining the elements in the <paramref name="errors"/> list with a semicolon (;).</param>
    /// <param name="innerException">Inner exception, if any.</param>
    /// <param name="errors">List of error messages used to initialize the <see cref="Errors"/> property and format the
    /// exception message. It is read once; a null list throws <see cref="ArgumentNullException"/>, and a null element
    /// throws <see cref="ArgumentException"/>.</param>
    protected ErrorException(
        Guid? aggregateId,
        string? aggregateType,
        Guid? aggregateCode,
        int? aggregateHttpCode,
        DateTime? aggregateOccurredAt,
        string? message,
        System.Exception? innerException,
        IEnumerable<string> errors
    ) : this(
        aggregateId,
        aggregateType,
        aggregateCode,
        aggregateHttpCode,
        aggregateOccurredAt,
        message,
        innerException,
        Materialize(errors)
    )
    { }

    /// <summary>
    /// Applies the defaults and builds the message from the error list, which the public path has already read once.
    /// </summary>
    private ErrorException(
        Guid? aggregateId,
        string? aggregateType,
        Guid? aggregateCode,
        int? aggregateHttpCode,
        DateTime? aggregateOccurredAt,
        string? message,
        System.Exception? innerException,
        ImmutableList<string> errors
    ) : base(
        aggregateId,
        string.IsNullOrWhiteSpace(aggregateType) ? ErrorExceptionDefaults.AGGREGATE_TYPE : aggregateType,
        aggregateCode ?? ErrorExceptionDefaults.AGGREGATE_CODE,
        aggregateHttpCode ?? ErrorExceptionDefaults.AGGREGATE_HTTP_CODE,
        aggregateOccurredAt,
        Describe(message, errors),
        innerException
    )
    {
        Errors = errors;
    }

    /// <summary>
    /// Reads <paramref name="errors"/> once into an immutable list, so a lazy or single-pass sequence gives the same
    /// errors to the message and to <see cref="Errors"/>.
    /// </summary>
    /// <param name="errors">The error messages.</param>
    /// <returns>The error messages as an immutable list.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="errors"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when an error message is null.</exception>
    private static ImmutableList<string> Materialize(IEnumerable<string> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        ImmutableList<string> list = errors.ToImmutableList();

        return list.Contains(null!)
            ? throw new ArgumentException("An error message is null.", nameof(errors))
            : list;
    }

    /// <summary>
    /// Gives the message of the exception: <paramref name="message"/> when it has text, otherwise the
    /// <paramref name="errors"/> that have text, joined with semicolons. A blank error stays in
    /// <see cref="Errors"/> but adds nothing to the message.
    /// </summary>
    /// <param name="message">The message that the caller gave, or <see langword="null"/>.</param>
    /// <param name="errors">The error messages to join when the message has no text.</param>
    /// <returns>The message of the exception.</returns>
    private static string Describe(
        string? message,
        IEnumerable<string> errors
    ) => string.IsNullOrWhiteSpace(message)
        ? string.Join("; ", errors.Where(e => !string.IsNullOrWhiteSpace(e)))
        : message;
}
