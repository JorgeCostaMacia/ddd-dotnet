using FluentValidation;
using FluentValidation.Results;

namespace JorgeCostaMacia.DDD.ValueObject.Domain;

/// <summary>
/// A concrete FluentValidation validator class for the <see cref="UuidValueObject"/>.
/// </summary>
/// <remarks>
/// <para>
/// This validator carries no rule: <see cref="Guid.Empty"/> is a value of the type. An identifier that must not be
/// empty says so in the validator of its own Value Object, with <c>NotEmpty</c>.
/// </para>
/// </remarks>
public class UuidValueObjectValidator : AbstractValidator<UuidValueObject>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UuidValueObjectValidator"/> class.
    /// Validation rules (if any) are defined within the body of this constructor.
    /// </summary>
    public UuidValueObjectValidator() { }

    /// <summary>
    /// Fabricates a self-contained, ready-to-use instance of the validator.
    /// This is the assembly the static <c>Create</c> factories of the Value Objects rely on.
    /// </summary>
    /// <returns>A new <see cref="UuidValueObjectValidator"/> instance.</returns>
    public static UuidValueObjectValidator Create() => new UuidValueObjectValidator();

    /// <summary>
    /// Overrides the default FluentValidation exception mechanism to throw the specific domain exception
    /// (<see cref="UuidValueObjectValidationException"/>) upon validation failure.
    /// </summary>
    /// <param name="context">The validation context containing the instance being validated.</param>
    /// <param name="result">The result object containing the list of validation failures.</param>
    /// <exception cref="UuidValueObjectValidationException">Thrown when the validation fails, encapsulating the
    /// <see cref="ValidationResult.Errors"/>.</exception>
    protected override void RaiseValidationException(
        ValidationContext<UuidValueObject> context,
        ValidationResult result
    ) => throw new UuidValueObjectValidationException(result.Errors);
}
