using System.Diagnostics.CodeAnalysis;

namespace UltimateUtils.Extensions;

public static class EnumExtensions
{
    /// <summary>
    /// Converts <paramref name="input"/>, the name of a member, to <typeparamref name="TEnum"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Only names are accepted. A number throws even if its value is defined, unlike in <see cref="Enum.Parse{TEnum}(string)"/>:
    /// <c>"1".ToEnum&lt;DayOfWeek&gt;()</c> does not return <c>DayOfWeek.Monday</c>.
    /// </para>
    /// <para>
    /// For a [Flags] enum, comma-separated names are accepted too, e.g. <c>"Read, Write"</c>.
    /// </para>
    /// </remarks>
    /// <param name="input">The name to convert.</param>
    /// <param name="ignoreCase"><see langword="true"/> to match member names case-insensitively. An exact match is preferred.</param>
    /// <returns>The <typeparamref name="TEnum"/> value that <paramref name="input"/> names.</returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="input"/> is <see langword="null"/> or is not the name of a member of <typeparamref name="TEnum"/>.
    /// </exception>
    public static TEnum ToEnum<TEnum>(this string input, bool ignoreCase = false)
        where TEnum : struct, Enum
    {
        return
            _TryParse(input, ignoreCase, out TEnum result)
                ? result
                : throw _CannotConvert<TEnum>(input);
    }

    /// <summary>
    /// Converts <paramref name="input"/> to the <typeparamref name="TEnumTo"/> member with the same <b>name</b>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Members are matched by name, not by underlying value: with <c>enum A { X, Y }</c> and <c>enum B { Y, X }</c>,
    /// <c>A.X.ConvertEnum&lt;A, B&gt;()</c> returns <c>B.X</c> (value 1), not <c>B.Y</c> (value 0).
    /// To convert by value, cast instead: <c>(B)(int)a</c>.
    /// </para>
    /// <para>
    /// A combination of [Flags] members converts member by member, so every name must exist in <typeparamref name="TEnumTo"/>,
    /// and <typeparamref name="TEnumTo"/> must be a [Flags] enum.
    /// A member that combines others (e.g. <c>ReadWrite = Read | Write</c>) and has no counterpart in
    /// <typeparamref name="TEnumTo"/> is converted through the members it consists of, if both enums are [Flags].
    /// Likewise, a zero member (e.g. <c>None = 0</c>) without a counterpart is converted to <c>0</c>, that is, no flags set,
    /// even if the zero member of <typeparamref name="TEnumTo"/> has another name.
    /// A value with no name in <typeparamref name="TEnumFrom"/> (e.g. <c>(A)5</c>), or a combination with any undefined bit,
    /// is never matched by its number: it throws.
    /// The only exception is <c>0</c> when both enums are [Flags]: it is converted to <c>0</c>
    /// even if <typeparamref name="TEnumFrom"/> has no zero member.
    /// </para>
    /// <para>
    /// If the value has aliases (several names for the same value) in <typeparamref name="TEnumFrom"/>, all of them are tried,
    /// because the value does not record which name was used: <c>HttpStatusCode.Redirect</c> matches a member named
    /// <c>Redirect</c> or <c>Found</c>. If they match members of <typeparamref name="TEnumTo"/> with different values, it throws.
    /// </para>
    /// </remarks>
    /// <param name="input">The value to convert.</param>
    /// <param name="ignoreCase"><see langword="true"/> to match member names case-insensitively. An exact match is preferred.</param>
    /// <returns>The <typeparamref name="TEnumTo"/> member with the same name as <paramref name="input"/>.</returns>
    /// <exception cref="ArgumentException">
    /// <typeparamref name="TEnumTo"/> has no member matching <paramref name="input"/>,
    /// or aliases of <paramref name="input"/> match members with different values.
    /// </exception>
    public static TEnumTo ConvertEnum<TEnumFrom, TEnumTo>(this TEnumFrom input, bool ignoreCase = false)
        where TEnumFrom : struct, Enum
        where TEnumTo : struct, Enum
    {
        return input._ConvertEnum<TEnumFrom, TEnumTo>(ignoreCase);
    }

    /// <summary>
    /// Converts <paramref name="input"/> to the <typeparamref name="TEnumTo"/> member with the same <b>name</b>,
    /// or returns <see langword="null"/> when <paramref name="input"/> is <see langword="null"/>.
    /// </summary>
    /// <remarks>
    /// Members are matched by name, not by underlying value, as in
    /// <see cref="ConvertEnum{TEnumFrom, TEnumTo}(TEnumFrom, bool)"/>.
    /// </remarks>
    /// <param name="input">The value to convert.</param>
    /// <param name="ignoreCase"><see langword="true"/> to match member names case-insensitively. An exact match is preferred.</param>
    /// <returns>
    /// The <typeparamref name="TEnumTo"/> member with the same name as <paramref name="input"/>,
    /// or <see langword="null"/> when <paramref name="input"/> is <see langword="null"/>.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// <typeparamref name="TEnumTo"/> has no member matching <paramref name="input"/>,
    /// or aliases of <paramref name="input"/> match members with different values.
    /// </exception>
    public static TEnumTo? ConvertEnum<TEnumFrom, TEnumTo>(this TEnumFrom? input, bool ignoreCase = false)
        where TEnumFrom : struct, Enum
        where TEnumTo : struct, Enum
    {
        return input?._ConvertEnum<TEnumFrom, TEnumTo>(ignoreCase);
    }

    #region private

    private static TEnumTo _ConvertEnum<TEnumFrom, TEnumTo>(this TEnumFrom input, bool ignoreCase)
        where TEnumFrom : struct, Enum
        where TEnumTo : struct, Enum
    {
        string name = input.ToString();

        // ToString() writes a value it has no names for as a number, which _TryConvertNames rejects. That includes a combination
        // of members that share bits (e.g. AB = 3 and BC = 6 make "7"), which _TryConvertFlags can still convert.
        if (_TryConvertNames<TEnumFrom, TEnumTo>(name, ignoreCase, out TEnumTo result)
            || _TryConvertFlags(input, ignoreCase, out result))
        {
            return result;
        }

        throw _CannotConvert<TEnumTo>(name);
    }

    // Enum.TryParse also accepts any number ("999") and comma-separated names, which it ORs together
    // even for a non-[Flags] enum ("Monday,Tuesday" becomes Wednesday).
    // Accept only a single name, or for a [Flags] enum, a combination of names.
    private static bool _TryParse<TEnum>(string? input, bool ignoreCase, out TEnum result)
        where TEnum : struct, Enum
    {
        result = default;

        if (input is null)
            return false;

        string[] parts = input.Split(',');

        if (parts.Length > 1 && !_IsFlags<TEnum>())
            return false;

        string[] memberNames = Enum.GetNames<TEnum>();
        List<string> names = [];

        foreach (string part in parts)
        {
            if (_FindMemberName(memberNames, part.Trim(), ignoreCase) is not { } name)
                return false;

            names.Add(name);
        }

        return Enum.TryParse(string.Join(',', names), out result);
    }

    // Prefers the exact name: Enum.TryParse with ignoreCase takes the first match,
    // so with `enum { Foo = 1, foo = 2 }` it reads "foo" as Foo.
    private static string? _FindMemberName(string[] memberNames, string name, bool ignoreCase)
    {
        if (memberNames.Contains(name))
            return name;

        return
            ignoreCase
                ? memberNames.FirstOrDefault(memberName => memberName.Equals(name, StringComparison.OrdinalIgnoreCase))
                : null;
    }

    // Converts what ToString() gave: a single name, or comma-separated names for a [Flags] combination.
    private static bool _TryConvertNames<TEnumFrom, TEnumTo>(string input, bool ignoreCase, out TEnumTo result)
        where TEnumFrom : struct, Enum
        where TEnumTo : struct, Enum
    {
        result = default;
        List<string> names = [];

        foreach (string part in input.Split(','))
        {
            if (!_TryParse(part, ignoreCase: false, out TEnumFrom member)
                || !_TryFindName<TEnumFrom, TEnumTo>(member, ignoreCase, out string? name))
            {
                return false;
            }

            names.Add(name);
        }

        return _TryParse(string.Join(',', names), ignoreCase, out result);
    }

    // Finds a name of `member` that TEnumTo has, too. ToString() gives only one of the aliases (names for the same value),
    // and which one is not specified, so try them all. If they lead to different values, there is no telling which was meant.
    private static bool _TryFindName<TEnumFrom, TEnumTo>(
        TEnumFrom member,
        bool ignoreCase,
        [NotNullWhen(true)] out string? foundName)
        where TEnumFrom : struct, Enum
        where TEnumTo : struct, Enum
    {
        foundName = null;
        TEnumTo found = default;

        foreach (string name in Enum.GetNames<TEnumFrom>())
        {
            if (!Enum.Parse<TEnumFrom>(name).Equals(member)
                || !_TryParse(name, ignoreCase, out TEnumTo candidate))
            {
                continue;
            }

            if (foundName is null)
            {
                foundName = name;
                found = candidate;
            }
            else if (!candidate.Equals(found))
            {
                throw new ArgumentException(
                    $"Cannot convert {member} to the {typeof(TEnumTo).FullName} enum value: "
                    + $"its names {foundName} and {name} match different values.");
            }
        }

        return foundName is not null;
    }

    // ToString() writes Read | Write as "ReadWrite" when such a member exists, which fails if TEnumTo has
    // only Read and Write. So cover the bits of `input` with the members whose names TEnumTo does have.
    private static bool _TryConvertFlags<TEnumFrom, TEnumTo>(TEnumFrom input, bool ignoreCase, out TEnumTo result)
        where TEnumFrom : struct, Enum
        where TEnumTo : struct, Enum
    {
        result = default;

        if (!_IsFlags<TEnumFrom>() || !_IsFlags<TEnumTo>())
            return false;

        ulong bits = _ToBits(input);

        // No flags set means the same in every [Flags] enum, whatever its zero member is called, if it has one.
        if (bits == 0)
            return true;

        ulong coveredBits = 0;
        List<string> names = [];

        // Largest first, so a combined member is preferred to its parts, as in ToString().
        IOrderedEnumerable<(TEnumFrom Member, ulong Flag)> members =
            Enum
                .GetValues<TEnumFrom>()
                .Distinct()
                .Select(member => (Member: member, Flag: _ToBits(member)))
                .OrderByDescending(member => member.Flag);

        foreach ((TEnumFrom member, ulong flag) in members)
        {
            if ((bits & flag) == flag
                && (flag & ~coveredBits) != 0
                && _TryFindName<TEnumFrom, TEnumTo>(member, ignoreCase, out string? name))
            {
                coveredBits |= flag;
                names.Add(name);
            }
        }

        return
            coveredBits == bits
            && _TryParse(string.Join(',', names), ignoreCase, out result);
    }

    private static ArgumentException _CannotConvert<TEnum>(string? input)
        where TEnum : struct, Enum
    {
        return new ArgumentException($"Cannot convert {input ?? "null"} to the {typeof(TEnum).FullName} enum value.");
    }

    private static bool _IsFlags<TEnum>()
        where TEnum : struct, Enum
    {
        return typeof(TEnum).IsDefined(typeof(FlagsAttribute), inherit: false);
    }

    private static ulong _ToBits<TEnum>(TEnum value)
        where TEnum : struct, Enum
    {
        return
            Enum.GetUnderlyingType(typeof(TEnum)) == typeof(ulong)
                ? Convert.ToUInt64(value)
                : unchecked((ulong)Convert.ToInt64(value));
    }

    #endregion
}
