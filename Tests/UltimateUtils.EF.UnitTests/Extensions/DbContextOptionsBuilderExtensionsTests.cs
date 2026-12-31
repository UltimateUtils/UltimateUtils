using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using UltimateUtils.EF.Extensions;
using UltimateUtils.Extensions;

namespace UltimateUtils.EF.UnitTests.Extensions;

public class DbContextOptionsBuilderExtensionsTests
{
    [Test]
    public void UseUltimateUtils_ReturnsTheSameBuilder()
    {
        var builder = new DbContextOptionsBuilder();
        var genericBuilder = new DbContextOptionsBuilder<TestDbContext>();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(builder.UseUltimateUtils(), Is.SameAs(builder));
            Assert.That(genericBuilder.UseUltimateUtils(), Is.SameAs(genericBuilder));
        }
    }

    [Test]
    public void UseUltimateUtils_CalledTwice_Works()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options =
            new DbContextOptionsBuilder<TestDbContext>()
                .UseSqlite(connection)
                .UseUltimateUtils()
                .UseUltimateUtils()
                .Options;

        using var db = new TestDbContext(options);
        db.Database.EnsureCreated();

        Assert.That(db.Users.Where(u => u.Name.IsNullOrEmpty()).ToList(), Is.Empty);
    }

    // EF Core would otherwise build (and never release) an internal service provider for every context.
    [Test]
    public void UseUltimateUtils_ContextsShareAnInternalServiceProvider()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        using var first = TestDbContext.Create(connection);
        using var second = TestDbContext.Create(connection);

        // IModelSource is a singleton in the internal service provider.
        Assert.That(second.GetService<IModelSource>(), Is.SameAs(first.GetService<IModelSource>()));
    }
}
