# Ultimate Utils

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

Some extensions to/from String
```csharp
s.ParseToInt()
c.ParseToInt()
n.ToBinaryString()
n.ToOctalString()
n.ToHexString()
```
where s is string, c is char, n is integer.

### 2.2 Enumerable Extensions

Where `items` is `IEnumerable<>`
```csharp
items.IsEmpty(); // this means the same as the line below
!items.Any();
```
You can use `.IsEmpty()` to check if the `items` is empty or not instead of `! Any()`.

### 2.3. Integer Extensions

```csharp
.IsEven()
.IsOdd()
.IsPositive()
.IsZero()
.IsNegative()
```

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

---

## 3. Null Helpers

```csharp
arg.EnsureNotNull()     -> throws if arg is null
arg.EnsuringNotNull()   -> throws if arg is null and return arg otherwise
```
The exception names the argument automatically (e.g. `request.Name.EnsureNotNull()` throws with `ParamName` `request.Name`).
You can still pass `paramName` to override it.

---

## 4. Utils

### 4.1. Math

There are some static helper methods for mathematics.

```csharp
UMath.GetGcd(a, b)
UMath.Gcd(a, b)
UMath.GetLcm(a, b)
UMath.Lcm(a, b)
UMath.GetPrimeFactorization(number)
UMath.PrimeFactorization(number)
```
You can pass `int` or `long` for `a`, `b` and `number`
