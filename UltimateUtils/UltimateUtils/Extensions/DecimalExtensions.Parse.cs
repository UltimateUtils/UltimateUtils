using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace UltimateUtils.Extensions;

public static partial class DecimalExtensions
{
    #region Parse

    public static decimal ParseToDecimal(this string number)
    {
        return decimal.Parse(number);
    }

    public static decimal ParseToDecimal(this string number, NumberStyles style)
    {
        return decimal.Parse(number, style);
    }

    public static decimal ParseToDecimal(this string number, IFormatProvider? provider)
    {
        return decimal.Parse(number, provider);
    }

    public static decimal ParseToDecimal(
        this string number,
        NumberStyles style,
        IFormatProvider? provider)
    {
        return decimal.Parse(number, style, provider);
    }

    public static decimal ParseToDecimal(
        this ReadOnlySpan<char> number,
        IFormatProvider? provider)
    {
        return decimal.Parse(number, provider);
    }

    public static decimal ParseToDecimal(
        this ReadOnlySpan<char> number,
        NumberStyles style = NumberStyles.Number,
        IFormatProvider? provider = null)
    {
        return decimal.Parse(number, style, provider);
    }

    public static decimal ParseToDecimal(
        this ReadOnlySpan<byte> number,
        IFormatProvider? provider)
    {
        return decimal.Parse(number, provider);
    }

    public static decimal ParseToDecimal(
        this ReadOnlySpan<byte> number,
        NumberStyles style = NumberStyles.Number,
        IFormatProvider? provider = null)
    {
        return decimal.Parse(number, style, provider);
    }

    #endregion Parse

    #region TryParse

    // `TryParse` is overloaded for double, float and decimal alike, so `s.TryParse(out var x)` is ambiguous (CS0121):
    // callers must write the out type. `TryParseTo...` names the type and works with `out var`.

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/>, the same as <see cref="decimal.TryParse(string, out decimal)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out decimal result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="float"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDecimal(string, out decimal)"/> instead.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        [NotNullWhen(true)] this string? number,
        out decimal result)
    {
        return decimal.TryParse(number, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/>, the same as <see cref="decimal.TryParse(string, IFormatProvider, out decimal)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out decimal result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="float"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDecimal(string, IFormatProvider, out decimal)"/> instead.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        [NotNullWhen(true)] this string? number,
        IFormatProvider? provider,
        out decimal result)
    {
        return decimal.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/>, the same as <see cref="decimal.TryParse(string, NumberStyles, IFormatProvider, out decimal)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out decimal result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="float"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDecimal(string, NumberStyles, IFormatProvider, out decimal)"/> instead.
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
        out decimal result)
    {
        return decimal.TryParse(number, style, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/>, the same as <see cref="decimal.TryParse(ReadOnlySpan{char}, out decimal)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out decimal result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="float"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDecimal(ReadOnlySpan{char}, out decimal)"/> instead.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        this ReadOnlySpan<char> number,
        out decimal result)
    {
        return decimal.TryParse(number, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/>, the same as <see cref="decimal.TryParse(ReadOnlySpan{char}, IFormatProvider, out decimal)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out decimal result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="float"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDecimal(ReadOnlySpan{char}, IFormatProvider, out decimal)"/> instead.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        this ReadOnlySpan<char> number,
        IFormatProvider? provider,
        out decimal result)
    {
        return decimal.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/>, the same as <see cref="decimal.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider, out decimal)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out decimal result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="float"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDecimal(ReadOnlySpan{char}, NumberStyles, IFormatProvider, out decimal)"/> instead.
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
        out decimal result)
    {
        return decimal.TryParse(number, style, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/>, the same as <see cref="decimal.TryParse(ReadOnlySpan{byte}, out decimal)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out decimal result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="float"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDecimal(ReadOnlySpan{byte}, out decimal)"/> instead.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        this ReadOnlySpan<byte> number,
        out decimal result)
    {
        return decimal.TryParse(number, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/>, the same as <see cref="decimal.TryParse(ReadOnlySpan{byte}, IFormatProvider, out decimal)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out decimal result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="float"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDecimal(ReadOnlySpan{byte}, IFormatProvider, out decimal)"/> instead.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        this ReadOnlySpan<byte> number,
        IFormatProvider? provider,
        out decimal result)
    {
        return decimal.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/>, the same as <see cref="decimal.TryParse(ReadOnlySpan{byte}, NumberStyles, IFormatProvider, out decimal)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out decimal result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="float"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDecimal(ReadOnlySpan{byte}, NumberStyles, IFormatProvider, out decimal)"/> instead.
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
        out decimal result)
    {
        return decimal.TryParse(number, style, provider, out result);
    }

    #endregion TryParse

    #region TryParseToDecimal

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/>, the same as <see cref="decimal.TryParse(string, out decimal)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDecimal(out var result)</c>.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToDecimal(
        [NotNullWhen(true)] this string? number,
        out decimal result)
    {
        return decimal.TryParse(number, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/>, the same as <see cref="decimal.TryParse(string, IFormatProvider, out decimal)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDecimal(out var result)</c>.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToDecimal(
        [NotNullWhen(true)] this string? number,
        IFormatProvider? provider,
        out decimal result)
    {
        return decimal.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/>, the same as <see cref="decimal.TryParse(string, NumberStyles, IFormatProvider, out decimal)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDecimal(out var result)</c>.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToDecimal(
        [NotNullWhen(true)] this string? number,
        NumberStyles style,
        IFormatProvider? provider,
        out decimal result)
    {
        return decimal.TryParse(number, style, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/>, the same as <see cref="decimal.TryParse(ReadOnlySpan{char}, out decimal)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDecimal(out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToDecimal(
        this ReadOnlySpan<char> number,
        out decimal result)
    {
        return decimal.TryParse(number, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/>, the same as <see cref="decimal.TryParse(ReadOnlySpan{char}, IFormatProvider, out decimal)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDecimal(out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToDecimal(
        this ReadOnlySpan<char> number,
        IFormatProvider? provider,
        out decimal result)
    {
        return decimal.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/>, the same as <see cref="decimal.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider, out decimal)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDecimal(out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToDecimal(
        this ReadOnlySpan<char> number,
        NumberStyles style,
        IFormatProvider? provider,
        out decimal result)
    {
        return decimal.TryParse(number, style, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/>, the same as <see cref="decimal.TryParse(ReadOnlySpan{byte}, out decimal)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDecimal(out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToDecimal(
        this ReadOnlySpan<byte> number,
        out decimal result)
    {
        return decimal.TryParse(number, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/>, the same as <see cref="decimal.TryParse(ReadOnlySpan{byte}, IFormatProvider, out decimal)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDecimal(out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToDecimal(
        this ReadOnlySpan<byte> number,
        IFormatProvider? provider,
        out decimal result)
    {
        return decimal.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/>, the same as <see cref="decimal.TryParse(ReadOnlySpan{byte}, NumberStyles, IFormatProvider, out decimal)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDecimal(out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToDecimal(
        this ReadOnlySpan<byte> number,
        NumberStyles style,
        IFormatProvider? provider,
        out decimal result)
    {
        return decimal.TryParse(number, style, provider, out result);
    }

    #endregion TryParseToDecimal
}
