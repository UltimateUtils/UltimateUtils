# Ultimate Utils

---

Install the major version that matches your .NET version: 8.x for .NET 8, 9.x for .NET 9, 10.x for .NET 10, and 11.x for .NET 11.

---

## 1. Pagination

Moved to `UltimatePagination` package

https://github.com/UltimateUtils/UltimatePagination

https://www.nuget.org/packages/UltimatePagination/
https://www.nuget.org/packages/UltimatePagination.Abstraction/
https://www.nuget.org/packages/UltimatePagination.EF/

---

## 2. Extensions

### 2.1. String Extensions

🔴 DON'T
```csharp
string.IsNullOrEmpty(arg);
string.IsNullOrWhiteSpace(arg);
!string.IsNullOrEmpty(arg);
!string.IsNullOrWhiteSpace(arg);
string.Join(separator, items);
```

🟢 DO
```csharp
arg.IsNullOrEmpty();
arg.IsNullOrWhiteSpace();
!arg.IsNullOrEmpty();
!arg.IsNullOrWhiteSpace();
items.JoinToString(separator);
```

⚠️ In EF Core queries, these methods cannot be translated to SQL by default: `Where(user => user.Name.IsNullOrEmpty())` throws `InvalidOperationException`.
See [Using the extensions in EF Core queries](#6-using-the-extensions-in-ef-core-queries).

Some extensions to/from String
```csharp
s.ParseToInt()
c.ParseToInt()
s.TryParseToInt(out var result)
c.TryParseToInt(out var result)
n.ToBinaryString()
n.ToOctalString()
n.ToHexString()
```
where s is string, c is char, n is integer.
`ParseToInt()` and `TryParseToInt()` also accept `NumberStyles` and `IFormatProvider`.

`JoinToString()` formats items that are not strings with the current culture, the same as `string.Join()`:
in de-DE, `new[] { 1.5, 2.5 }.JoinToString(",")` gives `1,5,2,5`.

### 2.2 Enumerable Extensions

Where `items` is `IEnumerable<>`
```csharp
items.IsEmpty(); // this means the same as the line below
!items.Any();
```
You can use `.IsEmpty()` to check if the `items` is empty or not instead of `! Any()`.

It also works on `IQueryable<>`: when you call it on the query itself, the query provider translates it the same way as `!items.Any()` (e.g. to `EXISTS` in SQL).
To use it inside a query, as in `Where(user => user.Posts.IsEmpty())`, see [Using the extensions in EF Core queries](#6-using-the-extensions-in-ef-core-queries).

### 2.3. Integer Extensions

```csharp
.IsEven()
.IsOdd()
.IsPositive()
.IsZero()
.IsNegative()
.IsPowerOfTwo()
.IsPrime()
.IsInRangeExclusively(left, right) // left < n && n < right
.IsInRangeInclusively(left, right) // left <= n && n <= right
```
These are for `int` only.

### 2.4. DateTime Extensions

Fluent Construction for DateTime:

```csharp
var d1 = 2025.January(24);
var d2 = 2025.Jan(24);
var d3 = new DateTime(2025, 1, 24);
```
`d1`, `d2` and `d3` are the same.

You can append `Time` with `.At()` extension method overloads as follows.

```csharp
var d3 = 2025.Jan(24).At(14, 47, 39);
```
It's 2:47:39 PM on Jan 24th in 2025.

You can optionally specify `millisecond`, `microsecond`, `DateTimeKind` with `.At()` overloads.
Without `DateTimeKind`, the `Kind` of the date is kept: `DateTime.UtcNow.At(9, 0, 0)` is 9 AM UTC today.

You can specify `Calendar` with `.In()` method as follows:

```csharp
var d4 = 2025.Jan(24).At(14, 47, 39).In(new KoreanLunisolarCalendar());
```

`.In()` does not convert between calendars: it reads the numbers as a date in that calendar, the same as `new DateTime(2025, 1, 24, 14, 47, 39, calendar)`.
The month is therefore the calendar's month number (in lunisolar calendars, months after a leap month are shifted by one),
and dates that do not exist in the Gregorian calendar, such as February 30, need the `DateTime` constructor.

### 2.5. TimeSpan Extensions

Fluent Construction for TimeSpan:

```csharp
var t1 = 2.Hours(13.Minutes(42.Seconds()));
var t2 = 2.Hours(13.Minutes(), 42.Seconds());
var t3 = new TimeSpan(2, 13, 42);
```

`t1`, `t2`, `t3` are the same.

### 2.6. Float/Double/Decimal Extensions

Where `num` is of type float/double/decimal, you can do the following:

```csharp
num.IsNegative()
num.IsPositive()
num.IsInteger()
num.IsEvenInteger()
num.IsOddInteger()
num.Abs()
num.Ceiling()
num.Floor()
```

The following are for float/double only:

```csharp
num.IsFinite()
num.IsInfinity()
num.IsNaN()
num.IsNegativeInfinity()
num.IsPositiveInfinity()
num.IsPowerOfTwo()
num.Pow(power)
num.RootN(n)
num.Sqrt()
```

`IsPositive()` and `IsNegative()` mean `> 0` and `< 0`, the same as for integers: zero (including `-0.0`) and `NaN` are neither.
This differs from .NET's `double.IsPositive()`/`double.IsNegative()`, which only check the sign bit.

⚠️ Put a negative literal in parentheses. In C#, a method call binds more tightly than the minus sign,
so without them the method is called on the positive number and the result is negated:

```csharp
(-1.5).Floor() // -2
-1.5.Floor()   // -1 (!) the same as -(1.5.Floor())

(-2.5).Abs()   // 2.5
-2.5.Abs()     // -2.5 (!)
```

Variables are not affected: `num.Floor()` is `-2` when `num` is `-1.5`.

You can do `Parse()` and `TryParse()` in fluent manner as follows:

```csharp
s.ParseToFloat()
s.ParseToDouble()
s.ParseToDecimal()
s.TryParse(out float result)
s.TryParse(out double result)
s.TryParse(out decimal result)
```
where `s` is string. You can optionally specify `NumberStyles` and `IFormatProvider` in some overloads.

#### Culture

Since 6.0.0, parsing uses `CultureInfo.InvariantCulture` unless you pass a provider, so the result does not depend on the culture of the machine.
This applies to `ParseToFloat/Double/Decimal()`, `TryParse()`, `TryParseToFloat/Double/Decimal()`, `ParseToInt()`, `TryParseToInt()`
and the string conversions in [3.1](#31-string---numbers) (`s.ToInt()`, `s.ToLong()`, ...).

```csharp
"1.5".ParseToDouble()                             // 1.5 on every machine
"1,5".ParseToDouble(new CultureInfo("de-DE"))     // 1.5
"1,5".ParseToDouble()                             // 15 (!) `,` is the thousands separator in the invariant culture
```

⚠️ For text typed by users, pass their culture explicitly. As the last line shows, input in another culture's format
may be parsed to a wrong number instead of failing.

An explicit `null` provider means the current culture, the same as in .NET.

**Migrating from 5.x**: the code still compiles (with three exceptions, see below), but calls without a provider used to follow `CultureInfo.CurrentCulture`.

⚠️ Some input now silently gives a different number, with no compile error and no exception:

```csharp
// When the current culture is de-DE
"1,5".ParseToDouble() // 5.x: 1.5, 6.0.0: 15 (!)
"1.5".ParseToDouble() // 5.x: 15,  6.0.0: 1.5
```

Before upgrading, check every call without a provider that may receive text in a culture-specific format.
To keep the 5.x behavior, pass the current culture explicitly:

```csharp
s.ParseToDouble(CultureInfo.CurrentCulture)
s.TryParse(CultureInfo.CurrentCulture, out double result)
s.TryParseToDouble(CultureInfo.CurrentCulture, out var result)
s.ToInt(CultureInfo.CurrentCulture)
```

The first exception is a bare `default` as the provider of `TryParse()`, `TryParseToFloat/Double/Decimal()`,
or `ParseToFloat/Double/Decimal()` on spans. It is now ambiguous with the new `NumberStyles` overloads (CS0121), so write `null` instead:

```csharp
s.TryParse(default, out double result); // error CS0121
s.TryParse(null, out double result);    // OK, uses the current culture

span.ParseToDouble(default); // error CS0121
span.ParseToDouble(null);    // OK, uses the current culture
```

The second is `ParseToInt` used without calling it where no specific delegate type is given: assigned to a `var` or `Delegate`,
put in an implicitly typed array, or passed to a generic parameter `T`. It now has several overloads, so write the delegate type:

```csharp
var parse = s.ParseToInt;       // error CS8917
Delegate parse = s.ParseToInt;  // error CS8917
Func<int> parse = s.ParseToInt; // OK

var parsers = new[] { s.ParseToInt };           // error CS0826
var parsers = new Func<int>[] { s.ParseToInt }; // OK
```

The third is a bare `null` passed as the text when you call `ParseToInt()` or `ParseToFloat/Double/Decimal()` as a static method,
e.g. in a test that expects an exception. It is now ambiguous with the new span overloads (CS0121), so cast it to `string`:

```csharp
DoubleExtensions.ParseToDouble(null!);         // error CS0121
DoubleExtensions.ParseToDouble((string)null!); // OK, throws ArgumentNullException
```

⚠️ `ToString()` without a provider still follows the current culture, so its output may no longer parse back to the same number.
Format with the invariant culture too:

```csharp
// When the current culture is de-DE
1.5.ToString().ParseToDouble()                             // 15 (!) "1,5" is read as 15
1.5.ToString(CultureInfo.InvariantCulture).ParseToDouble() // 1.5
```

Integers are affected too: some cultures (such as sv-SE, fa-IR and ar-SA) do not write the minus sign as a plain `-`,
so negative numbers fail to parse:

```csharp
// When the current culture is sv-SE
(-5).ToString().ParseToInt()                             // FormatException (!) the minus sign is U+2212
(-5).ToString(CultureInfo.InvariantCulture).ParseToInt() // -5
```

Infinity is affected in most cultures, including en-US: they write it as `∞`, but the invariant culture only reads `Infinity`:

```csharp
// When the current culture is en-US
double.PositiveInfinity.ToString().ParseToDouble()                             // FormatException (!) the text is "∞"
double.PositiveInfinity.ToString(CultureInfo.InvariantCulture).ParseToDouble() // double.PositiveInfinity
```

The same applies to numbers already stored as text in a culture-specific format: pass that culture when you parse them.

⚠️ Libraries built against 5.x must be recompiled. Until then, their `ParseToFloat/Double/Decimal()` calls on spans
that omit the provider keep using the current culture, because the old default (`null`) is compiled into the caller.
Their other calls without a provider (such as `ParseToDouble()` on strings, `TryParse()` or `s.ToInt()`) switch to the invariant culture
as soon as 6.0.0 is loaded, even without recompiling, so one library can mix both behaviors.

⚠️ With `TryParse`, always write the type of `result`. `TryParse` exists for float, double and decimal alike,
so `out var` cannot tell them apart and the call does not compile (CS0121, ambiguous call):

🔴 DON'T
```csharp
s.TryParse(out var result); // error CS0121
```

🟢 DO
```csharp
s.TryParse(out double result);
```

If you prefer `out var`, use the methods that name the type:

```csharp
s.TryParseToFloat(out var result)
s.TryParseToDouble(out var result)
s.TryParseToDecimal(out var result)
```

### 2.7. Json Serialization Extensions

```csharp
value.Serialize(options); // Do this
JsonSerializer.Serialize(value, options); // instead of this
```

The methods above are identical.
There is a convenience method for "camelCase" key as follows.

```csharp
value.SerializeWithCamelCaseKey(indented: true);
value.SerializeWithCamelCaseKey(indented: false);
```

Dictionary keys are converted too, so keys such as `"Id"` and `"id"` in the same dictionary end up as duplicate `"id"` keys.
If the dictionary keys are data, keep them as they are and convert only the property names:

```csharp
value.SerializeWithCamelCaseKey(indented: false, convertDictionaryKeys: false);
```

### 2.8. Guid Extensions

```csharp
str.ToGuid();
```

`ToGuid()` method on string value returns Guid object from the string representation. It throws exception if not successful.

### 2.9. Enum Extensions

```csharp
"Monday".ToEnum<DayOfWeek>()                   // DayOfWeek.Monday
"monday".ToEnum<DayOfWeek>(ignoreCase: true)   // DayOfWeek.Monday
"1".ToEnum<DayOfWeek>()                        // ArgumentException: only names are accepted, not numbers

a.ConvertEnum<A, B>()                          // the member of B with the same name as `a`
a.ConvertEnum<A, B>(ignoreCase: true)
```

For a `[Flags]` enum, `ToEnum()` also accepts comma-separated names, e.g. `"Read, Write"`.

`ConvertEnum()` matches members by **name**, not by underlying value. To convert by value, cast instead: `(B)(int)a`.
It throws `ArgumentException` if `B` has no matching member. When `a` is a nullable enum, `null` is converted to `null`.

A value that has no name in `A`, e.g. `(A)5`, throws `ArgumentException`.
This includes a `[Flags]` combination with any undefined bit.

Combinations of `[Flags]` members are supported if both enums are `[Flags]`.
In that case, a zero member such as `None = 0` is converted to `0` even if `B` has no member with that name.
Likewise, `(A)0` is converted to `0` even if `A` has no zero member. This is the only value without a name that does not throw.

If the value has aliases (several names for the same value) in `A`, all of them are tried:
`HttpStatusCode.Redirect` matches a member of `B` named `Redirect` or `Found`.
If they match members of `B` with different values, it throws `ArgumentException`, because the value does not record which name was used.

**Migrating from 6.x**: since 7.0.0, both methods match by name only. The code still compiles, but these now throw `ArgumentException`:

- `ToEnum()` with a number: `"1".ToEnum<DayOfWeek>()` used to return `DayOfWeek.Monday`.
  This includes `"0"`, which `ToString()` gives for a `[Flags]` value with no flags set if the enum has no zero member.
  To accept numbers, use `Enum.Parse<T>()`, which also accepts undefined values, or parse the number and cast it.
- `ConvertEnum()` with a value that has no name in `A` (except `0` between `[Flags]` enums): it used to be matched by its number, which could give an unrelated member of `B`.
  To convert by value, cast: `(B)(int)a`.
- `ConvertEnum()` with a value whose aliases in `A` match members of `B` with different values:
  it used to return one of them, not necessarily the one you wrote.

### 2.10. HttpStatusCode Extensions

```csharp
HttpStatusCode.NotFound.GetReferenceDocumentUrl()
// "https://tools.ietf.org/html/rfc9110#section-15.5.5"
```

It returns the URL of the section of RFC 9110 that defines the status code,
or `null` for a status code that RFC 9110 does not define (e.g. 429).

---

## 3. Convertors

### 3.1. string -> numbers

```csharp
s.ToInt()
s.ToInt(IFormatProvider?)
f.ToInt()
d.ToInt()
dc.ToInt()

s.ToShort()
s.ToShort(IFormatProvider?)
f.ToShort()
d.ToShort()
dc.ToShort()

s.ToLong()
s.ToLong(IFormatProvider?)
f.ToLong()
d.ToLong()
dc.ToLong()

s.ToUInt()
s.ToUInt(IFormatProvider?)
f.ToUInt()
d.ToUInt()
dc.ToUInt()

s.ToUShort()
s.ToUShort(IFormatProvider?)
f.ToUShort()
d.ToUShort()
dc.ToUShort()

s.ToULong()
s.ToULong(IFormatProvider?)
f.ToULong()
d.ToULong()
dc.ToULong()
```
where `s` is string, `f` is float, `d` is double, `dc` is decimal.
`U` means `unsigned` as in `ToUInt` meaning `to unsigned int`.

The string conversions use the invariant culture unless you pass a provider (see [Culture](#culture)),
and return `0` when `s` is `null`.

The float/double/decimal conversions round to the nearest integer, and a value halfway between two integers to the even one:
`2.5.ToInt()` is `2` and `3.5.ToInt()` is `4`. A cast truncates instead.

### 3.2. Date and time types

```csharp
dateTime.ToDateOnly()
dateTime.ToTimeOnly()
dateTime.ToDateTimeOffset()
dateTime.ToDateTimeOffset(offset)

timeSpan.ToTimeOnly()

dateOnly.ToDateTime()               // at midnight
dateOnly.ToDateTime(timeOnly)
dateOnly.ToDateTimeOffset()         // at midnight
dateOnly.ToDateTimeOffset(offset)   // at midnight
```

Without `offset`, `ToDateTimeOffset()` uses the offset of the machine's local time zone, or zero if the `Kind` of `dateTime` is `Utc`.
`offset` does not convert the time. It throws `ArgumentException` if it contradicts the `Kind`:
a `Utc` date only accepts zero, and a `Local` date only accepts the local offset.

It throws `ArgumentOutOfRangeException` if the time in UTC is out of range,
e.g. `DateOnly.MinValue.ToDateTimeOffset()` in a time zone ahead of UTC.

---

## 4. Null Helpers

```csharp
arg.EnsureNotNull()     -> throws if arg is null
arg.EnsuringNotNull()   -> throws if arg is null and return arg otherwise
```
The exception names the argument automatically (e.g. `request.Name.EnsureNotNull()` throws with `ParamName` `request.Name`).
You can still pass `paramName` to override it.

```csharp
arg.IsNull()      // arg is null
arg.IsNotNull()   // arg is not null
```
These work on any type, including nullable value types such as `int?`. The compiler's null analysis understands them,
so `arg` is known to be non-null after `if (arg.IsNotNull())`.

---

## 5. Utils

### 5.1. Math

There are some static helper methods for mathematics.

```csharp
UMath.GetGcd(a, b)
UMath.Gcd(a, b)
UMath.GetLcm(a, b)
UMath.Lcm(a, b)
UMath.GetPrimeFactorization(number)
UMath.PrimeFactorization(number)
UMath.Pow(n, power)
```
You can pass `int` or `long` for `a`, `b` and `number`.

`PrimeFactorization()` uses trial division, so a `long` with a very large prime factor can take many seconds.
Limit the size of `number` if it comes from outside.

`UMath.Pow()` takes `int`s and returns the exact result as `long`.
It throws `OverflowException` if the result does not fit in `long`, and `ArgumentOutOfRangeException` if `power` is negative.

---

## 6. Using the extensions in EF Core queries

EF Core does not know the methods of this package, so it throws `InvalidOperationException`
when one is called on a column where SQL is needed, such as in `Where` or `OrderBy`:

```csharp
db.Users.Where(user => user.Name.IsNullOrEmpty()) // InvalidOperationException
```

To make the common ones work, install [`UltimateUtils.EF`](https://www.nuget.org/packages/UltimateUtils.EF) and call `UseUltimateUtils()`
when you configure the context. Its [README](https://github.com/UltimateUtils/UltimateUtils/blob/main/UltimateUtils/UltimateUtils.EF/README.md) lists the supported methods.
Without it, write the original expression, e.g. `string.IsNullOrEmpty(user.Name)` or `!user.Posts.Any()`.
