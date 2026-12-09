using System.Buffers;
using System.Globalization;
using System.Net.Mail;
using System.Text;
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
/// The base takes the addresses of the standard, the rare ones included: a dotless domain (<c>a@localhost</c>), a
/// quoted local part, a non-ASCII domain. The one exception is an IP literal (<c>a@[192.0.2.1]</c>), which it rejects:
/// it skips every check on the domain and can make a mail server deliver to a host of the internal network. It keeps
/// the case as it arrived. A derived Value Object that needs a narrower rule (an address deliverable on the
/// internet, a fixed domain) or a normalized one (lower case, to compare) adds it.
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
///         characters, a local part of at most 64 that does not end in a dot (unless quoted), and a domain of
///         labels of 1 to 63 letters (any script, with its combining marks), digits and hyphens, with no hyphen and
///         no mark at the start, no hyphen at the end and no dot at the end of the domain. An IP literal fails.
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
    /// Checks the domain (the text after the last <c>@</c>): no IP literal, no dot at the end, and each label has 1
    /// to 63 letters (any script), combining marks, digits, hyphens or the joiners ZWJ and ZWNJ, starts with a
    /// letter or a digit and does not end with a hyphen.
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

        return value![(at + 1)..]
            .Split('.')
            .All(label => label.Length is > 0 and <= 63
                && Rune.DecodeFromUtf16(label, out Rune first, out int _) == OperationStatus.Done
                && Rune.IsLetterOrDigit(first)
                && !label.EndsWith('-')
                && label.EnumerateRunes().All(IsALabelCharacter));
    }

    /// <summary>
    /// Tells whether a character can be part of a domain label: a letter or a digit of any script, outside the Basic
    /// Multilingual Plane too, a combining mark (the vowel signs and the virama of Devanagari, Tamil or Bengali are
    /// marks, not letters), a hyphen, or a joiner (ZWNJ, ZWJ). A bracket of an IP literal is none of them, and nor is
    /// a lone surrogate, which <see cref="string.EnumerateRunes"/> gives as the replacement character.
    /// </summary>
    /// <param name="c">The character to check, as a Unicode scalar value.</param>
    /// <returns><see langword="true"/> when the character can be part of a label.</returns>
    private static bool IsALabelCharacter(Rune c)
        => Rune.IsLetterOrDigit(c)
            || c.Value is '-' or 0x200C or 0x200D
            || Rune.GetUnicodeCategory(c) is UnicodeCategory.NonSpacingMark
                or UnicodeCategory.SpacingCombiningMark
                or UnicodeCategory.EnclosingMark;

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
