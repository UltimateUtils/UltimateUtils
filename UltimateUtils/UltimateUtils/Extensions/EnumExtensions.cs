namespace UltimateUtils.Extensions;

public static class EnumExtensions
{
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
        return input.ToString()._ToEnum<TEnumTo>(ignoreCase);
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
        return input?.ToString()._ToEnum<TEnumTo>(ignoreCase);
    }

    #region private

    private static TEnum _ToEnum<TEnum>(this string input, bool ignoreCase) where TEnum : struct, Enum
    {
        if (Enum.TryParse(input, ignoreCase, out TEnum result)
            && _IsValid(input, result))
        {
            return result;
        }

        throw new ArgumentException($"Cannot convert {input ?? "null"} to the {typeof(TEnum).FullName} enum value.");
    }

    // Enum.TryParse also accepts any number ("999") and comma-separated names, which it ORs together
    // even for a non-[Flags] enum ("Monday,Tuesday" becomes Wednesday).
    // Accept only a single defined value, or for a [Flags] enum, a combination of defined values.
    private static bool _IsValid<TEnum>(string input, TEnum value) where TEnum : struct, Enum
    {
        if (!typeof(TEnum).IsDefined(typeof(FlagsAttribute), inherit: false))
            return !input.Contains(',') && Enum.IsDefined(value);

        ulong bits = _ToBits(value);
        ulong definedBits = 0;

        foreach (var defined in Enum.GetValues<TEnum>())
        {
            ulong flag = _ToBits(defined);

            if ((bits & flag) == flag)
                definedBits |= flag;
        }

        // 0 (no flags set) is always valid, even without a member for it.
        return definedBits == bits;
    }

    private static ulong _ToBits<TEnum>(TEnum value) where TEnum : struct, Enum
    {
        return Enum.GetUnderlyingType(typeof(TEnum)) == typeof(ulong)
            ? Convert.ToUInt64(value)
            : unchecked((ulong)Convert.ToInt64(value));
    }

    #endregion
}
