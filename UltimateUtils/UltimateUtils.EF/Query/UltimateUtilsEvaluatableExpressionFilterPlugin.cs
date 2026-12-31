using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore.Query;
using UltimateUtils.Extensions;

namespace UltimateUtils.EF.Query;

/// <summary>
/// Keeps EF Core from running <c>IsEmpty()</c> on a query by itself, before <see cref="UltimateUtilsExpressionVisitor"/> replaces it.
/// </summary>
/// <remarks>
/// EF Core evaluates the parts of a query that do not depend on its rows, such as <c>db.Posts.IsEmpty()</c>, before calling the interceptor.
/// In a compiled query (<c>EF.CompileQuery</c>) the result becomes a constant, so later executions would keep using the first one.
/// </remarks>
internal sealed class UltimateUtilsEvaluatableExpressionFilterPlugin : IEvaluatableExpressionFilterPlugin
{
    private static readonly MethodInfo QueryableIsEmptyMethod =
        new Func<IQueryable<object>, bool>(EnumerableExtensions.IsEmpty).Method.GetGenericMethodDefinition();

    public bool IsEvaluatableExpression(Expression expression)
    {
        return
            expression is not MethodCallExpression { Method.IsGenericMethod: true } call
            || call.Method.GetGenericMethodDefinition() != QueryableIsEmptyMethod
            // A collection in memory (`list.AsQueryable()` in a variable) cannot be translated, so EF Core has to evaluate it.
            || _GetCapturedValue(call.Arguments[0]) is EnumerableQuery;
    }

    #region private

    // The value of a captured variable, a static member or a member of one of these, or null if `expression` is anything else.
    private static object? _GetCapturedValue(Expression? expression)
    {
        if (expression is ConstantExpression constant)
            return constant.Value;

        if (expression is not MemberExpression member)
            return null;

        object? instance = _GetCapturedValue(member.Expression);

        // A static member has no instance expression, so only there is a null instance fine.
        if (member.Expression is not null && instance is null)
            return null;

        return
            member.Member switch
            {
                FieldInfo field => field.GetValue(instance),
                PropertyInfo property => property.GetValue(instance),
                _ => null,
            };
    }

    #endregion
}
