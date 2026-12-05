using FluentValidation;
using FluentValidation.Results;

namespace JorgeCostaMacia.DDD.ValueObject.Domain;

/// <summary>
/// A concrete FluentValidation validator class for the <see cref="ByteValueObject"/>.
/// </summary>
/// <remarks>
/// <para>
/// This validator requires the encapsulated <see cref="byte"/>[] array to be present; an empty array is valid. A
/// derived Value Object adds its own rules (a length, a content check) in its own validator.
/// </para>
/// </remarks>
public class ByteValueObjectValidator : AbstractValidator<ByteValueObject>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ByteValueObjectValidator"/> class and defines the validation
    /// rule: the array is not null.
    /// </summary>
    public ByteValueObjectValidator()
    {
        RuleFor(v => v.Value)
            .NotNull();
    }

    /// <summary>
    /// Fabricates a self-contained, ready-to-use instance of the validator.
    /// This is the assembly the static <c>Create</c> factories of the Value Objects rely on.
    /// </summary>
    /// <returns>A new <see cref="ByteValueObjectValidator"/> instance.</returns>
    public static ByteValueObjectValidator Create() => new ByteValueObjectValidator();

    /// <summary>
    /// Overrides the default FluentValidation exception mechanism to throw a custom domain exception
    /// (<see cref="ByteValueObjectValidationException"/>) upon validation failure.
    /// </summary>
    /// <param name="context">The validation context containing the instance being validated.</param>
    /// <param name="result">The result object containing the list of validation failures.</param>
    /// <exception cref="ByteValueObjectValidationException">Thrown when the validation fails, encapsulating the
    /// <see cref="ValidationResult.Errors"/>.</exception>
    protected override void RaiseValidationException(
        ValidationContext<ByteValueObject> context,
        ValidationResult result
    ) => throw new ByteValueObjectValidationException(result.Errors);
}
