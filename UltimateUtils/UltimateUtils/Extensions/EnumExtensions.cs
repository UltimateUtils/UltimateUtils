namespace UltimateUtils.Extensions;

public static class EnumExtensions
{
    /// <summary>
    /// Converts <paramref name="input"/>, the name or the number of a member, to <typeparamref name="TEnum"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A number is accepted if its value is defined: <c>"1".ToEnum&lt;DayOfWeek&gt;()</c> returns <c>DayOfWeek.Monday</c>,
    /// and <c>"999"</c> throws. To accept only names, reject numbers before calling this method.
    /// </para>
    /// <para>
    /// For a [Flags] enum, a combination of defined members is accepted too, as comma-separated names or as a number,
    /// and so is <c>"0"</c> (no flags set), even without a member for it.
    /// </para>
    /// </remarks>
    /// <param name="input">The name or the number to convert.</param>
    /// <param name="ignoreCase"><see langword="true"/> to match member names case-insensitively.</param>
    /// <returns>The <typeparamref name="TEnum"/> value that <paramref name="input"/> stands for.</returns>
    /// <exception cref="ArgumentException">
    /// <paramref name="input"/> is <see langword="null"/> or does not stand for a defined value of <typeparamref name="TEnum"/>.
    /// </exception>
    public static TEnum ToEnum<TEnum>(this string input, bool ignoreCase = false)
        where TEnum : struct, Enum
    {
        return input._ToEnum<TEnum>(ignoreCase);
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
    /// A value with no name in <typeparamref name="TEnumFrom"/> (e.g. <c>(A)5</c>) is formatted as its number
    /// and therefore matched by value; it converts only if that value is defined in <typeparamref name="TEnumTo"/>.
    /// </para>
    /// <para>
    /// Aliases (several names for the same value) in <typeparamref name="TEnumFrom"/> are not supported:
    /// the value does not record which name was used, so any one of them may be matched.
    /// For example, <c>HttpStatusCode.Redirect</c> may be matched as <c>Found</c>.
    /// </para>
    /// </remarks>
    /// <param name="input">The value to convert.</param>
    /// <param name="ignoreCase"><see langword="true"/> to match member names case-insensitively.</param>
    /// <returns>The <typeparamref name="TEnumTo"/> member with the same name as <paramref name="input"/>.</returns>
    /// <exception cref="ArgumentException"><typeparamref name="TEnumTo"/> has no member matching <paramref name="input"/>.</exception>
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
    /// <param name="ignoreCase"><see langword="true"/> to match member names case-insensitively.</param>
    /// <returns>
    /// The <typeparamref name="TEnumTo"/> member with the same name as <paramref name="input"/>,
    /// or <see langword="null"/> when <paramref name="input"/> is <see langword="null"/>.
    /// </returns>
    /// <exception cref="ArgumentException"><typeparamref name="TEnumTo"/> has no member matching <paramref name="input"/>.</exception>
    public static TEnumTo? ConvertEnum<TEnumFrom, TEnumTo>(this TEnumFrom? input, bool ignoreCase = false)
        where TEnumFrom : struct, Enum
        where TEnumTo : struct, Enum
    {
        return input?._ConvertEnum<TEnumFrom, TEnumTo>(ignoreCase);
    }

    #region private

    private static TEnum _ToEnum<TEnum>(this string input, bool ignoreCase)
        where TEnum : struct, Enum
    {
        return
            _TryParse(input, ignoreCase, out TEnum result)
                ? result
                : throw _CannotConvert<TEnum>(input);
    }

    private static TEnumTo _ConvertEnum<TEnumFrom, TEnumTo>(this TEnumFrom input, bool ignoreCase)
        where TEnumFrom : struct, Enum
        where TEnumTo : struct, Enum
    {
        string name = input.ToString();

        // Do not parse the number of a combination of defined members: it would be matched by value.
        if ((!_IsUnnamedCombination(input, name) && _TryParse(name, ignoreCase, out TEnumTo result))
            || _TryConvertFlags(input, ignoreCase, out result))
        {
            return result;
        }

        throw _CannotConvert<TEnumTo>(name);
    }

    // ToString() cannot split a combination of members that share bits (e.g. AB = 3 and BC = 6), so it writes
    // AB | BC as "7", as if the value had undefined bits.
    private static bool _IsUnnamedCombination<TEnum>(TEnum value, string name)
        where TEnum : struct, Enum
    {
        return _IsFlags<TEnum>()
            && _ToBits(value) != 0
            && name == value.ToString("D")
            && _IsValid(name, value);
    }

    private static bool _TryParse<TEnum>(string? input, bool ignoreCase, out TEnum result)
        where TEnum : struct, Enum
    {
        return Enum.TryParse(input, ignoreCase, out result)
            && _IsValid(input, result);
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
        IOrderedEnumerable<(string Name, ulong Flag)> members =
            Enum
                .GetNames<TEnumFrom>()
                .Select(name => (Name: name, Flag: _ToBits(Enum.Parse<TEnumFrom>(name))))
                .OrderByDescending(member => member.Flag);

        foreach ((string name, ulong flag) in members)
        {
            if ((bits & flag) == flag
                && (flag & ~coveredBits) != 0
                && _TryParse<TEnumTo>(name, ignoreCase, out _))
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

    // Enum.TryParse also accepts any number ("999") and comma-separated names, which it ORs together
    // even for a non-[Flags] enum ("Monday,Tuesday" becomes Wednesday).
    // Accept only a single defined value, or for a [Flags] enum, a combination of defined values.
    private static bool _IsValid<TEnum>(string input, TEnum value)
        where TEnum : struct, Enum
    {
        if (!_IsFlags<TEnum>())
            return !input.Contains(',') && Enum.IsDefined(value);

        ulong bits = _ToBits(value);
        ulong definedBits = 0;

        foreach (TEnum defined in Enum.GetValues<TEnum>())
        {
            ulong flag = _ToBits(defined);

            if ((bits & flag) == flag)
                definedBits |= flag;
        }

        // 0 (no flags set) is always valid, even without a member for it.
        return definedBits == bits;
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
