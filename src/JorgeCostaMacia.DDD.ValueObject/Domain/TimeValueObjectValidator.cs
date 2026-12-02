using FluentValidation;
using FluentValidation.Results;

namespace JorgeCostaMacia.DDD.ValueObject.Domain;

/// <summary>
/// A concrete FluentValidation validator class for the <see cref="TimeValueObject"/>.
/// </summary>
/// <remarks>
/// <para>
/// This validator carries no rule: every <see cref="TimeOnly"/>, midnight included, is a real time of day, and
/// <c>NotEmpty</c> would reject midnight, which is <c>default(TimeOnly)</c>. A policy (opening hours between
/// 08:00 and 20:00) belongs to the validator of the Value Object that has it.
/// </para>
/// </remarks>
public class TimeValueObjectValidator : AbstractValidator<TimeValueObject>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TimeValueObjectValidator"/> class.
    /// Validation rules (if any) are defined within the body of this constructor.
    /// </summary>
    public TimeValueObjectValidator() { }

    /// <summary>
    /// Fabricates a self-contained, ready-to-use instance of the validator.
    /// This is the assembly the static <c>Create</c> factories of the Value Objects rely on.
    /// </summary>
    /// <returns>A new <see cref="TimeValueObjectValidator"/> instance.</returns>
    public static TimeValueObjectValidator Create() => new TimeValueObjectValidator();

    /// <summary>
    /// Overrides the default FluentValidation exception mechanism to throw a custom domain exception
    /// (<see cref="TimeValueObjectValidationException"/>) upon validation failure.
    /// </summary>
    /// <param name="context">The validation context containing the instance being validated.</param>
    /// <param name="result">The result object containing the list of validation failures.</param>
    /// <exception cref="TimeValueObjectValidationException">Thrown when the validation fails, encapsulating the
    /// <see cref="ValidationResult.Errors"/>.</exception>
    protected override void RaiseValidationException(
        ValidationContext<TimeValueObject> context,
        ValidationResult result
    ) => throw new TimeValueObjectValidationException(result.Errors);
}
