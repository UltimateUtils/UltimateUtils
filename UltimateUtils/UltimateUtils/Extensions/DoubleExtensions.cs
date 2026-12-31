namespace UltimateUtils.Extensions;

public static partial class DoubleExtensions
{
    /// <summary>
    /// Checks whether <paramref name="number"/> is finite, that is, neither infinity nor NaN.
    /// </summary>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is finite, that is, neither infinity nor NaN; otherwise <see langword="false"/>.</returns>
    public static bool IsFinite(this double number)
    {
        return double.IsFinite(number);
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is positive or negative infinity.
    /// </summary>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is positive or negative infinity; otherwise <see langword="false"/>.</returns>
    public static bool IsInfinity(this double number)
    {
        return double.IsInfinity(number);
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is NaN (not a number).
    /// </summary>
    /// <remarks>
    /// Use this instead of <c>number == double.NaN</c>, which is always <see langword="false"/>.
    /// </remarks>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is NaN (not a number); otherwise <see langword="false"/>.</returns>
    public static bool IsNaN(this double number)
    {
        return double.IsNaN(number);
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is less than zero.
    /// </summary>
    /// <remarks>
    /// Zero (including <c>-0.0</c>) and NaN are neither positive nor negative.
    /// This differs from <see cref="double.IsNegative(double)"/>, which only checks the sign bit.
    /// </remarks>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is less than zero; otherwise <see langword="false"/>.</returns>
    public static bool IsNegative(this double number)
    {
        return number < 0;
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is greater than zero.
    /// </summary>
    /// <remarks>
    /// Zero (including <c>-0.0</c>) and NaN are neither positive nor negative.
    /// This differs from <see cref="double.IsPositive(double)"/>, which only checks the sign bit.
    /// </remarks>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is greater than zero; otherwise <see langword="false"/>.</returns>
    public static bool IsPositive(this double number)
    {
        return number > 0;
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is negative infinity.
    /// </summary>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is negative infinity; otherwise <see langword="false"/>.</returns>
    public static bool IsNegativeInfinity(this double number)
    {
        return double.IsNegativeInfinity(number);
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is positive infinity.
    /// </summary>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is positive infinity; otherwise <see langword="false"/>.</returns>
    public static bool IsPositiveInfinity(this double number)
    {
        return double.IsPositiveInfinity(number);
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is a power of two.
    /// </summary>
    /// <remarks>
    /// Fractions count too: <c>0.5</c> is a power of two. Zero, negative numbers, NaN and infinity are not.
    /// </remarks>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is a power of two; otherwise <see langword="false"/>.</returns>
    public static bool IsPowerOfTwo(this double number)
    {
        return double.IsPow2(number);
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is an integer, that is, has no fractional part.
    /// </summary>
    /// <remarks>
    /// <c>2.0</c> is an integer; <c>2.5</c> is not. NaN and infinity are not integers.
    /// </remarks>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is an integer, that is, has no fractional part; otherwise <see langword="false"/>.</returns>
    public static bool IsInteger(this double number)
    {
        return double.IsInteger(number);
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is an even integer.
    /// </summary>
    /// <remarks>
    /// A number with a fractional part is neither even nor odd, so <c>!number.IsOddInteger()</c> is not the same.
    /// </remarks>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is an even integer; otherwise <see langword="false"/>.</returns>
    public static bool IsEvenInteger(this double number)
    {
        return double.IsEvenInteger(number);
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is an odd integer.
    /// </summary>
    /// <remarks>
    /// A number with a fractional part is neither even nor odd, so <c>!number.IsEvenInteger()</c> is not the same.
    /// </remarks>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is an odd integer; otherwise <see langword="false"/>.</returns>
    public static bool IsOddInteger(this double number)
    {
        return double.IsOddInteger(number);
    }

    /// <summary>
    /// Raises <paramref name="number"/> to the power <paramref name="power"/>.
    /// </summary>
    /// <remarks>
    /// <para>A negative number raised to a non-integer power gives NaN.</para>
    /// <para>Put a negative literal in parentheses: <c>(-2.0).Pow(2) == 4</c>. Without them, the minus sign is applied to the result: <c>-2.0.Pow(2) == -4</c>.</para>
    /// </remarks>
    /// <param name="number">The base.</param>
    /// <param name="power">The exponent.</param>
    /// <returns><paramref name="number"/> raised to <paramref name="power"/>.</returns>
    public static double Pow(this double number, double power)
    {
        return Math.Pow(number, power);
    }

    /// <summary>
    /// Computes the <paramref name="n"/>-th root of <paramref name="number"/>.
    /// </summary>
    /// <remarks>
    /// <para>A negative number has a root only when <paramref name="n"/> is odd: <c>-8</c> with <c>3</c> gives <c>-2</c>, and with <c>2</c> gives NaN.</para>
    /// <para>Put a negative literal in parentheses: <c>(-4.0).RootN(2)</c> is NaN. Without them, the minus sign is applied to the result: <c>-4.0.RootN(2) == -2</c>.</para>
    /// </remarks>
    /// <param name="number">The number whose root to compute.</param>
    /// <param name="n">The degree of the root, e.g. <c>3</c> for the cube root.</param>
    /// <returns>The <paramref name="n"/>-th root of <paramref name="number"/>.</returns>
    public static double RootN(this double number, int n)
    {
        return double.RootN(number, n);
    }

    /// <summary>
    /// Computes the square root of <paramref name="number"/>.
    /// </summary>
    /// <param name="number">The number whose square root to compute.</param>
    /// <returns>The square root of <paramref name="number"/>, or NaN when <paramref name="number"/> is negative.</returns>
    public static double Sqrt(this double number)
    {
        return Math.Sqrt(number);
    }

    /// <summary>
    /// Returns the absolute value of <paramref name="number"/>.
    /// </summary>
    /// <remarks>
    /// Put a negative literal in parentheses: <c>(-2.5).Abs() == 2.5</c>. Without them, the minus sign is applied to the result: <c>-2.5.Abs() == -2.5</c>.
    /// </remarks>
    /// <param name="number">The number.</param>
    /// <returns>The absolute value of <paramref name="number"/>.</returns>
    public static double Abs(this double number)
    {
        return Math.Abs(number);
    }

    /// <summary>
    /// Rounds <paramref name="number"/> up to an integer.
    /// </summary>
    /// <remarks>
    /// <para>Rounds toward positive infinity: <c>-1.5</c> gives <c>-1</c>.</para>
    /// <para>Put a negative literal in parentheses: <c>(-1.5).Ceiling() == -1</c>. Without them, the minus sign is applied to the result: <c>-1.5.Ceiling() == -2</c>.</para>
    /// </remarks>
    /// <param name="number">The number to round.</param>
    /// <returns>The smallest integer greater than or equal to <paramref name="number"/>, as a <see cref="double"/>.</returns>
    public static double Ceiling(this double number)
    {
        return Math.Ceiling(number);
    }

    /// <summary>
    /// Rounds <paramref name="number"/> down to an integer.
    /// </summary>
    /// <remarks>
    /// <para>Rounds toward negative infinity: <c>-1.5</c> gives <c>-2</c>.</para>
    /// <para>Put a negative literal in parentheses: <c>(-1.5).Floor() == -2</c>. Without them, the minus sign is applied to the result: <c>-1.5.Floor() == -1</c>.</para>
    /// </remarks>
    /// <param name="number">The number to round.</param>
    /// <returns>The largest integer less than or equal to <paramref name="number"/>, as a <see cref="double"/>.</returns>
    public static double Floor(this double number)
    {
        return Math.Floor(number);
    }
}
