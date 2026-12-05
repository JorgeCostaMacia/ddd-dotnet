using FluentValidation;
using FluentValidation.Results;

namespace JorgeCostaMacia.DDD.ValueObject.Domain;

/// <summary>
/// A concrete FluentValidation validator class for the <see cref="DateValueObject"/>.
/// </summary>
/// <remarks>
/// <para>
/// This validator is the same net for impossible dates as <see cref="DateTimeValueObjectValidator"/>, over a calendar
/// date. The floor is strict because the zero dates other systems write when they have none sit on or below it:
/// <c>0001-01-01</c> (.NET's default), <c>1753-01-01</c> (SQL Server's <c>datetime</c> minimum), <c>1899-12-30</c>
/// (the zero of Delphi, OLE Automation and Excel) and <c>1900-01-01</c> (SQL Server's <c>CAST(0 AS datetime)</c>,
/// Excel's serial 1). It also stops a year mistyped on the low side (<c>0215</c> for <c>2015</c>).
/// </para>
/// <para>
/// The ceiling, a hundred years from today's UTC date, catches a year mistyped high (<c>2190</c> for <c>2019</c>)
/// and the far-future sentinels such as <c>9999-12-31</c>. It is rolling, so it moves with the clock. A field that
/// needs a tighter bound declares it in its own Value Object.
/// </para>
/// <list type="bullet">
///     <item><description>
///         <b>Not Empty:</b> The date cannot be the default/empty value.
///     </description></item>
///     <item><description>
///         <b>Minimum Date:</b> The date must be later than January 1st, 1900.
///     </description></item>
///     <item><description>
///         <b>Maximum Date:</b> The date must fall on or before the day 100 years from the current UTC date.
///     </description></item>
/// </list>
/// </remarks>
public class DateValueObjectValidator : AbstractValidator<DateValueObject>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DateValueObjectValidator"/> class and defines the validation
    /// rules.
    /// </summary>
    public DateValueObjectValidator()
    {
        RuleFor(v => v.Value)
            .NotEmpty()
            .GreaterThan(new DateOnly(1900, 1, 1))
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow).AddYears(100));
    }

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
