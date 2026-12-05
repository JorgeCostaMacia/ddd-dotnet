using System.Reflection;
using JorgeCostaMacia.DDD.Exception.Domain;

namespace JorgeCostaMacia.DDD.Exception.Tests.Domain;

// Cross-cutting invariants of the *Defaults classes (one distinct default code per exception type, etc.). The classes
// are found by reflection, so a new exception with its own defaults class is checked without a change here.
public sealed class ExceptionDefaultsTests
{
    private static readonly Type[] _defaults = typeof(DomainException).Assembly
        .GetExportedTypes()
        .Where(t => t.Name.EndsWith("ExceptionDefaults", StringComparison.Ordinal))
        .ToArray();

    private static T Read<T>(Type defaults, string name)
        => (T)defaults.GetProperty(name, BindingFlags.Public | BindingFlags.Static)!.GetValue(null)!;

    [Fact]
    public void DefaultsClasses_OnePerExceptionType_AreAllFound()
    {
        Type[] exceptions = typeof(DomainException).Assembly
            .GetExportedTypes()
            .Where(t => typeof(DomainException).IsAssignableFrom(t))
            .ToArray();

        Assert.Equal(5, exceptions.Length);
        Assert.Equal(
            exceptions.Select(t => $"{t.Name}Defaults").Order(StringComparer.Ordinal),
            _defaults.Select(t => t.Name).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void AggregateCode_AcrossEveryDefaultsClass_IsDistinctAndVersion7()
    {
        Guid[] codes = _defaults.Select(t => Read<Guid>(t, "AGGREGATE_CODE")).ToArray();

        Assert.All(codes, code => Assert.Equal(7, code.Version));
        Assert.Equal(codes.Length, codes.Distinct().Count());
    }

    [Fact]
    public void AggregateHttpCode_OnEveryDefaultsClass_MatchesTheDocumentedValue()
    {
        Assert.Equal(500, DomainExceptionDefaults.AGGREGATE_HTTP_CODE);
        Assert.Equal(400, ErrorExceptionDefaults.AGGREGATE_HTTP_CODE);
        Assert.Equal(409, ExistExceptionDefaults.AGGREGATE_HTTP_CODE);
        Assert.Equal(404, NotFoundExceptionDefaults.AGGREGATE_HTTP_CODE);
        Assert.Equal(400, ValidationExceptionDefaults.AGGREGATE_HTTP_CODE);
    }

    [Fact]
    public void AggregateType_OnEveryDefaultsClass_EqualsTheBaseTypeFullName()
        => Assert.All(_defaults, defaults =>
        {
            Type exception = typeof(DomainException).Assembly
                .GetType(defaults.FullName![..^"Defaults".Length], throwOnError: true)!;

            Assert.Equal(exception.FullName, Read<string>(defaults, "AGGREGATE_TYPE"));
        });
}
