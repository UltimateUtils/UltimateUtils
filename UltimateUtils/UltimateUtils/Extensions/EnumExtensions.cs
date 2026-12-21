namespace UltimateUtils.Extensions;

public static class EnumExtensions
{
    public static TEnum ToEnum<TEnum>(this string input, bool ignoreCase = false)
        where TEnum : struct, Enum
    {
        return input._ToEnum<TEnum>(ignoreCase);
    }

    public static TEnumTo ConvertEnum<TEnumFrom, TEnumTo>(this TEnumFrom input, bool ignoreCase = false)
        where TEnumFrom : struct, Enum
        where TEnumTo : struct, Enum
    {
        return input.ToString()._ToEnum<TEnumTo>(ignoreCase);
    }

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
