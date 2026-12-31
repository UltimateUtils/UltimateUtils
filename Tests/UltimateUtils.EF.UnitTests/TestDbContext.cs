using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using UltimateUtils.EF.Extensions;

namespace UltimateUtils.EF.UnitTests;

internal sealed class TestDbContext(DbContextOptions<TestDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<Post> Posts => Set<Post>();

    /// <summary>
    /// Creates a context on <paramref name="connection"/>, building new options each time.
    /// </summary>
    public static TestDbContext Create(SqliteConnection connection, bool useUltimateUtils = true)
    {
        var builder = new DbContextOptionsBuilder<TestDbContext>().UseSqlite(connection);

        if (useUltimateUtils)
            builder.UseUltimateUtils();

        return new TestDbContext(builder.Options);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.HasMany(u => u.Posts).WithOne(p => p.User).HasForeignKey(p => p.UserId);
            user.HasOne(u => u.BestPost).WithMany().HasForeignKey(u => u.BestPostId);
            user.Property(u => u.Rating).HasConversion(rating => rating!.Value.Value, value => new Rating(value));
        });
    }
}

internal sealed class User
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int Number { get; set; }

    public int? Age { get; set; }

    public Rating? Rating { get; set; }

    public int? BestPostId { get; set; }

    public Post? BestPost { get; set; }

    public List<Post> Posts { get; set; } = [];
}

internal sealed class Post
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public User? User { get; set; }
}

// Has no == operator on purpose.
internal readonly struct Rating(int value)
{
    public int Value { get; } = value;
}
