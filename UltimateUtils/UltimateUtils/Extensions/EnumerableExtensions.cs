namespace UltimateUtils.Extensions;

public static class EnumerableExtensions
{
    public static bool IsEmpty<T>(this IEnumerable<T> source)
    {
        return !source.Any();
    }

    /// <summary>
    /// Checks whether the query <paramref name="source"/> returns no elements.
    /// </summary>
    /// <remarks>
    /// Without this overload, a query would bind to the <see cref="IEnumerable{T}"/> one, which runs the whole query
    /// instead of letting the query provider translate <c>Any()</c> (e.g. to <c>EXISTS</c> in SQL).
    /// </remarks>
    /// <param name="source">The query to check.</param>
    /// <returns><see langword="true"/> if <paramref name="source"/> returns no elements; otherwise <see langword="false"/>.</returns>
    public static bool IsEmpty<T>(this IQueryable<T> source)
    {
        return !source.Any();
    }
}
