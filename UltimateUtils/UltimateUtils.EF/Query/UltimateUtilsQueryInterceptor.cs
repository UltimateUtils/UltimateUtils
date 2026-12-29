using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace UltimateUtils.EF.Query;

internal sealed class UltimateUtilsQueryInterceptor : IQueryExpressionInterceptor
{
    // Always the same instance: EF Core builds a new internal service provider for every distinct
    // singleton interceptor, so one instance per context would leak them.
    public static readonly UltimateUtilsQueryInterceptor Instance = new();

    private UltimateUtilsQueryInterceptor()
    {
    }

    public Expression QueryCompilationStarting(Expression queryExpression, QueryExpressionEventData eventData)
    {
        return new UltimateUtilsExpressionVisitor().Visit(queryExpression);
    }
}
