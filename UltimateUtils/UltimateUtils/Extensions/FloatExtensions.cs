namespace UltimateUtils.Extensions;

public static partial class FloatExtensions
{
    /// <summary>
    /// Checks whether <paramref name="number"/> is finite, that is, neither infinity nor NaN.
    /// </summary>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is finite, that is, neither infinity nor NaN; otherwise <see langword="false"/>.</returns>
    public static bool IsFinite(this float number)
    {
        return float.IsFinite(number);
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is positive or negative infinity.
    /// </summary>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is positive or negative infinity; otherwise <see langword="false"/>.</returns>
    public static bool IsInfinity(this float number)
    {
        return float.IsInfinity(number);
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is NaN (not a number).
    /// </summary>
    /// <remarks>
    /// Use this instead of <c>number == float.NaN</c>, which is always <see langword="false"/>.
    /// </remarks>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is NaN (not a number); otherwise <see langword="false"/>.</returns>
    public static bool IsNaN(this float number)
    {
        return float.IsNaN(number);
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is less than zero.
    /// </summary>
    /// <remarks>
    /// Zero (including <c>-0.0</c>) and NaN are neither positive nor negative.
    /// This differs from <see cref="float.IsNegative(float)"/>, which only checks the sign bit.
    /// </remarks>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is less than zero; otherwise <see langword="false"/>.</returns>
    public static bool IsNegative(this float number)
    {
        return number < 0;
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is greater than zero.
    /// </summary>
    /// <remarks>
    /// Zero (including <c>-0.0</c>) and NaN are neither positive nor negative.
    /// This differs from <see cref="float.IsPositive(float)"/>, which only checks the sign bit.
    /// </remarks>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is greater than zero; otherwise <see langword="false"/>.</returns>
    public static bool IsPositive(this float number)
    {
        return number > 0;
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is negative infinity.
    /// </summary>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is negative infinity; otherwise <see langword="false"/>.</returns>
    public static bool IsNegativeInfinity(this float number)
    {
        return float.IsNegativeInfinity(number);
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is positive infinity.
    /// </summary>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is positive infinity; otherwise <see langword="false"/>.</returns>
    public static bool IsPositiveInfinity(this float number)
    {
        return float.IsPositiveInfinity(number);
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is a power of two.
    /// </summary>
    /// <remarks>
    /// Fractions count too: <c>0.5</c> is a power of two. Zero, negative numbers, NaN and infinity are not.
    /// </remarks>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is a power of two; otherwise <see langword="false"/>.</returns>
    public static bool IsPowerOfTwo(this float number)
    {
        return float.IsPow2(number);
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is an integer, that is, has no fractional part.
    /// </summary>
    /// <remarks>
    /// <c>2.0</c> is an integer; <c>2.5</c> is not. NaN and infinity are not integers.
    /// </remarks>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is an integer, that is, has no fractional part; otherwise <see langword="false"/>.</returns>
    public static bool IsInteger(this float number)
    {
        return float.IsInteger(number);
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is an even integer.
    /// </summary>
    /// <remarks>
    /// A number with a fractional part is neither even nor odd, so <c>!number.IsOddInteger()</c> is not the same.
    /// </remarks>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is an even integer; otherwise <see langword="false"/>.</returns>
    public static bool IsEvenInteger(this float number)
    {
        return float.IsEvenInteger(number);
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is an odd integer.
    /// </summary>
    /// <remarks>
    /// A number with a fractional part is neither even nor odd, so <c>!number.IsEvenInteger()</c> is not the same.
    /// </remarks>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is an odd integer; otherwise <see langword="false"/>.</returns>
    public static bool IsOddInteger(this float number)
    {
        return float.IsOddInteger(number);
    }

    /// <summary>
    /// Raises <paramref name="number"/> to the power <paramref name="power"/>.
    /// </summary>
    /// <remarks>
    /// <para>A negative number raised to a non-integer power gives NaN.</para>
    /// <para>Put a negative literal in parentheses: <c>(-2.0f).Pow(2) == 4</c>. Without them, the minus sign is applied to the result: <c>-2.0f.Pow(2) == -4</c>.</para>
    /// </remarks>
    /// <param name="number">The base.</param>
    /// <param name="power">The exponent.</param>
    /// <returns><paramref name="number"/> raised to <paramref name="power"/>.</returns>
    public static float Pow(this float number, float power)
    {
        return float.Pow(number, power);
    }

    /// <summary>
    /// Computes the <paramref name="n"/>-th root of <paramref name="number"/>.
    /// </summary>
    /// <remarks>
    /// <para>A negative number has a root only when <paramref name="n"/> is odd: <c>-8</c> with <c>3</c> gives <c>-2</c>, and with <c>2</c> gives NaN.</para>
    /// <para>Put a negative literal in parentheses: <c>(-4.0f).RootN(2)</c> is NaN. Without them, the minus sign is applied to the result: <c>-4.0f.RootN(2) == -2</c>.</para>
    /// </remarks>
    /// <param name="number">The number whose root to compute.</param>
    /// <param name="n">The degree of the root, e.g. <c>3</c> for the cube root.</param>
    /// <returns>The <paramref name="n"/>-th root of <paramref name="number"/>.</returns>
    public static float RootN(this float number, int n)
    {
        return float.RootN(number, n);
    }

    /// <summary>
    /// Computes the square root of <paramref name="number"/>.
    /// </summary>
    /// <param name="number">The number whose square root to compute.</param>
    /// <returns>The square root of <paramref name="number"/>, or NaN when <paramref name="number"/> is negative.</returns>
    public static float Sqrt(this float number)
    {
        return float.Sqrt(number);
    }

    /// <summary>
    /// Returns the absolute value of <paramref name="number"/>.
    /// </summary>
    /// <remarks>
    /// Put a negative literal in parentheses: <c>(-2.5f).Abs() == 2.5f</c>. Without them, the minus sign is applied to the result: <c>-2.5f.Abs() == -2.5f</c>.
    /// </remarks>
    /// <param name="number">The number.</param>
    /// <returns>The absolute value of <paramref name="number"/>.</returns>
    public static float Abs(this float number)
    {
        return MathF.Abs(number);
    }

    /// <summary>
    /// Rounds <paramref name="number"/> up to an integer.
    /// </summary>
    /// <remarks>
    /// <para>Rounds toward positive infinity: <c>-1.5</c> gives <c>-1</c>.</para>
    /// <para>Put a negative literal in parentheses: <c>(-1.5f).Ceiling() == -1</c>. Without them, the minus sign is applied to the result: <c>-1.5f.Ceiling() == -2</c>.</para>
    /// </remarks>
    /// <param name="number">The number to round.</param>
    /// <returns>The smallest integer greater than or equal to <paramref name="number"/>, as a <see cref="float"/>.</returns>
    public static float Ceiling(this float number)
    {
        return MathF.Ceiling(number);
    }

    /// <summary>
    /// Rounds <paramref name="number"/> down to an integer.
    /// </summary>
    /// <remarks>
    /// <para>Rounds toward negative infinity: <c>-1.5</c> gives <c>-2</c>.</para>
    /// <para>Put a negative literal in parentheses: <c>(-1.5f).Floor() == -2</c>. Without them, the minus sign is applied to the result: <c>-1.5f.Floor() == -1</c>.</para>
    /// </remarks>
    /// <param name="number">The number to round.</param>
    /// <returns>The largest integer less than or equal to <paramref name="number"/>, as a <see cref="float"/>.</returns>
    public static float Floor(this float number)
    {
        return MathF.Floor(number);
    }
}
