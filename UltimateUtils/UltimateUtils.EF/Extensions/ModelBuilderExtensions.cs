using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace UltimateUtils.EF.Extensions;

public static class ModelBuilderExtensions
{
    /// <summary>
    /// Applies the configuration <typeparamref name="T"/> without having to name its entity type.
    /// </summary>
    /// <remarks>
    /// If <typeparamref name="T"/> implements <see cref="IEntityTypeConfiguration{TEntity}"/> for several entity types,
    /// all of them are applied, using a single instance of <typeparamref name="T"/>.
    /// </remarks>
    /// <typeparam name="T">A class implementing <see cref="IEntityTypeConfiguration{TEntity}"/>.</typeparam>
    /// <exception cref="InvalidOperationException">
    /// <typeparamref name="T"/> does not implement <see cref="IEntityTypeConfiguration{TEntity}"/>.
    /// </exception>
    public static ModelBuilder ApplyEntityTypeConfiguration<T>(this ModelBuilder modelBuilder)
        where T : class, new()
    {
        var entityTypes =
            typeof(T)
                .GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEntityTypeConfiguration<>))
                .Select(i => i.GetGenericArguments().Single())
                .ToList();

        if (entityTypes.Count == 0)
            throw new InvalidOperationException($"Type '{typeof(T).FullName}' does not implement IEntityTypeConfiguration.");

        var methodInfo =
            typeof(ModelBuilder).GetMethod(nameof(ModelBuilder.ApplyConfiguration))
            ?? throw new InvalidOperationException($"Method '{nameof(ModelBuilder.ApplyConfiguration)}' does not exist in 'ModelBuilder'.");

        var configuration = new T();

        foreach (var entityType in entityTypes)
        {
            // DoNotWrapExceptions: an exception thrown by `Configure` reaches the caller as it is,
            // not inside a TargetInvocationException.
            methodInfo
                .MakeGenericMethod(entityType)
                .Invoke(modelBuilder, BindingFlags.DoNotWrapExceptions, binder: null, [configuration], culture: null);
        }

        return modelBuilder;
    }
}
