# Ultimate Utils for EF Core

---

Includes all the features from [`UltimateUtils`](https://www.nuget.org/packages/UltimateUtils) since this package has a reference to it.
Please check the README of the package for details.

---

## ModelBuilder Extensions

`ApplyEntityTypeConfiguration<T>()` applies an `IEntityTypeConfiguration<TEntity>` without having to create it yourself:

```csharp
using UltimateUtils.EF.Extensions;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(user => user.Id);
    }
}

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.ApplyEntityTypeConfiguration<UserConfiguration>();     // Do this
    modelBuilder.ApplyConfiguration<User>(new UserConfiguration());     // instead of this
}
```

- The configuration class needs a public parameterless constructor.
- If it implements `IEntityTypeConfiguration<TEntity>` for several entity types, all of them are applied, using a single instance.
- It throws `InvalidOperationException` if the class does not implement `IEntityTypeConfiguration<TEntity>`.
- It returns the `ModelBuilder`, so calls can be chained.

---
