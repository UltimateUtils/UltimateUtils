using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace UltimateUtils.Extensions;

public static partial class DoubleExtensions
{
    #region Parse

    public static double ParseToDouble(this string number)
    {
        return double.Parse(number);
    }

    public static double ParseToDouble(this string number, NumberStyles style)
    {
        return double.Parse(number, style);
    }

    public static double ParseToDouble(this string number, IFormatProvider? provider)
    {
        return double.Parse(number, provider);
    }

    public static double ParseToDouble(
        this string number,
        NumberStyles style,
        IFormatProvider? provider)
    {
        return double.Parse(number, style, provider);
    }

    public static double ParseToDouble(
        this ReadOnlySpan<char> number,
        IFormatProvider? provider)
    {
        return double.Parse(number, provider);
    }

    public static double ParseToDouble(
        this ReadOnlySpan<char> number,
        NumberStyles style = NumberStyles.Float | NumberStyles.AllowThousands,
        IFormatProvider? provider = null)
    {
        return double.Parse(number, style, provider);
    }

    public static double ParseToDouble(
        this ReadOnlySpan<byte> number,
        IFormatProvider? provider)
    {
        return double.Parse(number, provider);
    }

    public static double ParseToDouble(
        this ReadOnlySpan<byte> number,
        NumberStyles style = NumberStyles.Float | NumberStyles.AllowThousands,
        IFormatProvider? provider = null)
    {
        return double.Parse(number, style, provider);
    }

    #endregion Parse

    #region TryParse

    // `TryParse` is overloaded for double, float and decimal alike, so `s.TryParse(out var x)` is ambiguous (CS0121):
    // callers must write the out type. `TryParseTo...` names the type and works with `out var`.

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/>, the same as <see cref="double.TryParse(string, out double)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out double result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="float"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDouble(string, out double)"/> instead.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        [NotNullWhen(true)] this string? number,
        out double result)
    {
        return double.TryParse(number, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/>, the same as <see cref="double.TryParse(string, IFormatProvider, out double)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out double result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="float"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDouble(string, IFormatProvider, out double)"/> instead.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        [NotNullWhen(true)] this string? number,
        IFormatProvider? provider,
        out double result)
    {
        return double.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/>, the same as <see cref="double.TryParse(string, NumberStyles, IFormatProvider, out double)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out double result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="float"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDouble(string, NumberStyles, IFormatProvider, out double)"/> instead.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        [NotNullWhen(true)] this string? number,
        NumberStyles style,
        IFormatProvider? provider,
        out double result)
    {
        return double.TryParse(number, style, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/>, the same as <see cref="double.TryParse(ReadOnlySpan{char}, out double)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out double result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="float"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDouble(ReadOnlySpan{char}, out double)"/> instead.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        this ReadOnlySpan<char> number,
        out double result)
    {
        return double.TryParse(number, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/>, the same as <see cref="double.TryParse(ReadOnlySpan{char}, IFormatProvider, out double)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out double result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="float"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDouble(ReadOnlySpan{char}, IFormatProvider, out double)"/> instead.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        this ReadOnlySpan<char> number,
        IFormatProvider? provider,
        out double result)
    {
        return double.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/>, the same as <see cref="double.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider, out double)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out double result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="float"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDouble(ReadOnlySpan{char}, NumberStyles, IFormatProvider, out double)"/> instead.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        this ReadOnlySpan<char> number,
        NumberStyles style,
        IFormatProvider? provider,
        out double result)
    {
        return double.TryParse(number, style, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/>, the same as <see cref="double.TryParse(ReadOnlySpan{byte}, out double)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out double result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="float"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDouble(ReadOnlySpan{byte}, out double)"/> instead.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        this ReadOnlySpan<byte> number,
        out double result)
    {
        return double.TryParse(number, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/>, the same as <see cref="double.TryParse(ReadOnlySpan{byte}, IFormatProvider, out double)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out double result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="float"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDouble(ReadOnlySpan{byte}, IFormatProvider, out double)"/> instead.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        this ReadOnlySpan<byte> number,
        IFormatProvider? provider,
        out double result)
    {
        return double.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/>, the same as <see cref="double.TryParse(ReadOnlySpan{byte}, NumberStyles, IFormatProvider, out double)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out double result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="float"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDouble(ReadOnlySpan{byte}, NumberStyles, IFormatProvider, out double)"/> instead.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        this ReadOnlySpan<byte> number,
        NumberStyles style,
        IFormatProvider? provider,
        out double result)
    {
        return double.TryParse(number, style, provider, out result);
    }

    #endregion TryParse

    #region TryParseToDouble

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/>, the same as <see cref="double.TryParse(string, out double)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDouble(out var result)</c>.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToDouble(
        [NotNullWhen(true)] this string? number,
        out double result)
    {
        return double.TryParse(number, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/>, the same as <see cref="double.TryParse(string, IFormatProvider, out double)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDouble(out var result)</c>.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToDouble(
        [NotNullWhen(true)] this string? number,
        IFormatProvider? provider,
        out double result)
    {
        return double.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/>, the same as <see cref="double.TryParse(string, NumberStyles, IFormatProvider, out double)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDouble(out var result)</c>.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToDouble(
        [NotNullWhen(true)] this string? number,
        NumberStyles style,
        IFormatProvider? provider,
        out double result)
    {
        return double.TryParse(number, style, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/>, the same as <see cref="double.TryParse(ReadOnlySpan{char}, out double)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDouble(out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToDouble(
        this ReadOnlySpan<char> number,
        out double result)
    {
        return double.TryParse(number, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/>, the same as <see cref="double.TryParse(ReadOnlySpan{char}, IFormatProvider, out double)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDouble(out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToDouble(
        this ReadOnlySpan<char> number,
        IFormatProvider? provider,
        out double result)
    {
        return double.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/>, the same as <see cref="double.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider, out double)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDouble(out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToDouble(
        this ReadOnlySpan<char> number,
        NumberStyles style,
        IFormatProvider? provider,
        out double result)
    {
        return double.TryParse(number, style, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/>, the same as <see cref="double.TryParse(ReadOnlySpan{byte}, out double)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDouble(out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToDouble(
        this ReadOnlySpan<byte> number,
        out double result)
    {
        return double.TryParse(number, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/>, the same as <see cref="double.TryParse(ReadOnlySpan{byte}, IFormatProvider, out double)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDouble(out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToDouble(
        this ReadOnlySpan<byte> number,
        IFormatProvider? provider,
        out double result)
    {
        return double.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/>, the same as <see cref="double.TryParse(ReadOnlySpan{byte}, NumberStyles, IFormatProvider, out double)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDouble(out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToDouble(
        this ReadOnlySpan<byte> number,
        NumberStyles style,
        IFormatProvider? provider,
        out double result)
    {
        return double.TryParse(number, style, provider, out result);
    }

    #endregion TryParseToDouble
}
