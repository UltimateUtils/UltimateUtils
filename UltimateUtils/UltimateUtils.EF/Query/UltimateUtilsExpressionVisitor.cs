using System.Linq.Expressions;
using System.Reflection;
using UltimateUtils.Extensions;

namespace UltimateUtils.EF.Query;

/// <summary>
/// Replaces calls to extension methods of <c>UltimateUtils</c> with equivalent expressions that EF Core can translate.
/// </summary>
internal sealed class UltimateUtilsExpressionVisitor : ExpressionVisitor
{
    // Keep these in sync with the methods they replace.
    // int.IsPowerOfTwo() is left out on purpose: its `number - 1` can overflow in the database.
    // So are IsPositive()/IsNegative() of float/double: databases do not agree with .NET on comparing NaN.
    private static readonly Dictionary<MethodInfo, LambdaExpression> Replacements =
        new[]
        {
            _Replace<string?>(s => s.IsNullOrEmpty(), s => string.IsNullOrEmpty(s)),
            _Replace<string?>(s => s.IsNullOrWhiteSpace(), s => string.IsNullOrWhiteSpace(s)),
            _Replace<string?>(s => s.IsNotNullOrEmpty(), s => !string.IsNullOrEmpty(s)),
            _Replace<string?>(s => s.IsNotNullOrWhiteSpace(), s => !string.IsNullOrWhiteSpace(s)),

            _Replace<int>(n => n.IsEven(), n => (n & 1) == 0),
            // `== 1` rather than `!= 0`: EF Core treats `null != 0` as true, so rows where `n` is NULL would count as odd.
            _Replace<int>(n => n.IsOdd(), n => (n & 1) == 1),
            _Replace<int>(n => n.IsPositive(), n => n > 0),
            _Replace<int>(n => n.IsZero(), n => n == 0),
            _Replace<int>(n => n.IsNegative(), n => n < 0),
            _Replace((n, left, right) => n.IsInRangeExclusively(left, right), (n, left, right) => left < n && n < right),
            _Replace((n, left, right) => n.IsInRangeInclusively(left, right), (n, left, right) => left <= n && n <= right),
        }
        .ToDictionary(pair => pair.Method, pair => pair.Replacement);

    private static readonly MethodInfo IsNullMethod =
        _GetGenericDefinition<object?>(o => o.IsNull());

    private static readonly MethodInfo IsNotNullMethod =
        _GetGenericDefinition<object?>(o => o.IsNotNull());

    private static readonly MethodInfo EnumerableIsEmptyMethod =
        _GetGenericDefinition<IEnumerable<object>>(items => items.IsEmpty());

    private static readonly MethodInfo QueryableIsEmptyMethod =
        _GetGenericDefinition<IQueryable<object>>(items => items.IsEmpty());

    private static readonly MethodInfo EnumerableAnyMethod =
        _GetGenericDefinition<IEnumerable<object>>(items => items.Any());

    private static readonly MethodInfo QueryableAnyMethod =
        _GetGenericDefinition<IQueryable<object>>(items => items.Any());

    protected override Expression VisitMethodCall(MethodCallExpression node)
    {
        // Visit the arguments first, since they may contain calls to replace, too.
        Expression visited = base.VisitMethodCall(node);

        if (visited is not MethodCallExpression call)
            return visited;

        if (Replacements.TryGetValue(call.Method, out LambdaExpression? replacement))
            return new ParameterReplacer(replacement.Parameters, call.Arguments).Visit(replacement.Body);

        if (!call.Method.IsGenericMethod)
            return call;

        MethodInfo definition = call.Method.GetGenericMethodDefinition();

        if (definition == IsNullMethod)
            return _IsNull(call.Arguments[0]);

        if (definition == IsNotNullMethod)
            return Expression.Not(_IsNull(call.Arguments[0]));

        if (definition == EnumerableIsEmptyMethod)
            return _IsEmpty(EnumerableAnyMethod, call);

        if (definition == QueryableIsEmptyMethod)
            return _IsEmpty(QueryableAnyMethod, call);

        return call;
    }

    #region private

    private static Expression _IsNull(Expression argument)
    {
        if (!argument.Type.IsValueType)
            return Expression.ReferenceEqual(argument, Expression.Constant(null, argument.Type));

        // Even a non-nullable value can be NULL in the database: `post.User!.Id` is, if the post has no user.
        // Not simply `false` for a non-nullable type: its column is still NULL in SQL when it comes from
        // an optional navigation without a match (LEFT JOIN), e.g. `user.BestPost.Id.IsNull()`.
        if (Nullable.GetUnderlyingType(argument.Type) is null)
            argument = Expression.Convert(argument, typeof(Nullable<>).MakeGenericType(argument.Type));

        // HasValue rather than `== null`, which Expression.Equal rejects for structs without an == operator.
        return Expression.Not(Expression.Property(argument, nameof(Nullable<int>.HasValue)));
    }

    private static Expression _IsEmpty(MethodInfo anyMethod, MethodCallExpression call)
    {
        return
            Expression.Not(
                Expression.Call(
                    anyMethod.MakeGenericMethod(call.Method.GetGenericArguments()),
                    call.Arguments[0]));
    }

    private static (MethodInfo Method, LambdaExpression Replacement) _Replace<T>(
        Expression<Func<T, bool>> call,
        Expression<Func<T, bool>> replacement)
    {
        return (((MethodCallExpression)call.Body).Method, replacement);
    }

    private static (MethodInfo Method, LambdaExpression Replacement) _Replace(
        Expression<Func<int, int, int, bool>> call,
        Expression<Func<int, int, int, bool>> replacement)
    {
        return (((MethodCallExpression)call.Body).Method, replacement);
    }

    private static MethodInfo _GetGenericDefinition<T>(Expression<Func<T, bool>> call)
    {
        return ((MethodCallExpression)call.Body).Method.GetGenericMethodDefinition();
    }

    private sealed class ParameterReplacer(
        IReadOnlyList<ParameterExpression> parameters,
        IReadOnlyList<Expression> arguments)
        : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node)
        {
            for (int i = 0; i < parameters.Count; ++i)
            {
                if (parameters[i] == node)
                    return arguments[i];
            }

            return node;
        }
    }

    #endregion
}
