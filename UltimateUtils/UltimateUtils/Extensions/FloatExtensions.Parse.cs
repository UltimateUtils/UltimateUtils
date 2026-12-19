using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace UltimateUtils.Extensions;

public static partial class FloatExtensions
{
    #region Parse

    public static float ParseToFloat(this string number)
    {
        return float.Parse(number);
    }

    public static float ParseToFloat(this string number, NumberStyles style)
    {
        return float.Parse(number, style);
    }

    public static float ParseToFloat(this string number, IFormatProvider? provider)
    {
        return float.Parse(number, provider);
    }

    public static float ParseToFloat(
        this string number,
        NumberStyles style,
        IFormatProvider? provider)
    {
        return float.Parse(number, style, provider);
    }

    public static float ParseToFloat(
        this ReadOnlySpan<char> number,
        IFormatProvider? provider)
    {
        return float.Parse(number, provider);
    }

    public static float ParseToFloat(
        this ReadOnlySpan<char> number,
        NumberStyles style = NumberStyles.Float | NumberStyles.AllowThousands,
        IFormatProvider? provider = null)
    {
        return float.Parse(number, style, provider);
    }

    public static float ParseToFloat(
        this ReadOnlySpan<byte> number,
        IFormatProvider? provider)
    {
        return float.Parse(number, provider);
    }

    public static float ParseToFloat(
        this ReadOnlySpan<byte> number,
        NumberStyles style = NumberStyles.Float | NumberStyles.AllowThousands,
        IFormatProvider? provider = null)
    {
        return float.Parse(number, style, provider);
    }

    #endregion Parse

    #region TryParse

    // `TryParse` is overloaded for double, float and decimal alike, so `s.TryParse(out var x)` is ambiguous (CS0121):
    // callers must write the out type. `TryParseTo...` names the type and works with `out var`.

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="float"/>, the same as <see cref="float.TryParse(string, out float)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out float result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToFloat(string, out float)"/> instead.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        [NotNullWhen(true)] this string? number,
        out float result)
    {
        return float.TryParse(number, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="float"/>, the same as <see cref="float.TryParse(string, IFormatProvider, out float)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out float result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToFloat(string, IFormatProvider, out float)"/> instead.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        [NotNullWhen(true)] this string? number,
        IFormatProvider? provider,
        out float result)
    {
        return float.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="float"/>, the same as <see cref="float.TryParse(string, NumberStyles, IFormatProvider, out float)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out float result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToFloat(string, NumberStyles, IFormatProvider, out float)"/> instead.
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
        out float result)
    {
        return float.TryParse(number, style, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="float"/>, the same as <see cref="float.TryParse(ReadOnlySpan{char}, out float)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out float result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToFloat(ReadOnlySpan{char}, out float)"/> instead.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        this ReadOnlySpan<char> number,
        out float result)
    {
        return float.TryParse(number, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="float"/>, the same as <see cref="float.TryParse(ReadOnlySpan{char}, IFormatProvider, out float)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out float result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToFloat(ReadOnlySpan{char}, IFormatProvider, out float)"/> instead.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        this ReadOnlySpan<char> number,
        IFormatProvider? provider,
        out float result)
    {
        return float.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="float"/>, the same as <see cref="float.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider, out float)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out float result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToFloat(ReadOnlySpan{char}, NumberStyles, IFormatProvider, out float)"/> instead.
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
        out float result)
    {
        return float.TryParse(number, style, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="float"/>, the same as <see cref="float.TryParse(ReadOnlySpan{byte}, out float)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out float result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToFloat(ReadOnlySpan{byte}, out float)"/> instead.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        this ReadOnlySpan<byte> number,
        out float result)
    {
        return float.TryParse(number, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="float"/>, the same as <see cref="float.TryParse(ReadOnlySpan{byte}, IFormatProvider, out float)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out float result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToFloat(ReadOnlySpan{byte}, IFormatProvider, out float)"/> instead.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(
        this ReadOnlySpan<byte> number,
        IFormatProvider? provider,
        out float result)
    {
        return float.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="float"/>, the same as <see cref="float.TryParse(ReadOnlySpan{byte}, NumberStyles, IFormatProvider, out float)"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out float result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToFloat(ReadOnlySpan{byte}, NumberStyles, IFormatProvider, out float)"/> instead.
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
        out float result)
    {
        return float.TryParse(number, style, provider, out result);
    }

    #endregion TryParse

    #region TryParseToFloat

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="float"/>, the same as <see cref="float.TryParse(string, out float)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToFloat(out var result)</c>.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToFloat(
        [NotNullWhen(true)] this string? number,
        out float result)
    {
        return float.TryParse(number, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="float"/>, the same as <see cref="float.TryParse(string, IFormatProvider, out float)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToFloat(out var result)</c>.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToFloat(
        [NotNullWhen(true)] this string? number,
        IFormatProvider? provider,
        out float result)
    {
        return float.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="float"/>, the same as <see cref="float.TryParse(string, NumberStyles, IFormatProvider, out float)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToFloat(out var result)</c>.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToFloat(
        [NotNullWhen(true)] this string? number,
        NumberStyles style,
        IFormatProvider? provider,
        out float result)
    {
        return float.TryParse(number, style, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="float"/>, the same as <see cref="float.TryParse(ReadOnlySpan{char}, out float)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToFloat(out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToFloat(
        this ReadOnlySpan<char> number,
        out float result)
    {
        return float.TryParse(number, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="float"/>, the same as <see cref="float.TryParse(ReadOnlySpan{char}, IFormatProvider, out float)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToFloat(out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToFloat(
        this ReadOnlySpan<char> number,
        IFormatProvider? provider,
        out float result)
    {
        return float.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="float"/>, the same as <see cref="float.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider, out float)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToFloat(out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToFloat(
        this ReadOnlySpan<char> number,
        NumberStyles style,
        IFormatProvider? provider,
        out float result)
    {
        return float.TryParse(number, style, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="float"/>, the same as <see cref="float.TryParse(ReadOnlySpan{byte}, out float)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToFloat(out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToFloat(
        this ReadOnlySpan<byte> number,
        out float result)
    {
        return float.TryParse(number, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="float"/>, the same as <see cref="float.TryParse(ReadOnlySpan{byte}, IFormatProvider, out float)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToFloat(out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToFloat(
        this ReadOnlySpan<byte> number,
        IFormatProvider? provider,
        out float result)
    {
        return float.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="float"/>, the same as <see cref="float.TryParse(ReadOnlySpan{byte}, NumberStyles, IFormatProvider, out float)"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToFloat(out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information about <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToFloat(
        this ReadOnlySpan<byte> number,
        NumberStyles style,
        IFormatProvider? provider,
        out float result)
    {
        return float.TryParse(number, style, provider, out result);
    }

    #endregion TryParseToFloat
}
