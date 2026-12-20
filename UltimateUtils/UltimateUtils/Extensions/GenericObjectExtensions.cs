using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace UltimateUtils.Extensions;

public static class GenericObjectExtensions
{
    // `paramName` defaults to the caller's expression for `argument` (e.g. `request.Name`),
    // so the thrown ArgumentNullException names it, the same as ArgumentNullException.ThrowIfNull.

    public static void EnsureNotNull<T>(
        [NotNull] this T? argument,
        [CallerArgumentExpression(nameof(argument))] string? paramName = null)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(argument, paramName);
    }

    public static T EnsuringNotNull<T>(
        [NotNull] this T? argument,
        [CallerArgumentExpression(nameof(argument))] string? paramName = null)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(argument, paramName);

        return argument;
    }

    public static void EnsureNotNull<T>(
        [NotNull] this T? argument,
        [CallerArgumentExpression(nameof(argument))] string? paramName = null)
        where T : struct
    {
        ArgumentNullException.ThrowIfNull(argument, paramName);
    }

    public static T EnsuringNotNull<T>(
        [NotNull] this T? argument,
        [CallerArgumentExpression(nameof(argument))] string? paramName = null)
        where T : struct
    {
        ArgumentNullException.ThrowIfNull(argument, paramName);

        return argument.Value;
    }

    public static bool IsNull<T>([NotNullWhen(false)] this T? argument)
    {
        return argument is null;
    }

    public static bool IsNotNull<T>([NotNullWhen(true)] this T? argument)
    {
        return argument is not null;
    }
}
