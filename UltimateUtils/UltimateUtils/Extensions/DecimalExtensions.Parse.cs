using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace UltimateUtils.Extensions;

public static partial class DecimalExtensions
{
    #region Parse

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="decimal"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>Uses <see cref="NumberStyles.Number"/>: thousands separators are allowed, exponents are not.</para>
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="number"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="decimal"/>.</exception>
    public static decimal ParseToDecimal(this string number)
    {
        return decimal.Parse(number, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="decimal"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="number"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="decimal"/>.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="decimal"/>.</exception>
    public static decimal ParseToDecimal(this string number, NumberStyles style)
    {
        return decimal.Parse(number, style, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="decimal"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Uses <see cref="NumberStyles.Number"/>: thousands separators are allowed, exponents are not.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="number"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="decimal"/>.</exception>
    public static decimal ParseToDecimal(this string number, IFormatProvider? provider)
    {
        return decimal.Parse(number, provider);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="decimal"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <param name="number">The string to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="number"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="decimal"/>.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="decimal"/>.</exception>
    public static decimal ParseToDecimal(
        this string number,
        NumberStyles style,
        IFormatProvider? provider)
    {
        return decimal.Parse(number, style, provider);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="decimal"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>Uses <see cref="NumberStyles.Number"/>: thousands separators are allowed, exponents are not.</para>
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="decimal"/>.</exception>
    public static decimal ParseToDecimal(this ReadOnlySpan<char> number)
    {
        return decimal.Parse(number, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="decimal"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="decimal"/>.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="decimal"/>.</exception>
    public static decimal ParseToDecimal(this ReadOnlySpan<char> number, NumberStyles style)
    {
        return decimal.Parse(number, style, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="decimal"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Uses <see cref="NumberStyles.Number"/>: thousands separators are allowed, exponents are not.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="decimal"/>.</exception>
    public static decimal ParseToDecimal(this ReadOnlySpan<char> number, IFormatProvider? provider)
    {
        return decimal.Parse(number, provider);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="decimal"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="decimal"/>.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="decimal"/>.</exception>
    public static decimal ParseToDecimal(
        this ReadOnlySpan<char> number,
        NumberStyles style,
        IFormatProvider? provider)
    {
        return decimal.Parse(number, style, provider);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="decimal"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>Uses <see cref="NumberStyles.Number"/>: thousands separators are allowed, exponents are not.</para>
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="decimal"/>.</exception>
    public static decimal ParseToDecimal(this ReadOnlySpan<byte> number)
    {
        return decimal.Parse(number, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="decimal"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="decimal"/>.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="decimal"/>.</exception>
    public static decimal ParseToDecimal(this ReadOnlySpan<byte> number, NumberStyles style)
    {
        return decimal.Parse(number, style, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="decimal"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Uses <see cref="NumberStyles.Number"/>: thousands separators are allowed, exponents are not.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="decimal"/>.</exception>
    public static decimal ParseToDecimal(this ReadOnlySpan<byte> number, IFormatProvider? provider)
    {
        return decimal.Parse(number, provider);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="decimal"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="decimal"/>.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="decimal"/>.</exception>
    public static decimal ParseToDecimal(
        this ReadOnlySpan<byte> number,
        NumberStyles style,
        IFormatProvider? provider)
    {
        return decimal.Parse(number, style, provider);
    }

    #endregion Parse

    #region TryParse

    // `TryParse` is overloaded for double, float and decimal alike, so `s.TryParse(out var x)` is ambiguous (CS0121):
    // callers must write the out type. `TryParseTo...` names the type and works with `out var`.

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out decimal result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="float"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDecimal(string, out decimal)"/> instead.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    public static bool TryParse(
        [NotNullWhen(true)] this string? number,
        out decimal result)
    {
        return decimal.TryParse(number, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(style, out decimal result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="float"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDecimal(string, NumberStyles, out decimal)"/> instead.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="decimal"/>.</exception>
    public static bool TryParse(
        [NotNullWhen(true)] this string? number,
        NumberStyles style,
        out decimal result)
    {
        return decimal.TryParse(number, style, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(provider, out decimal result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="float"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDecimal(string, IFormatProvider, out decimal)"/> instead.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    public static bool TryParse(
        [NotNullWhen(true)] this string? number,
        IFormatProvider? provider,
        out decimal result)
    {
        return decimal.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(style, provider, out decimal result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="float"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDecimal(string, NumberStyles, IFormatProvider, out decimal)"/> instead.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="decimal"/>.</exception>
    public static bool TryParse(
        [NotNullWhen(true)] this string? number,
        NumberStyles style,
        IFormatProvider? provider,
        out decimal result)
    {
        return decimal.TryParse(number, style, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the invariant culture (<c>.</c> is the decimal separator).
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
        return decimal.TryParse(number, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(style, out decimal result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="float"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDecimal(ReadOnlySpan{char}, NumberStyles, out decimal)"/> instead.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="decimal"/>.</exception>
    public static bool TryParse(
        this ReadOnlySpan<char> number,
        NumberStyles style,
        out decimal result)
    {
        return decimal.TryParse(number, style, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(provider, out decimal result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="float"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDecimal(ReadOnlySpan{char}, IFormatProvider, out decimal)"/> instead.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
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
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(style, provider, out decimal result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="float"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDecimal(ReadOnlySpan{char}, NumberStyles, IFormatProvider, out decimal)"/> instead.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="decimal"/>.</exception>
    public static bool TryParse(
        this ReadOnlySpan<char> number,
        NumberStyles style,
        IFormatProvider? provider,
        out decimal result)
    {
        return decimal.TryParse(number, style, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the invariant culture (<c>.</c> is the decimal separator).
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
        return decimal.TryParse(number, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(style, out decimal result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="float"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDecimal(ReadOnlySpan{byte}, NumberStyles, out decimal)"/> instead.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="decimal"/>.</exception>
    public static bool TryParse(
        this ReadOnlySpan<byte> number,
        NumberStyles style,
        out decimal result)
    {
        return decimal.TryParse(number, style, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(provider, out decimal result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="float"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDecimal(ReadOnlySpan{byte}, IFormatProvider, out decimal)"/> instead.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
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
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(style, provider, out decimal result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="double"/> and <see cref="float"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDecimal(ReadOnlySpan{byte}, NumberStyles, IFormatProvider, out decimal)"/> instead.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="decimal"/>.</exception>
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
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDecimal(out var result)</c>.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    public static bool TryParseToDecimal(
        [NotNullWhen(true)] this string? number,
        out decimal result)
    {
        return decimal.TryParse(number, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDecimal(style, out var result)</c>.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="decimal"/>.</exception>
    public static bool TryParseToDecimal(
        [NotNullWhen(true)] this string? number,
        NumberStyles style,
        out decimal result)
    {
        return decimal.TryParse(number, style, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDecimal(provider, out var result)</c>.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    public static bool TryParseToDecimal(
        [NotNullWhen(true)] this string? number,
        IFormatProvider? provider,
        out decimal result)
    {
        return decimal.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDecimal(style, provider, out var result)</c>.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="decimal"/>.</exception>
    public static bool TryParseToDecimal(
        [NotNullWhen(true)] this string? number,
        NumberStyles style,
        IFormatProvider? provider,
        out decimal result)
    {
        return decimal.TryParse(number, style, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the invariant culture (<c>.</c> is the decimal separator).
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
        return decimal.TryParse(number, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDecimal(style, out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="decimal"/>.</exception>
    public static bool TryParseToDecimal(
        this ReadOnlySpan<char> number,
        NumberStyles style,
        out decimal result)
    {
        return decimal.TryParse(number, style, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDecimal(provider, out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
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
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDecimal(style, provider, out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="decimal"/>.</exception>
    public static bool TryParseToDecimal(
        this ReadOnlySpan<char> number,
        NumberStyles style,
        IFormatProvider? provider,
        out decimal result)
    {
        return decimal.TryParse(number, style, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the invariant culture (<c>.</c> is the decimal separator).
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
        return decimal.TryParse(number, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDecimal(style, out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="decimal"/>.</exception>
    public static bool TryParseToDecimal(
        this ReadOnlySpan<byte> number,
        NumberStyles style,
        out decimal result)
    {
        return decimal.TryParse(number, style, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDecimal(provider, out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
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
    /// Tries to parse <paramref name="number"/> as a <see cref="decimal"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDecimal(style, provider, out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="decimal"/>.</exception>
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
