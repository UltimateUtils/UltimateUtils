using System.Globalization;

namespace UltimateUtils.Extensions;

public static partial class StringExtensions
{
    /// <summary>
    /// Converts <paramref name="number"/> to an <see cref="int"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>Unlike <see langword="null"/>, an empty string is not converted to <c>0</c>: it throws <see cref="FormatException"/>.</para>
    /// </remarks>
    /// <param name="number">The string to convert.</param>
    /// <returns>The converted value, or <c>0</c> when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="int"/>.</exception>
    public static int ToInt(this string? number)
    {
        return Convert.ToInt32(number, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Converts <paramref name="number"/> to an <see cref="int"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <see langword="null"/>, an empty string is not converted to <c>0</c>: it throws <see cref="FormatException"/>.
    /// </remarks>
    /// <param name="number">The string to convert.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The converted value, or <c>0</c> when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="int"/>.</exception>
    public static int ToInt(this string? number, IFormatProvider? provider)
    {
        return Convert.ToInt32(number, provider);
    }

    /// <summary>
    /// Converts <paramref name="number"/> to a <see cref="long"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>Unlike <see langword="null"/>, an empty string is not converted to <c>0</c>: it throws <see cref="FormatException"/>.</para>
    /// </remarks>
    /// <param name="number">The string to convert.</param>
    /// <returns>The converted value, or <c>0</c> when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="long"/>.</exception>
    public static long ToLong(this string? number)
    {
        return Convert.ToInt64(number, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Converts <paramref name="number"/> to a <see cref="long"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <see langword="null"/>, an empty string is not converted to <c>0</c>: it throws <see cref="FormatException"/>.
    /// </remarks>
    /// <param name="number">The string to convert.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The converted value, or <c>0</c> when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="long"/>.</exception>
    public static long ToLong(this string? number, IFormatProvider? provider)
    {
        return Convert.ToInt64(number, provider);
    }

    /// <summary>
    /// Converts <paramref name="number"/> to a <see cref="short"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>Unlike <see langword="null"/>, an empty string is not converted to <c>0</c>: it throws <see cref="FormatException"/>.</para>
    /// </remarks>
    /// <param name="number">The string to convert.</param>
    /// <returns>The converted value, or <c>0</c> when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="short"/>.</exception>
    public static short ToShort(this string? number)
    {
        return Convert.ToInt16(number, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Converts <paramref name="number"/> to a <see cref="short"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <see langword="null"/>, an empty string is not converted to <c>0</c>: it throws <see cref="FormatException"/>.
    /// </remarks>
    /// <param name="number">The string to convert.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The converted value, or <c>0</c> when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="short"/>.</exception>
    public static short ToShort(this string? number, IFormatProvider? provider)
    {
        return Convert.ToInt16(number, provider);
    }

    /// <summary>
    /// Converts <paramref name="number"/> to a <see cref="uint"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>Unlike <see langword="null"/>, an empty string is not converted to <c>0</c>: it throws <see cref="FormatException"/>.</para>
    /// </remarks>
    /// <param name="number">The string to convert.</param>
    /// <returns>The converted value, or <c>0</c> when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="uint"/>, e.g. negative.</exception>
    public static uint ToUInt(this string? number)
    {
        return Convert.ToUInt32(number, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Converts <paramref name="number"/> to a <see cref="uint"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <see langword="null"/>, an empty string is not converted to <c>0</c>: it throws <see cref="FormatException"/>.
    /// </remarks>
    /// <param name="number">The string to convert.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The converted value, or <c>0</c> when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="uint"/>, e.g. negative.</exception>
    public static uint ToUInt(this string? number, IFormatProvider? provider)
    {
        return Convert.ToUInt32(number, provider);
    }

    /// <summary>
    /// Converts <paramref name="number"/> to a <see cref="ulong"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>Unlike <see langword="null"/>, an empty string is not converted to <c>0</c>: it throws <see cref="FormatException"/>.</para>
    /// </remarks>
    /// <param name="number">The string to convert.</param>
    /// <returns>The converted value, or <c>0</c> when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="ulong"/>, e.g. negative.</exception>
    public static ulong ToULong(this string? number)
    {
        return Convert.ToUInt64(number, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Converts <paramref name="number"/> to a <see cref="ulong"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <see langword="null"/>, an empty string is not converted to <c>0</c>: it throws <see cref="FormatException"/>.
    /// </remarks>
    /// <param name="number">The string to convert.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The converted value, or <c>0</c> when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="ulong"/>, e.g. negative.</exception>
    public static ulong ToULong(this string? number, IFormatProvider? provider)
    {
        return Convert.ToUInt64(number, provider);
    }

    /// <summary>
    /// Converts <paramref name="number"/> to a <see cref="ushort"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>Unlike <see langword="null"/>, an empty string is not converted to <c>0</c>: it throws <see cref="FormatException"/>.</para>
    /// </remarks>
    /// <param name="number">The string to convert.</param>
    /// <returns>The converted value, or <c>0</c> when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="ushort"/>, e.g. negative.</exception>
    public static ushort ToUShort(this string? number)
    {
        return Convert.ToUInt16(number, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Converts <paramref name="number"/> to a <see cref="ushort"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <see langword="null"/>, an empty string is not converted to <c>0</c>: it throws <see cref="FormatException"/>.
    /// </remarks>
    /// <param name="number">The string to convert.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The converted value, or <c>0</c> when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="ushort"/>, e.g. negative.</exception>
    public static ushort ToUShort(this string? number, IFormatProvider? provider)
    {
        return Convert.ToUInt16(number, provider);
    }
}
