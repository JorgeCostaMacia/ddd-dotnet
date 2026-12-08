using FluentValidation;
using FluentValidation.Results;

namespace JorgeCostaMacia.DDD.ValueObject.Domain;

/// <summary>
/// A concrete FluentValidation validator class for the <see cref="DateValueObject"/>.
/// </summary>
/// <remarks>
/// <para>
/// This validator carries no rule, as <see cref="DateTimeValueObjectValidator"/>: every <see cref="DateOnly"/>,
/// <c>0001-01-01</c> included, is a value of the type. A range is a policy of the Value Object that has it.
/// <c>docs/validation.md</c> shows the usual range.
/// </para>
/// </remarks>
public class DateValueObjectValidator : AbstractValidator<DateValueObject>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DateValueObjectValidator"/> class.
    /// Validation rules (if any) are defined within the body of this constructor.
    /// </summary>
    public DateValueObjectValidator() { }

    /// <summary>
    /// Fabricates a self-contained, ready-to-use instance of the validator.
    /// This is the assembly the static <c>Create</c> factories of the Value Objects rely on.
    /// </summary>
    /// <returns>A new <see cref="DateValueObjectValidator"/> instance.</returns>
    public static DateValueObjectValidator Create() => new DateValueObjectValidator();

    /// <summary>
    /// Overrides the default FluentValidation exception mechanism to throw a custom domain exception
    /// (<see cref="DateValueObjectValidationException"/>) upon validation failure.
    /// </summary>
    /// <param name="context">The validation context containing the instance being validated.</param>
    /// <param name="result">The result object containing the list of validation failures.</param>
    /// <exception cref="DateValueObjectValidationException">Thrown when the validation fails, encapsulating the
    /// <see cref="ValidationResult.Errors"/>.</exception>
    protected override void RaiseValidationException(
        ValidationContext<DateValueObject> context,
        ValidationResult result
    ) => throw new DateValueObjectValidationException(result.Errors);
}
