using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using UltimateUtils.EF.Query;

namespace UltimateUtils.EF.Extensions;

public static class DbContextOptionsBuilderExtensions
{
    /// <summary>
    /// Lets queries use extension methods of <c>UltimateUtils</c>, such as <c>IsNullOrEmpty()</c> and <c>IsEmpty()</c>,
    /// where they have to be translated to SQL (e.g. in <c>Where</c>).
    /// </summary>
    /// <remarks>
    /// <para>
    /// The calls are replaced by the expressions they stand for before the query is compiled:
    /// <c>user.Name.IsNullOrEmpty()</c> becomes <c>string.IsNullOrEmpty(user.Name)</c>.
    /// Only some of the methods are supported; see the README of the package for the list.
    /// </para>
    /// <para>Query filters (<c>HasQueryFilter</c>) are not covered, because EF Core adds them to the query later.</para>
    /// <para>
    /// Since EF Core 10, this cannot be combined with <see cref="DbContextOptionsBuilder.UseInternalServiceProvider"/>:
    /// EF Core throws <see cref="InvalidOperationException"/> when the context is used.
    /// In EF Core 8 and 9 it can, but <c>IsEmpty()</c> on a query that does not depend on the row (e.g. <c>db.Posts.IsEmpty()</c>)
    /// then keeps its first result in compiled queries; use <c>!Any()</c> there.
    /// </para>
    /// </remarks>
    /// <param name="optionsBuilder">The builder of the context options.</param>
    /// <returns><paramref name="optionsBuilder"/>, so that calls can be chained.</returns>
    public static DbContextOptionsBuilder UseUltimateUtils(this DbContextOptionsBuilder optionsBuilder)
    {
        ((IDbContextOptionsBuilderInfrastructure)optionsBuilder)
            .AddOrUpdateExtension(new UltimateUtilsOptionsExtension());

        return optionsBuilder.AddInterceptors(UltimateUtilsQueryInterceptor.Instance);
    }

    /// <inheritdoc cref="UseUltimateUtils(DbContextOptionsBuilder)"/>
    /// <typeparam name="TContext">The type of the context to configure.</typeparam>
    public static DbContextOptionsBuilder<TContext> UseUltimateUtils<TContext>(
        this DbContextOptionsBuilder<TContext> optionsBuilder)
        where TContext : DbContext
    {
        UseUltimateUtils((DbContextOptionsBuilder)optionsBuilder);

        return optionsBuilder;
    }
}
