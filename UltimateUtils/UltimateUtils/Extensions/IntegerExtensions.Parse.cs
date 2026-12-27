using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace UltimateUtils.Extensions;

public static partial class IntegerExtensions
{
    #region Parse

    /// <summary>
    /// Parses <paramref name="number"/> as an <see cref="int"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>Uses <see cref="NumberStyles.Integer"/>: surrounding white space and a leading sign are allowed, thousands separators and decimal points are not.</para>
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="number"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="int"/>.</exception>
    public static int ParseToInt(this string number)
    {
        return int.Parse(number, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as an <see cref="int"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="number"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for integers.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="int"/>.</exception>
    public static int ParseToInt(this string number, NumberStyles style)
    {
        return
            int.Parse(
                number,
                style,
                CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as an <see cref="int"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Uses <see cref="NumberStyles.Integer"/>: surrounding white space and a leading sign are allowed, thousands separators and decimal points are not.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="number"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="int"/>.</exception>
    public static int ParseToInt(this string number, IFormatProvider? provider)
    {
        return int.Parse(number, provider);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as an <see cref="int"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <param name="number">The string to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="number"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for integers.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="int"/>.</exception>
    public static int ParseToInt(
        this string number,
        NumberStyles style,
        IFormatProvider? provider)
    {
        return
            int.Parse(
                number,
                style,
                provider);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as an <see cref="int"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>The character is read as a digit, not as its character code: <c>'7'</c> gives <c>7</c>, not <c>55</c>.</para>
    /// </remarks>
    /// <param name="number">The character to parse.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    public static int ParseToInt(this char number)
    {
        return int.Parse(number.ToString(), CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as an <see cref="int"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.
    /// </remarks>
    /// <param name="number">The character to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for integers.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    public static int ParseToInt(this char number, NumberStyles style)
    {
        return
            int.Parse(
                number.ToString(),
                style,
                CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as an <see cref="int"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// The character is read as a digit, not as its character code: <c>'7'</c> gives <c>7</c>, not <c>55</c>.
    /// </remarks>
    /// <param name="number">The character to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    public static int ParseToInt(this char number, IFormatProvider? provider)
    {
        return int.Parse(number.ToString(), provider);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as an <see cref="int"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <param name="number">The character to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for integers.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    public static int ParseToInt(
        this char number,
        NumberStyles style,
        IFormatProvider? provider)
    {
        return
            int.Parse(
                number.ToString(),
                style,
                provider);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as an <see cref="int"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>Uses <see cref="NumberStyles.Integer"/>: surrounding white space and a leading sign are allowed, thousands separators and decimal points are not.</para>
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="int"/>.</exception>
    public static int ParseToInt(this ReadOnlySpan<char> number)
    {
        return int.Parse(number, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as an <see cref="int"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for integers.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="int"/>.</exception>
    public static int ParseToInt(this ReadOnlySpan<char> number, NumberStyles style)
    {
        return
            int.Parse(
                number,
                style,
                CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as an <see cref="int"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Uses <see cref="NumberStyles.Integer"/>: surrounding white space and a leading sign are allowed, thousands separators and decimal points are not.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="int"/>.</exception>
    public static int ParseToInt(this ReadOnlySpan<char> number, IFormatProvider? provider)
    {
        return int.Parse(number, provider);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as an <see cref="int"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for integers.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="int"/>.</exception>
    public static int ParseToInt(
        this ReadOnlySpan<char> number,
        NumberStyles style,
        IFormatProvider? provider)
    {
        return
            int.Parse(
                number,
                style,
                provider);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as an <see cref="int"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>Uses <see cref="NumberStyles.Integer"/>: surrounding white space and a leading sign are allowed, thousands separators and decimal points are not.</para>
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="int"/>.</exception>
    public static int ParseToInt(this ReadOnlySpan<byte> number)
    {
        return int.Parse(number, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as an <see cref="int"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for integers.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="int"/>.</exception>
    public static int ParseToInt(this ReadOnlySpan<byte> number, NumberStyles style)
    {
        return
            int.Parse(
                number,
                style,
                CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as an <see cref="int"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Uses <see cref="NumberStyles.Integer"/>: surrounding white space and a leading sign are allowed, thousands separators and decimal points are not.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="int"/>.</exception>
    public static int ParseToInt(this ReadOnlySpan<byte> number, IFormatProvider? provider)
    {
        return int.Parse(number, provider);
    }

    /// <summary>
    /// Parses <paramref name="number"/> as an <see cref="int"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <returns>The parsed value.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for integers.</exception>
    /// <exception cref="FormatException"><paramref name="number"/> is not in the correct format.</exception>
    /// <exception cref="OverflowException"><paramref name="number"/> is outside the range of <see cref="int"/>.</exception>
    public static int ParseToInt(
        this ReadOnlySpan<byte> number,
        NumberStyles style,
        IFormatProvider? provider)
    {
        return
            int.Parse(
                number,
                style,
                provider);
    }

    #endregion Parse

    #region TryParse

    /// <summary>
    /// Tries to parse <paramref name="number"/> as an <see cref="int"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>Uses <see cref="NumberStyles.Integer"/>: surrounding white space and a leading sign are allowed, thousands separators and decimal points are not.</para>
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    public static bool TryParseToInt([NotNullWhen(true)] this string? number, out int result)
    {
        return
            int.TryParse(
                number,
                CultureInfo.InvariantCulture,
                out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as an <see cref="int"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for integers.</exception>
    public static bool TryParseToInt(
        [NotNullWhen(true)] this string? number,
        NumberStyles style,
        out int result)
    {
        return
            int.TryParse(
                number,
                style,
                CultureInfo.InvariantCulture,
                out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as an <see cref="int"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Uses <see cref="NumberStyles.Integer"/>: surrounding white space and a leading sign are allowed, thousands separators and decimal points are not.
    /// </remarks>
    /// <param name="number">The string to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    public static bool TryParseToInt(
        [NotNullWhen(true)] this string? number,
        IFormatProvider? provider,
        out int result)
    {
        return
            int.TryParse(
                number,
                provider,
                out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as an <see cref="int"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <param name="number">The string to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for integers.</exception>
    public static bool TryParseToInt(
        [NotNullWhen(true)] this string? number,
        NumberStyles style,
        IFormatProvider? provider,
        out int result)
    {
        return
            int.TryParse(
                number,
                style,
                provider,
                out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as an <see cref="int"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>The character is read as a digit, not as its character code: <c>'7'</c> gives <c>7</c>, not <c>55</c>.</para>
    /// </remarks>
    /// <param name="number">The character to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToInt(
        this char number,
        out int result)
    {
        return
            int.TryParse(
                number.ToString(),
                CultureInfo.InvariantCulture,
                out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as an <see cref="int"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.
    /// </remarks>
    /// <param name="number">The character to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for integers.</exception>
    public static bool TryParseToInt(
        this char number,
        NumberStyles style,
        out int result)
    {
        return
            int.TryParse(
                number.ToString(),
                style,
                CultureInfo.InvariantCulture,
                out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as an <see cref="int"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// The character is read as a digit, not as its character code: <c>'7'</c> gives <c>7</c>, not <c>55</c>.
    /// </remarks>
    /// <param name="number">The character to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToInt(
        this char number,
        IFormatProvider? provider,
        out int result)
    {
        return
            int.TryParse(
                number.ToString(),
                provider,
                out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as an <see cref="int"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <param name="number">The character to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for integers.</exception>
    public static bool TryParseToInt(
        this char number,
        NumberStyles style,
        IFormatProvider? provider,
        out int result)
    {
        return
            int.TryParse(
                number.ToString(),
                style,
                provider,
                out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as an <see cref="int"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>The character is read as a digit, not as its character code: <c>'7'</c> gives <c>7</c>, not <c>55</c>.</para>
    /// </remarks>
    /// <param name="number">The character to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    public static bool TryParseToInt(
        [NotNullWhen(true)] this char? number,
        out int result)
    {
        return
            int.TryParse(
                number?.ToString(),
                CultureInfo.InvariantCulture,
                out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as an <see cref="int"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.
    /// </remarks>
    /// <param name="number">The character to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for integers.</exception>
    public static bool TryParseToInt(
        [NotNullWhen(true)] this char? number,
        NumberStyles style,
        out int result)
    {
        return
            int.TryParse(
                number?.ToString(),
                style,
                CultureInfo.InvariantCulture,
                out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as an <see cref="int"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// The character is read as a digit, not as its character code: <c>'7'</c> gives <c>7</c>, not <c>55</c>.
    /// </remarks>
    /// <param name="number">The character to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    public static bool TryParseToInt(
        [NotNullWhen(true)] this char? number,
        IFormatProvider? provider,
        out int result)
    {
        return
            int.TryParse(
                number?.ToString(),
                provider,
                out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as an <see cref="int"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <param name="number">The character to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>, also when <paramref name="number"/> is <see langword="null"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for integers.</exception>
    public static bool TryParseToInt(
        [NotNullWhen(true)] this char? number,
        NumberStyles style,
        IFormatProvider? provider,
        out int result)
    {
        return
            int.TryParse(
                number?.ToString(),
                style,
                provider,
                out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as an <see cref="int"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>Uses <see cref="NumberStyles.Integer"/>: surrounding white space and a leading sign are allowed, thousands separators and decimal points are not.</para>
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToInt(
        this ReadOnlySpan<char> number,
        out int result)
    {
        return
            int.TryParse(
                number,
                CultureInfo.InvariantCulture,
                out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as an <see cref="int"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for integers.</exception>
    public static bool TryParseToInt(
        this ReadOnlySpan<char> number,
        NumberStyles style,
        out int result)
    {
        return
            int.TryParse(
                number,
                style,
                CultureInfo.InvariantCulture,
                out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as an <see cref="int"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Uses <see cref="NumberStyles.Integer"/>: surrounding white space and a leading sign are allowed, thousands separators and decimal points are not.
    /// </remarks>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToInt(
        this ReadOnlySpan<char> number,
        IFormatProvider? provider,
        out int result)
    {
        return
            int.TryParse(
                number,
                provider,
                out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as an <see cref="int"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <param name="number">The span of characters to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for integers.</exception>
    public static bool TryParseToInt(
        this ReadOnlySpan<char> number,
        NumberStyles style,
        IFormatProvider? provider,
        out int result)
    {
        return
            int.TryParse(
                number,
                style,
                provider,
                out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as an <see cref="int"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// <para>The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.</para>
    /// <para>Uses <see cref="NumberStyles.Integer"/>: surrounding white space and a leading sign are allowed, thousands separators and decimal points are not.</para>
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToInt(
        this ReadOnlySpan<byte> number,
        out int result)
    {
        return
            int.TryParse(
                number,
                CultureInfo.InvariantCulture,
                out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as an <see cref="int"/> using the invariant culture.
    /// </summary>
    /// <remarks>
    /// The result does not depend on <see cref="CultureInfo.CurrentCulture"/>. For culture-specific input, pass the culture as the provider.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for integers.</exception>
    public static bool TryParseToInt(
        this ReadOnlySpan<byte> number,
        NumberStyles style,
        out int result)
    {
        return
            int.TryParse(
                number,
                style,
                CultureInfo.InvariantCulture,
                out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as an <see cref="int"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <remarks>
    /// Uses <see cref="NumberStyles.Integer"/>: surrounding white space and a leading sign are allowed, thousands separators and decimal points are not.
    /// </remarks>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryParseToInt(
        this ReadOnlySpan<byte> number,
        IFormatProvider? provider,
        out int result)
    {
        return
            int.TryParse(
                number,
                provider,
                out result);
    }

    /// <summary>
    /// Tries to parse <paramref name="number"/> as an <see cref="int"/> using the culture-specific format of <paramref name="provider"/>.
    /// </summary>
    /// <param name="number">The span of UTF-8 bytes to parse.</param>
    /// <param name="style">A bitwise combination of enumeration values that indicates the permitted format of <paramref name="number"/>.</param>
    /// <param name="provider">The culture-specific format to use, or <see langword="null"/> for the current culture.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>; otherwise <c>0</c>.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> was parsed successfully; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="style"/> is not a valid combination for integers.</exception>
    public static bool TryParseToInt(
        this ReadOnlySpan<byte> number,
        NumberStyles style,
        IFormatProvider? provider,
        out int result)
    {
        return
            int.TryParse(
                number,
                style,
                provider,
                out result);
    }

    #endregion TryParse
}
