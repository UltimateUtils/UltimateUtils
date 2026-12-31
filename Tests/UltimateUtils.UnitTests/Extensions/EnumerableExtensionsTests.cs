using System.Collections;
using System.Linq.Expressions;
using UltimateUtils.Extensions;

namespace UltimateUtils.UnitTests.Extensions;

public class EnumerableExtensionsTests
{
    [Test]
    public void IsEmpty_Enumerable()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Array.Empty<int>().IsEmpty(), Is.True);
            Assert.That(new[] { 1 }.IsEmpty(), Is.False);
        }
    }

    [Test]
    public void IsEmpty_Enumerable_ReadsOnlyTheFirstElement()
    {
        Assert.That(Items().IsEmpty(), Is.False);

        static IEnumerable<int> Items()
        {
            yield return 1;
            throw new InvalidOperationException("The second element was read.");
        }
    }

    [Test]
    public void IsEmpty_Queryable()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Array.Empty<int>().AsQueryable().IsEmpty(), Is.True);
            Assert.That(new[] { 1 }.AsQueryable().IsEmpty(), Is.False);
        }
    }

    [Test]
    public void IsEmpty_Queryable_LetsTheProviderRunAny()
    {
        var query = new AnyRecordingQuery();

        bool isEmpty = query.IsEmpty();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(isEmpty, Is.False);
            Assert.That(query.ExecutedMethod, Is.EqualTo(nameof(Queryable.Any)));
        }
    }

    // Answers Any() with true, and fails if the query is enumerated instead.
    private sealed class AnyRecordingQuery : IQueryable<int>, IQueryProvider
    {
        public string? ExecutedMethod { get; private set; }

        public Type ElementType => typeof(int);

        public Expression Expression => Expression.Constant(this);

        public IQueryProvider Provider => this;

        public TResult Execute<TResult>(Expression expression)
        {
            ExecutedMethod = ((MethodCallExpression)expression).Method.Name;

            return (TResult)(object)true;
        }

        public object Execute(Expression expression)
        {
            throw new NotSupportedException();
        }

        public IQueryable CreateQuery(Expression expression)
        {
            throw new NotSupportedException();
        }

        public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
        {
            throw new NotSupportedException();
        }

        public IEnumerator<int> GetEnumerator()
        {
            throw new InvalidOperationException("The query was enumerated.");
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
