using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace UltimateUtils.Extensions;

public static partial class DoubleExtensions
{
    #region Parse

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="double"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>Uses <see cref="NumberStyles.Float"/> and <see cref="NumberStyles.AllowThousands"/>: exponents and thousands separators are allowed.</para>
    /// <para>A value too large for <see cref="double"/> gives infinity instead of an exception.</para>
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="number"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    public static double ParseToDouble(this string number)
    {
        return double.Parse(number, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="double"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>A value too large for <see cref="double"/> gives infinity instead of an exception.</para>
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="number"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="double"/>.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    public static double ParseToDouble(this string number, NumberStyles style)
    {
        return double.Parse(number, style, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="double"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// <para>Uses <see cref="NumberStyles.Float"/> and <see cref="NumberStyles.AllowThousands"/>: exponents and thousands separators are allowed.</para>
    /// <para>A value too large for <see cref="double"/> gives infinity instead of an exception.</para>
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="number"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    public static double ParseToDouble(this string number, IFormatProvider? provider)
    {
        return double.Parse(number, provider);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="double"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// A value too large for <see cref="double"/> gives infinity instead of an exception.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="number"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="double"/>.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    public static double ParseToDouble(
        this string number,
        NumberStyles style,
        IFormatProvider? provider)
    {
        return double.Parse(number, style, provider);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="double"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>Uses <see cref="NumberStyles.Float"/> and <see cref="NumberStyles.AllowThousands"/>: exponents and thousands separators are allowed.</para>
    /// <para>A value too large for <see cref="double"/> gives infinity instead of an exception.</para>
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    public static double ParseToDouble(this ReadOnlySpan<char> number)
    {
        return double.Parse(number, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="double"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>A value too large for <see cref="double"/> gives infinity instead of an exception.</para>
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="double"/>.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    public static double ParseToDouble(this ReadOnlySpan<char> number, NumberStyles style)
    {
        return double.Parse(number, style, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="double"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// <para>Uses <see cref="NumberStyles.Float"/> and <see cref="NumberStyles.AllowThousands"/>: exponents and thousands separators are allowed.</para>
    /// <para>A value too large for <see cref="double"/> gives infinity instead of an exception.</para>
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    public static double ParseToDouble(
        this ReadOnlySpan<char> number,
        IFormatProvider? provider)
    {
        return double.Parse(number, provider);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="double"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// A value too large for <see cref="double"/> gives infinity instead of an exception.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="double"/>.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    public static double ParseToDouble(
        this ReadOnlySpan<char> number,
        NumberStyles style,
        IFormatProvider? provider)
    {
        return double.Parse(number, style, provider);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="double"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>Uses <see cref="NumberStyles.Float"/> and <see cref="NumberStyles.AllowThousands"/>: exponents and thousands separators are allowed.</para>
    /// <para>A value too large for <see cref="double"/> gives infinity instead of an exception.</para>
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    public static double ParseToDouble(this ReadOnlySpan<byte> number)
    {
        return double.Parse(number, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="double"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>A value too large for <see cref="double"/> gives infinity instead of an exception.</para>
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="double"/>.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    public static double ParseToDouble(this ReadOnlySpan<byte> number, NumberStyles style)
    {
        return double.Parse(number, style, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="double"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// <para>Uses <see cref="NumberStyles.Float"/> and <see cref="NumberStyles.AllowThousands"/>: exponents and thousands separators are allowed.</para>
    /// <para>A value too large for <see cref="double"/> gives infinity instead of an exception.</para>
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    public static double ParseToDouble(
        this ReadOnlySpan<byte> number,
        IFormatProvider? provider)
    {
        return double.Parse(number, provider);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as a <see cref="double"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// A value too large for <see cref="double"/> gives infinity instead of an exception.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="double"/>.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    public static double ParseToDouble(
        this ReadOnlySpan<byte> number,
        NumberStyles style,
        IFormatProvider? provider)
    {
        return double.Parse(number, style, provider);
    }

    #endregion Parse

    #region TryParse

    // `TryParse` is overloaded for double, float and decimal alike, so `s.TryParse(out var x)` is ambiguous (CS0121):
    // callers must write the out type. `TryParseTo...` names the type and works with `out var`.

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(out double result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="float"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDouble(string, out double)"/> instead.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    public static bool TryParse(
        [NotNullWhen(true)] this string? number,
        out double result)
    {
        return double.TryParse(number, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(style, out double result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="float"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDouble(string, NumberStyles, out double)"/> instead.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="double"/>.</exception>
    public static bool TryParse(
        [NotNullWhen(true)] this string? number,
        NumberStyles style,
        out double result)
    {
        return double.TryParse(number, style, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(provider, out double result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="float"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDouble(string, IFormatProvider, out double)"/> instead.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    public static bool TryParse(
        [NotNullWhen(true)] this string? number,
        IFormatProvider? provider,
        out double result)
    {
        return double.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(style, provider, out double result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="float"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDouble(string, NumberStyles, IFormatProvider, out double)"/> instead.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="double"/>.</exception>
    public static bool TryParse(
        [NotNullWhen(true)] this string? number,
        NumberStyles style,
        IFormatProvider? provider,
        out double result)
    {
        return double.TryParse(number, style, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the invariant culture (<c>.</c> is the decimal separator).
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
        return double.TryParse(number, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(style, out double result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="float"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDouble(ReadOnlySpan{char}, NumberStyles, out double)"/> instead.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="double"/>.</exception>
    public static bool TryParse(
        this ReadOnlySpan<char> number,
        NumberStyles style,
        out double result)
    {
        return double.TryParse(number, style, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(provider, out double result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="float"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDouble(ReadOnlySpan{char}, IFormatProvider, out double)"/> instead.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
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
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(style, provider, out double result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="float"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDouble(ReadOnlySpan{char}, NumberStyles, IFormatProvider, out double)"/> instead.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="double"/>.</exception>
    public static bool TryParse(
        this ReadOnlySpan<char> number,
        NumberStyles style,
        IFormatProvider? provider,
        out double result)
    {
        return double.TryParse(number, style, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the invariant culture (<c>.</c> is the decimal separator).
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
        return double.TryParse(number, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(style, out double result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="float"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDouble(ReadOnlySpan{byte}, NumberStyles, out double)"/> instead.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="double"/>.</exception>
    public static bool TryParse(
        this ReadOnlySpan<byte> number,
        NumberStyles style,
        out double result)
    {
        return double.TryParse(number, style, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(provider, out double result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="float"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDouble(ReadOnlySpan{byte}, IFormatProvider, out double)"/> instead.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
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
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Declare <paramref name="result"/> with its type, e.g. <c>s.TryParse(style, provider, out double result)</c>, not <c>out var</c>:
    /// <c>TryParse</c> also exists for <see cref="float"/> and <see cref="decimal"/>, so with <c>out var</c> the call is ambiguous (CS0121).
    /// To use <c>out var</c>, call <see cref="TryParseToDouble(ReadOnlySpan{byte}, NumberStyles, IFormatProvider, out double)"/> instead.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="double"/>.</exception>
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
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDouble(out var result)</c>.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    public static bool TryParseToDouble(
        [NotNullWhen(true)] this string? number,
        out double result)
    {
        return double.TryParse(number, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDouble(style, out var result)</c>.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="double"/>.</exception>
    public static bool TryParseToDouble(
        [NotNullWhen(true)] this string? number,
        NumberStyles style,
        out double result)
    {
        return double.TryParse(number, style, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDouble(provider, out var result)</c>.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    public static bool TryParseToDouble(
        [NotNullWhen(true)] this string? number,
        IFormatProvider? provider,
        out double result)
    {
        return double.TryParse(number, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDouble(style, provider, out var result)</c>.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="double"/>.</exception>
    public static bool TryParseToDouble(
        [NotNullWhen(true)] this string? number,
        NumberStyles style,
        IFormatProvider? provider,
        out double result)
    {
        return double.TryParse(number, style, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the invariant culture (<c>.</c> is the decimal separator).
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
        return double.TryParse(number, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDouble(style, out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="double"/>.</exception>
    public static bool TryParseToDouble(
        this ReadOnlySpan<char> number,
        NumberStyles style,
        out double result)
    {
        return double.TryParse(number, style, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDouble(provider, out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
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
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDouble(style, provider, out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="double"/>.</exception>
    public static bool TryParseToDouble(
        this ReadOnlySpan<char> number,
        NumberStyles style,
        IFormatProvider? provider,
        out double result)
    {
        return double.TryParse(number, style, provider, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the invariant culture (<c>.</c> is the decimal separator).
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
        return double.TryParse(number, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the invariant culture (<c>.</c> is the decimal separator).
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDouble(style, out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="double"/>.</exception>
    public static bool TryParseToDouble(
        this ReadOnlySpan<byte> number,
        NumberStyles style,
        out double result)
    {
        return double.TryParse(number, style, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDouble(provider, out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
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
    /// Tries to parse <paramref name="number"/> as a <see cref="double"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Unlike <c>TryParse</c>, the name says the target type, so <c>out var</c> works: <c>s.TryParseToDouble(style, provider, out var result)</c>.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for <see cref="double"/>.</exception>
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
