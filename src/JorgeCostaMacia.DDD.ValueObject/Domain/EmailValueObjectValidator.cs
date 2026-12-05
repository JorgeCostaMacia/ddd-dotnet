using System.Net.Mail;
using FluentValidation;
using FluentValidation.Results;

namespace JorgeCostaMacia.DDD.ValueObject.Domain;

/// <summary>
/// A concrete FluentValidation validator class for the <see cref="EmailValueObject"/>.
/// </summary>
/// <remarks>
/// <para>
/// This validator accepts a single email address as the standard defines it, and nothing around it.
/// FluentValidation's <c>EmailAddress</c> rule is not used: it only checks for one <c>@</c> that is neither first nor
/// last, so <c>"a b@c.com"</c>, <c>"Name &lt;a@b.com&gt;"</c> or <c>"a..b@c.com"</c> pass. That naivety is deliberate
/// for a
/// form backed by a confirmation email; a Value Object has no such flow behind it. The address is parsed with
/// <see cref="MailAddress"/> instead, and the text has to equal the address it parsed to: on its own,
/// <see cref="MailAddress.TryCreate(string, out MailAddress)"/> reads <c>"a b@c.com"</c> as the display name <c>a</c>
/// plus <c>b@c.com</c>, and a comma list as one of its addresses.
/// </para>
/// <para>
/// The base takes every address the standard does, the rare ones included: a dotless domain (<c>a@localhost</c>),
/// an IP literal, a quoted local part, a non-ASCII domain. It also keeps the case as it arrived. A derived Value
/// Object that needs a narrower rule (an address deliverable on the internet, a fixed domain) or a normalized one
/// (lower case, to compare) adds it.
/// </para>
/// <list type="bullet">
///     <item><description>
///         <b>Inherited Validation:</b> Includes all base validation rules defined in the injected
///         <see cref="IValidator{T}"/> for the <see cref="StringValueObject"/>.
///     </description></item>
///     <item><description>
///         <b>Not Empty:</b> Ensures the email value is not null or empty.
///     </description></item>
///     <item><description>
///         <b>Email Format Check:</b> Ensures the string parses as one email address and is exactly that address.
///     </description></item>
///     <item><description>
///         <b>The limits of the standard,</b> which <see cref="MailAddress"/> does not check: at most 254
///         characters, a local part of at most 64 that does not end in a dot (unless quoted), and a domain that is
///         an IP literal or labels of 1 to 63 letters (any script), digits and hyphens, with no hyphen at either end
///         and no dot at the end.
///     </description></item>
/// </list>
/// </remarks>
public class EmailValueObjectValidator : AbstractValidator<EmailValueObject>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EmailValueObjectValidator"/> class and defines the validation
    /// rules.
    /// </summary>
    /// <param name="validator">The specific validator for <see cref="StringValueObject"/> used to inherit base
    /// validation rules.</param>
    public EmailValueObjectValidator(IValidator<StringValueObject> validator)
    {
        Include(validator);

        RuleFor(v => v.Value)
            .NotEmpty()
            .Must(v => MailAddress.TryCreate(v, out MailAddress? address) && address.Address == v)
            .WithErrorCode("EmailValidator")
            .WithMessage("{PropertyName} must be an email");

        RuleFor(v => v.Value)
            .Must(v => v is null || v.Length <= 254)
            .WithErrorCode("EmailLengthValidator")
            .WithMessage("{PropertyName} must have at most 254 characters");

        RuleFor(v => v.Value)
            .Must(HasAValidLocalPart)
            .WithErrorCode("EmailLocalPartValidator")
            .WithMessage("{PropertyName} must have a local part of at most 64 characters that does not end in a dot");

        RuleFor(v => v.Value)
            .Must(HasAValidDomain)
            .WithErrorCode("EmailDomainValidator")
            .WithMessage(
                "{PropertyName} must have a domain of labels made of letters, digits and hyphens, with no hyphen at "
                + "either end of a label and no dot at the end");
    }

    /// <summary>
    /// Checks the local part (the text before the last <c>@</c>): at most 64 characters, and, unless it is quoted,
    /// no dot at the end. A value without an <c>@</c> passes: the email rule reports it.
    /// </summary>
    /// <param name="value">The address to check.</param>
    /// <returns><see langword="true"/> when the local part is valid or absent.</returns>
    private static bool HasAValidLocalPart(string? value)
    {
        int at = value?.LastIndexOf('@') ?? -1;

        if (at < 0)
        {
            return true;
        }

        string local = value![..at];

        return local.Length <= 64 && (local.StartsWith('"') || !local.EndsWith('.'));
    }

    /// <summary>
    /// Checks the domain (the text after the last <c>@</c>): an IP literal in brackets passes; otherwise no dot at
    /// the end, and each label has 1 to 63 letters (any script), digits or hyphens, with no hyphen at either end.
    /// A value without an <c>@</c> passes: the email rule reports it.
    /// </summary>
    /// <param name="value">The address to check.</param>
    /// <returns><see langword="true"/> when the domain is valid or absent.</returns>
    private static bool HasAValidDomain(string? value)
    {
        int at = value?.LastIndexOf('@') ?? -1;

        if (at < 0)
        {
            return true;
        }

        string domain = value![(at + 1)..];

        if (domain.StartsWith('[') && domain.EndsWith(']'))
        {
            return true;
        }

        return domain
            .Split('.')
            .All(label => label.Length is > 0 and <= 63
                && !label.StartsWith('-')
                && !label.EndsWith('-')
                && label.All(c => char.IsLetterOrDigit(c) || c == '-'));
    }

    /// <summary>
    /// Fabricates a self-contained, ready-to-use instance of the validator, chaining the
    /// <c>Create</c> factories of the validators it composes.
    /// </summary>
    /// <returns>A new <see cref="EmailValueObjectValidator"/> instance.</returns>
    public static EmailValueObjectValidator Create()
        => new EmailValueObjectValidator(StringValueObjectValidator.Create());

    /// <summary>
    /// Overrides the default FluentValidation exception mechanism to throw a custom domain exception
    /// (<see cref="EmailValueObjectValidationException"/>) upon validation failure.
    /// </summary>
    /// <param name="context">The validation context containing the instance being validated.</param>
    /// <param name="result">The result object containing the list of validation failures.</param>
    /// <exception cref="EmailValueObjectValidationException">Thrown when the validation fails, encapsulating the
    /// <see cref="ValidationResult.Errors"/>.</exception>
    protected override void RaiseValidationException(
        ValidationContext<EmailValueObject> context,
        ValidationResult result
    ) => throw new EmailValueObjectValidationException(result.Errors);
}
