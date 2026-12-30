# Ultimate Utils for EF Core

---

Install the major version that matches your .NET version: 8.x for .NET 8, 9.x for .NET 9, 10.x for .NET 10, and 11.x for .NET 11.

---

Includes all the features from [`UltimateUtils`](https://www.nuget.org/packages/UltimateUtils) since this package has a reference to it.
Please check the README of the package for details.

---

## Using UltimateUtils extensions in queries

By default, EF Core cannot translate the extension methods of `UltimateUtils` to SQL.
Call `UseUltimateUtils()` when you configure the context to make the methods below work in queries:

```csharp
using UltimateUtils.EF.Extensions;

services.AddDbContext<AppDbContext>(options =>
    options
        .UseNpgsql(connectionString) // or any other provider
        .UseUltimateUtils());
```

```csharp
using UltimateUtils.Extensions;

db.Users.Where(user => user.Name.IsNullOrEmpty()) // WHERE "Name" IS NULL OR "Name" = ''
db.Users.Where(user => user.Posts.IsEmpty())      // WHERE NOT EXISTS (SELECT 1 FROM "Posts" ...)
```

Supported methods:

| Type | Methods |
|---|---|
| `string` | `IsNullOrEmpty()`, `IsNullOrWhiteSpace()`, `IsNotNullOrEmpty()`, `IsNotNullOrWhiteSpace()` |
| any | `IsNull()`, `IsNotNull()` |
| `IEnumerable<>`, `IQueryable<>` | `IsEmpty()` |
| `int` | `IsEven()`, `IsOdd()`, `IsPositive()`, `IsZero()`, `IsNegative()`, `IsInRangeExclusively()`, `IsInRangeInclusively()` |

- Each call is replaced by the expression it stands for (e.g. `string.IsNullOrEmpty(user.Name)`), so the SQL is the same as if you had written that.
- `IsEmpty()` is for collections and queries. For a `string` column, use `IsNullOrEmpty()`: `user.Name.IsEmpty()` cannot be translated.
- When the number can be `NULL` in the database (e.g. `user.Age!.Value` or `post.User!.Age`, where `Age` or `User` may be missing), neither `IsOdd()` nor `IsEven()` matches the `NULL` rows, but `!IsOdd()` and `!IsEven()` do. To get only odd numbers, use `IsOdd()` rather than `!IsEven()`, and vice versa.
- ⚠️ In EF Core 8, `IsPositive()`, `IsNegative()`, `IsInRangeExclusively()` and `IsInRangeInclusively()` behave differently when the number is `NULL` in the database: negated (e.g. `!IsPositive()`), they do not match the `NULL` rows, and in `Select` they throw `InvalidOperationException`. Since EF Core 9, the negated calls match the `NULL` rows, and `Select` gives `false`. The same goes for the original expressions, e.g. `!(user.Age!.Value > 0)`.
- Other methods of `UltimateUtils` still throw `InvalidOperationException` when they have to be translated.
- ⚠️ Query filters (`HasQueryFilter`) are not supported, because EF Core adds them to the query later. Write the original expression there.
- ⚠️ Since EF Core 10, `UseUltimateUtils()` cannot be combined with `UseInternalServiceProvider()`: EF Core throws `InvalidOperationException`, because it does not allow adding this kind of interceptor to a service provider it did not build. Remove the call to `UseInternalServiceProvider()`, or write the original expressions instead of calling `UseUltimateUtils()`.
- ⚠️ In EF Core 8 and 9, the two can be combined, but then write `!db.Posts.Any()` instead of `db.Posts.IsEmpty()` in compiled queries (`EF.CompileQuery`): `IsEmpty()` on a query that does not depend on the row keeps returning the result of the first execution.
- ⚠️ Since EF Core 9, do not call `IsEmpty()` in a query on an in-memory collection wrapped with `AsQueryable()` (e.g. `var items = list.AsQueryable();`): it throws `InvalidOperationException` if the collection is empty, and in EF Core 9 and 10 `NullReferenceException` if it is not. `!items.Any()` does the same. Call `IsEmpty()` on the `List<T>` itself, or before the query and use the result.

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
