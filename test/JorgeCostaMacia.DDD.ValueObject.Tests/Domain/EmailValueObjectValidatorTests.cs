using FluentValidation;
using FluentValidation.Results;
using JorgeCostaMacia.DDD.ValueObject.Domain;

namespace JorgeCostaMacia.DDD.ValueObject.Tests.Domain;

public sealed class EmailValueObjectValidatorTests
{
    private static readonly EmailValueObjectValidator _validator = EmailValueObjectValidator.Create();

    // The base takes the addresses of the standard but IP literals, the rare ones included: narrowing it is a derived
    // Value Object's job.
    [Theory]
    [InlineData("user@host.com")]
    [InlineData("a.b+tag@sub.domain.co")]
    [InlineData("User@Host.COM")]          // case is kept, not rejected
    [InlineData("a@localhost")]            // dotless domain
    [InlineData("\"a b\"@c.com")]          // quoted local part
    [InlineData("jose@españa.es")]         // non-ASCII domain
    [InlineData("a@भारत.in")]              // Devanagari, with a vowel sign (a combining mark)
    [InlineData("a@हिन्दी.भारत")]            // Devanagari, with a virama
    [InlineData("a@இந்தியா.in")]           // Tamil
    [InlineData("a@𠮷野家.jp")]            // a CJK letter outside the Basic Multilingual Plane, first in the label
    [InlineData("a@𞤀𞤁.com")]              // Adlam, a script outside the Basic Multilingual Plane
    public void Validate_WithAnyStandardAddress_Passes(string value)
        => Assert.True(_validator.Validate(EmailValueObject.From(value)).IsValid);

    // An IP literal skips every check on the domain and can make a mail server deliver to an internal host.
    [Theory]
    [InlineData("a@[1.2.3.4]")]
    [InlineData("a@[127.0.0.1]")]
    [InlineData("a@[IPv6:2001:db8::1]")]
    [InlineData("a@[foo]")]
    public void Validate_WithAnIpLiteral_FailsTheDomainRule(string value)
        => Assert.Contains(
            _validator.Validate(EmailValueObject.From(value)).Errors,
            e => e.ErrorCode == "EmailDomainValidator");

    // A combining mark follows a letter, so a label cannot start with one.
    [Fact]
    public void Validate_WithALabelThatStartsWithAMark_FailsTheDomainRule()
        => Assert.Contains(
            _validator.Validate(EmailValueObject.From("a@\u093Eb.in")).Errors,
            e => e.ErrorCode == "EmailDomainValidator");

    [Theory]
    [InlineData("")]                       // empty
    [InlineData("notanemail")]             // no @
    [InlineData("no-at-sign.com")]         // no @
    [InlineData("a@")]                     // no domain
    [InlineData("@b.com")]                 // no local part
    [InlineData("a@b@c.com")]              // two @
    [InlineData("a b@c.com")]              // MailAddress reads it as the display name "a" plus b@c.com
    [InlineData("Name <a@b.com>")]         // display name around the address
    [InlineData("a@b.com, c@d.com")]       // a list, not an address
    [InlineData("a..b@c.com")]             // consecutive dots
    [InlineData(".a@b.com")]               // leading dot
    [InlineData("a@b..com")]               // empty domain label
    [InlineData("a@b c.com")]              // space in the domain
    [InlineData("a.@c.com")]               // dot at the end of the local part
    [InlineData("a@-b.com")]               // label that starts with a hyphen
    [InlineData("a@b-.com")]               // label that ends with a hyphen
    [InlineData("a@b.com.")]               // dot at the end of the domain
    [InlineData("a@b_c.com")]              // underscore in the domain
    public void Validate_WithAMalformedAddress_Fails(string value)
        => Assert.False(_validator.Validate(EmailValueObject.From(value)).IsValid);

    // No cascade: an empty value reports both what it is (empty) and what it is not (an email).
    [Fact]
    public void Validate_WithAnEmptyValue_ReportsBothRules()
    {
        ValidationResult result = _validator.Validate(EmailValueObject.From(""));

        Assert.Equal(2, result.Errors.Count);
        Assert.Contains(result.Errors, e => e.ErrorCode == "EmailValidator");
    }

    // The custom rule names itself and says what it expected.
    [Fact]
    public void Validate_WithAMalformedAddress_ReportsTheEmailRule()
    {
        ValidationFailure failure = Assert.Single(_validator.Validate(EmailValueObject.From("notanemail")).Errors);

        Assert.Equal("EmailValidator", failure.ErrorCode);
        Assert.Equal("Value must be an email", failure.ErrorMessage);
    }

    // The limits of the standard: 64 characters in the local part, 254 in the address, 63 in a domain label.
    [Fact]
    public void Validate_AtTheLimits_Passes()
    {
        string local = new string('a', 64);
        string domain = string.Join('.', new string('b', 63), new string('c', 63), new string('d', 61));

        Assert.Equal(254, $"{local}@{domain}".Length);
        Assert.True(_validator.Validate(EmailValueObject.From($"{local}@{domain}")).IsValid);
    }

    [Fact]
    public void Validate_WithALocalPartOf65Characters_ReportsTheLocalPartRule()
        => Assert.Contains(
            _validator.Validate(EmailValueObject.From($"{new string('a', 65)}@b.com")).Errors,
            e => e.ErrorCode == "EmailLocalPartValidator");

    [Fact]
    public void Validate_WithAnAddressOf255Characters_ReportsTheLengthRule()
    {
        string domain = string.Join('.', new string('b', 63), new string('c', 63), new string('d', 62));

        Assert.Contains(
            _validator.Validate(EmailValueObject.From($"{new string('a', 64)}@{domain}")).Errors,
            e => e.ErrorCode == "EmailLengthValidator");
    }

    [Fact]
    public void Validate_WithADomainLabelOf64Characters_ReportsTheDomainRule()
        => Assert.Contains(
            _validator.Validate(EmailValueObject.From($"a@{new string('b', 64)}.com")).Errors,
            e => e.ErrorCode == "EmailDomainValidator");

    [Fact]
    public void Validate_WithADotAtTheEndOfTheDomain_ReportsTheDomainRule()
        => Assert.Contains(
            _validator.Validate(EmailValueObject.From("a@b.com.")).Errors,
            e => e.ErrorCode == "EmailDomainValidator");

    [Fact]
    public void ValidateAndThrow_WithAnAddressContainingASpace_ThrowsTheTypedException()
        => Assert.Throws<EmailValueObjectValidationException>(
            () => _validator.ValidateAndThrow(EmailValueObject.From("a b@c.com")));

    [Fact]
    public void InjectableCtor_WithTheStringValidatorInjected_ComposesLikeCreate()
        => Assert.False(
            new EmailValueObjectValidator(new StringValueObjectValidator())
                .Validate(EmailValueObject.From("notanemail"))
                .IsValid);
}
