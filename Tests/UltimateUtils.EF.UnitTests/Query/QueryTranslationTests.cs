using System.Linq.Expressions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using UltimateUtils.Extensions;

namespace UltimateUtils.EF.UnitTests.Query;

/// <summary>
/// Runs queries that call extension methods of <c>UltimateUtils</c> on a real database (SQLite in memory).
/// </summary>
public class QueryTranslationTests
{
    private static readonly IQueryable<int> EmptyQueryable = Array.Empty<int>().AsQueryable();
    private static readonly IQueryable<int> NotEmptyQueryable = new[] { 1 }.AsQueryable();

    private static IQueryable<int> EmptyQueryableProperty => EmptyQueryable;

    private SqliteConnection _connection = null!;
    private TestDbContext _db = null!;

    [SetUp]
    public void SetUp()
    {
        // The database lives as long as the connection is open.
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _db = TestDbContext.Create(_connection);
        _db.Database.EnsureCreated();
    }

    [TearDown]
    public void TearDown()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Test]
    public void String_Methods()
    {
        _AddUsers(
            new User { Id = 1, Name = null },
            new User { Id = 2, Name = "" },
            new User { Id = 3, Name = "  " },
            new User { Id = 4, Name = "a" });

        using (Assert.EnterMultipleScope())
        {
            _AssertUsers(u => u.Name.IsNullOrEmpty(), u => string.IsNullOrEmpty(u.Name), 1, 2);
            _AssertUsers(u => u.Name.IsNullOrWhiteSpace(), u => string.IsNullOrWhiteSpace(u.Name), 1, 2, 3);
            _AssertUsers(u => u.Name.IsNotNullOrEmpty(), u => !string.IsNullOrEmpty(u.Name), 3, 4);
            _AssertUsers(u => u.Name.IsNotNullOrWhiteSpace(), u => !string.IsNullOrWhiteSpace(u.Name), 4);
        }
    }

    [Test]
    public void Int_Methods()
    {
        _AddUsersWithNumbers(-2, -1, 0, 1, 2); // The IDs are 1 to 5.

        using (Assert.EnterMultipleScope())
        {
            _AssertUsers(u => u.Number.IsEven(), u => (u.Number & 1) == 0, 1, 3, 5);
            _AssertUsers(u => u.Number.IsOdd(), u => (u.Number & 1) == 1, 2, 4);
            _AssertUsers(u => u.Number.IsPositive(), u => u.Number > 0, 4, 5);
            _AssertUsers(u => u.Number.IsZero(), u => u.Number == 0, 3);
            _AssertUsers(u => u.Number.IsNegative(), u => u.Number < 0, 1, 2);
        }
    }

    [Test]
    public void Int_IsInRange()
    {
        _AddUsersWithNumbers(-2, -1, 0, 1, 2);

        using (Assert.EnterMultipleScope())
        {
            _AssertUsers(u => u.Number.IsInRangeExclusively(-1, 2), u => -1 < u.Number && u.Number < 2, 3, 4);
            _AssertUsers(u => u.Number.IsInRangeInclusively(-1, 2), u => -1 <= u.Number && u.Number <= 2, 2, 3, 4, 5);
        }
    }

    [Test]
    public void Int_IsInRange_BoundsFromVariablesAndColumns()
    {
        _AddUsersWithNumbers(-2, -1, 0, 1, 2);
        int left = -1;

        // Number <= Id - 3 holds for every row, so only `left` filters.
        Assert.That(_GetIds(u => u.Number.IsInRangeInclusively(left, u.Id - 3)), Is.EqualTo(new[] { 2, 3, 4, 5 }));
    }

    [Test]
    public void Int_IsEven_IsOdd_NullInDatabase_MatchNeither()
    {
        _AddUsers(
            new User { Id = 1, Age = null },
            new User { Id = 2, Age = 1 },
            new User { Id = 3, Age = 2 });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(_GetIds(u => u.Age!.Value.IsOdd()), Is.EqualTo(new[] { 2 }));
            Assert.That(_GetIds(u => u.Age!.Value.IsEven()), Is.EqualTo(new[] { 3 }));
            Assert.That(_GetIds(u => !u.Age!.Value.IsOdd()), Is.EqualTo(new[] { 1, 3 }));
            Assert.That(_GetIds(u => !u.Age!.Value.IsEven()), Is.EqualTo(new[] { 1, 2 }));
        }
    }

    [Test]
    public void IsNull_IsNotNull_Columns()
    {
        _AddUsers(
            new User { Id = 1 },
            new User { Id = 2, Name = "", Age = 0, Rating = new Rating(0) });

        using (Assert.EnterMultipleScope())
        {
            _AssertUsers(u => u.Name.IsNull(), u => u.Name == null, 1);
            _AssertUsers(u => u.Name.IsNotNull(), u => u.Name != null, 2);
            _AssertUsers(u => u.Age.IsNull(), u => u.Age == null, 1);
            _AssertUsers(u => u.Age.IsNotNull(), u => u.Age != null, 2);

            // A struct without an == operator.
            Assert.That(_GetIds(u => u.Rating.IsNull()), Is.EqualTo(new[] { 1 }));
            Assert.That(_GetIds(u => u.Rating.IsNotNull()), Is.EqualTo(new[] { 2 }));
        }
    }

    [Test]
    public void IsNull_IsNotNull_OptionalNavigation()
    {
        _AddUsers(
            new User { Id = 1 },
            new User { Id = 2, BestPost = new Post { Id = 1 } });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(_GetIds(u => u.BestPost.IsNull()), Is.EqualTo(new[] { 1 }));
            Assert.That(_GetIds(u => u.BestPost.IsNotNull()), Is.EqualTo(new[] { 2 }));

            // Post.Id is not nullable, but it is NULL here when there is no post.
            Assert.That(_GetIds(u => u.BestPost!.Id.IsNull()), Is.EqualTo(new[] { 1 }));
            Assert.That(_GetIds(u => u.BestPost!.Id.IsNotNull()), Is.EqualTo(new[] { 2 }));
        }
    }

    [Test]
    public void IsEmpty_CollectionNavigation()
    {
        _AddUsers(
            new User { Id = 1 },
            new User { Id = 2, Posts = [new Post { Id = 1 }] });

        using (Assert.EnterMultipleScope())
        {
            _AssertUsers(u => u.Posts.IsEmpty(), u => !u.Posts.Any(), 1);
            _AssertUsers(u => !u.Posts.IsEmpty(), u => u.Posts.Any(), 2);
        }
    }

    [Test]
    public void IsEmpty_Subquery()
    {
        _AddUsers(
            new User { Id = 1 },
            new User { Id = 2, Posts = [new Post { Id = 1 }] });

        using (Assert.EnterMultipleScope())
        {
            _AssertUsers(
                u => _db.Posts.Where(p => p.UserId == u.Id).IsEmpty(),
                u => !_db.Posts.Where(p => p.UserId == u.Id).Any(),
                1);

            // Does not depend on the row.
            Assert.That(_GetIds(u => _db.Posts.IsEmpty()), Is.Empty);
            Assert.That(_GetIds(u => _db.Posts.Where(p => p.Id > 1).IsEmpty()), Is.EqualTo(new[] { 1, 2 }));
        }
    }

    [Test]
    public void IsEmpty_ListInMemory()
    {
        _AddUsersWithNumbers(0);
        List<int> empty = [];
        List<int> notEmpty = [1];

        using (Assert.EnterMultipleScope())
        {
            Assert.That(_GetIds(u => empty.IsEmpty()), Is.EqualTo(new[] { 1 }));
            Assert.That(_GetIds(u => notEmpty.IsEmpty()), Is.Empty);
        }
    }

    [Test]
    public void IsEmpty_QueryableInMemory_StaticMembers()
    {
        _AddUsersWithNumbers(0);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(_GetIds(u => EmptyQueryable.IsEmpty()), Is.EqualTo(new[] { 1 }));
            Assert.That(_GetIds(u => EmptyQueryableProperty.IsEmpty()), Is.EqualTo(new[] { 1 }));
            Assert.That(_GetIds(u => NotEmptyQueryable.IsEmpty()), Is.Empty);
        }
    }

    [Test]
    public void IsEmpty_CompiledQuery_IsEvaluatedOnEveryExecution()
    {
        _AddUsersWithNumbers(0);

        // Fully qualified, because `EF` is the namespace UltimateUtils.EF here.
        var countUsersIfNoPosts =
            Microsoft.EntityFrameworkCore.EF.CompileQuery((TestDbContext db) => db.Users.Count(u => db.Posts.IsEmpty()));

        int before = countUsersIfNoPosts(_db);
        _db.Posts.Add(new Post { Id = 1 });
        _db.SaveChanges();
        int after = countUsersIfNoPosts(_db);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(before, Is.EqualTo(1));
            Assert.That(after, Is.Zero);
        }
    }

    [Test]
    public void NestedCalls()
    {
        _AddUsers(
            new User { Id = 1, Posts = [new Post { Id = 1 }] },
            new User { Id = 2, Name = "a", Posts = [new Post { Id = 2 }] });

        // IsEven() is in the argument of IsEmpty(), and IsNullOrEmpty() is next to it.
        Assert.That(
            _GetIds(u => u.Posts.Where(p => p.Id.IsEven()).IsEmpty() && u.Name.IsNullOrEmpty()),
            Is.EqualTo(new[] { 1 }));
    }

    [Test]
    public void OutsideOfWhere()
    {
        _AddUsers(
            new User { Id = 1, Name = "a" },
            new User { Id = 2, Name = null });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(
                _db.Users.OrderByDescending(u => u.Name.IsNullOrEmpty()).Select(u => u.Id).ToList(),
                Is.EqualTo(new[] { 2, 1 }));

            Assert.That(
                _db.Users.OrderBy(u => u.Id).Select(u => u.Name.IsNullOrEmpty()).ToList(),
                Is.EqualTo(new[] { false, true }));
        }
    }

    [Test]
    public void UnsupportedMethod_Throws()
    {
        Assert.That(() => _GetIds(u => u.Number.IsPowerOfTwo()), Throws.InvalidOperationException);
    }

    [Test]
    public void WithoutUseUltimateUtils_Throws()
    {
        using var db = TestDbContext.Create(_connection, useUltimateUtils: false);

        Assert.That(() => db.Users.Where(u => u.Name.IsNullOrEmpty()).ToList(), Throws.InvalidOperationException);
    }

    #region private

    private void _AddUsers(params User[] users)
    {
        _db.Users.AddRange(users);
        _db.SaveChanges();
    }

    // The IDs are 1, 2, 3...
    private void _AddUsersWithNumbers(params int[] numbers)
    {
        _AddUsers(numbers.Select((number, i) => new User { Id = i + 1, Number = number }).ToArray());
    }

    private List<int> _GetIds(Expression<Func<User, bool>> predicate)
    {
        return _db.Users.Where(predicate).Select(u => u.Id).OrderBy(id => id).ToList();
    }

    // Checks the result, and that the SQL is the same as that of the expression the call stands for.
    private void _AssertUsers(
        Expression<Func<User, bool>> predicate,
        Expression<Func<User, bool>> equivalent,
        params int[] expectedIds)
    {
        Assert.That(_GetIds(predicate), Is.EqualTo(expectedIds), predicate.ToString());

        Assert.That(
            _db.Users.Where(predicate).ToQueryString(),
            Is.EqualTo(_db.Users.Where(equivalent).ToQueryString()),
            predicate.ToString());
    }

    #endregion
}
