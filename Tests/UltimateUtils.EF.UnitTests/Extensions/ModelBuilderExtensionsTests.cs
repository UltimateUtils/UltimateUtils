using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UltimateUtils.EF.Extensions;

namespace UltimateUtils.EF.UnitTests.Extensions;

public class ModelBuilderExtensionsTests
{
    private const string AnnotationName = "ConfiguredBy";

    [Test]
    public void ApplyEntityTypeConfiguration_AppliesTheConfiguration()
    {
        var modelBuilder = new ModelBuilder();

        var returned = modelBuilder.ApplyEntityTypeConfiguration<UserConfiguration>();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(returned, Is.SameAs(modelBuilder));
            Assert.That(_GetAnnotation<User>(modelBuilder), Is.InstanceOf<UserConfiguration>());
            Assert.That(modelBuilder.Model.FindEntityType(typeof(Post)), Is.Null);
        }
    }

    [Test]
    public void ApplyEntityTypeConfiguration_SeveralEntityTypes_AppliesAllWithASingleInstance()
    {
        var modelBuilder = new ModelBuilder();

        modelBuilder.ApplyEntityTypeConfiguration<UserAndPostConfiguration>();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(_GetAnnotation<User>(modelBuilder), Is.InstanceOf<UserAndPostConfiguration>());
            Assert.That(_GetAnnotation<Post>(modelBuilder), Is.SameAs(_GetAnnotation<User>(modelBuilder)));
        }
    }

    [Test]
    public void ApplyEntityTypeConfiguration_NotAConfiguration_Throws()
    {
        Assert.That(
            () => new ModelBuilder().ApplyEntityTypeConfiguration<NotAConfiguration>(),
            Throws.InvalidOperationException.With.Message.Contains(nameof(NotAConfiguration)));
    }

    [Test]
    public void ApplyEntityTypeConfiguration_ConfigureThrows_DoesNotWrapTheException()
    {
        Assert.That(
            () => new ModelBuilder().ApplyEntityTypeConfiguration<ThrowingConfiguration>(),
            Throws.TypeOf<NotSupportedException>());
    }

    #region private

    private static object? _GetAnnotation<TEntity>(ModelBuilder modelBuilder)
    {
        return modelBuilder.Model.FindEntityType(typeof(TEntity))?.FindAnnotation(AnnotationName)?.Value;
    }

    // These leave themselves in the model, so that the tests can see which instance was used.
    private sealed class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasAnnotation(AnnotationName, this);
        }
    }

    private sealed class UserAndPostConfiguration : IEntityTypeConfiguration<User>, IEntityTypeConfiguration<Post>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasAnnotation(AnnotationName, this);
        }

        public void Configure(EntityTypeBuilder<Post> builder)
        {
            builder.HasAnnotation(AnnotationName, this);
        }
    }

    private sealed class ThrowingConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            throw new NotSupportedException();
        }
    }

    private sealed class NotAConfiguration;

    #endregion
}
