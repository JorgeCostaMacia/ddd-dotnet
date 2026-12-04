using FluentValidation;
using FluentValidation.Results;

namespace JorgeCostaMacia.DDD.ValueObject.Domain;

/// <summary>
/// A concrete FluentValidation validator class for the <see cref="FloatValueObject"/>.
/// </summary>
/// <remarks>
/// <para>
/// This validator rejects what is not a number: <see cref="float.NaN"/>, <see cref="float.PositiveInfinity"/> and
/// <see cref="float.NegativeInfinity"/> are values of the type, but no measure or amount. Any other rule (a range, a
/// sign) is the policy of a derived Value Object.
/// </para>
/// <list type="bullet">
///     <item><description>
///         <b>Finite:</b> The value is neither NaN nor an infinity.
///     </description></item>
/// </list>
/// </remarks>
public class FloatValueObjectValidator : AbstractValidator<FloatValueObject>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FloatValueObjectValidator"/> class and defines the validation
    /// rules.
    /// </summary>
    public FloatValueObjectValidator()
    {
        RuleFor(v => v.Value)
            .Must(v => float.IsFinite(v))
            .WithErrorCode("FiniteValidator")
            .WithMessage("{PropertyName} must be a finite number");
    }

    /// <summary>
    /// Fabricates a self-contained, ready-to-use instance of the validator.
    /// This is the assembly the static <c>Create</c> factories of the Value Objects rely on.
    /// </summary>
    /// <returns>A new <see cref="FloatValueObjectValidator"/> instance.</returns>
    public static FloatValueObjectValidator Create() => new FloatValueObjectValidator();

    /// <summary>
    /// Overrides the default FluentValidation exception mechanism to throw a custom domain exception
    /// (<see cref="FloatValueObjectValidationException"/>) upon validation failure.
    /// </summary>
    /// <param name="context">The validation context containing the instance being validated.</param>
    /// <param name="result">The result object containing the list of validation failures.</param>
    /// <exception cref="FloatValueObjectValidationException">Thrown when the validation fails, encapsulating the
    /// <see cref="ValidationResult.Errors"/>.</exception>
    protected override void RaiseValidationException(
        ValidationContext<FloatValueObject> context,
        ValidationResult result
    ) => throw new FloatValueObjectValidationException(result.Errors);
}
