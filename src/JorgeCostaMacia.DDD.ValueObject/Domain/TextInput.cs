using System.Runtime.CompilerServices;

namespace JorgeCostaMacia.DDD.ValueObject.Domain;

/// <summary>
/// The first step of every <c>Convert(string)</c>: a null text throws <see cref="ArgumentNullException"/> with the
/// caller's parameter name, like any other input that is not of the type, and any other text is trimmed.
/// </summary>
internal static class TextInput
{
    /// <summary>
    /// Trims <paramref name="value"/>, or throws <see cref="ArgumentNullException"/> when it is null.
    /// </summary>
    /// <param name="value">The text to read.</param>
    /// <param name="paramName">The name of the caller's parameter, filled in by the compiler.</param>
    /// <returns>The trimmed text.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is null.</exception>
    internal static string Trim(
        string value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null
    )
    {
        ArgumentNullException.ThrowIfNull(value, paramName);

        return value.Trim();
    }
}
