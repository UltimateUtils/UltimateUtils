namespace UltimateUtils.Extensions;

public static partial class IntegerExtensions
{
    /// <summary>
    /// Checks whether <paramref name="number"/> is even.
    /// </summary>
    /// <remarks>
    /// <c>0</c> is even.
    /// </remarks>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is even; otherwise <see langword="false"/>.</returns>
    public static bool IsEven(this int number)
    {
        return (number & 1) == 0;
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is odd.
    /// </summary>
    /// <remarks>
    /// Also works for negative numbers.
    /// </remarks>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is odd; otherwise <see langword="false"/>.</returns>
    public static bool IsOdd(this int number)
    {
        return (number & 1) != 0;
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is a power of two.
    /// </summary>
    /// <remarks>
    /// <c>1</c> is a power of two; <c>0</c> and negative numbers are not.
    /// </remarks>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is a power of two; otherwise <see langword="false"/>.</returns>
    public static bool IsPowerOfTwo(this int number)
    {
        return (number & (number - 1)) == 0
            && number > 0;
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is greater than <c>0</c>.
    /// </summary>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is greater than <c>0</c>; otherwise <see langword="false"/>.</returns>
    public static bool IsPositive(this int number)
    {
        return number > 0;
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is <c>0</c>.
    /// </summary>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is <c>0</c>; otherwise <see langword="false"/>.</returns>
    public static bool IsZero(this int number)
    {
        return number == 0;
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is less than <c>0</c>.
    /// </summary>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is less than <c>0</c>; otherwise <see langword="false"/>.</returns>
    public static bool IsNegative(this int number)
    {
        return number < 0;
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is a prime number.
    /// </summary>
    /// <remarks>
    /// Numbers less than <c>2</c> are not prime. Uses trial division up to the square root of <paramref name="number"/>.
    /// </remarks>
    /// <param name="number">The number to check.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is a prime number; otherwise <see langword="false"/>.</returns>
    public static bool IsPrime(this int number)
    {
        if (number <= 1)
            return false;

        if (number % 2 == 0 || number % 3 == 0)
            return number is 2 or 3;

        // Now, we've excluded all even numbers and 3's multiples
        // so we don't have to check their multiples

        // `i <= number / i` instead of `i * i <= number`: the square overflows int near int.MaxValue.
        for (int i = 5; i <= number / i; i += 6)
        {
            if (number % i == 0 || number % (i + 2) == 0)
                return false;
        }

        return true;
    }

    /// <summary>
    /// Converts <paramref name="number"/> to its binary (base 2) string representation.
    /// </summary>
    /// <remarks>
    /// <c>10.ToBinaryString()</c> gives <c>"1010"</c>. Negative numbers are written in two's complement, as 32 binary digits.
    /// </remarks>
    /// <param name="number">The number to convert.</param>
    /// <returns>The digits, without a <c>0b</c> prefix or leading zeros.</returns>
    public static string ToBinaryString(this int number)
    {
        return Convert.ToString(number, 2);
    }

    /// <summary>
    /// Converts <paramref name="number"/> to its octal (base 8) string representation.
    /// </summary>
    /// <remarks>
    /// <c>10.ToOctalString()</c> gives <c>"12"</c>. Negative numbers are written in two's complement, as 11 octal digits.
    /// </remarks>
    /// <param name="number">The number to convert.</param>
    /// <returns>The digits, without a <c>0</c> prefix or leading zeros.</returns>
    public static string ToOctalString(this int number)
    {
        return Convert.ToString(number, 8);
    }

    /// <summary>
    /// Converts <paramref name="number"/> to its hexadecimal (base 16) string representation.
    /// </summary>
    /// <remarks>
    /// <c>255.ToHexString()</c> gives <c>"ff"</c>. Negative numbers are written in two's complement, as 8 hexadecimal digits.
    /// </remarks>
    /// <param name="number">The number to convert.</param>
    /// <returns>The lowercase digits, without a <c>0x</c> prefix or leading zeros.</returns>
    public static string ToHexString(this int number)
    {
        return Convert.ToString(number, 16);
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is between <paramref name="left"/> and <paramref name="right"/>, excluding both bounds.
    /// </summary>
    /// <remarks>
    /// Always <see langword="false"/> when <paramref name="left"/> is greater than <paramref name="right"/>.
    /// </remarks>
    /// <param name="number">The number to check.</param>
    /// <param name="left">The exclusive lower bound.</param>
    /// <param name="right">The exclusive upper bound.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is between <paramref name="left"/> and <paramref name="right"/>, excluding both bounds; otherwise <see langword="false"/>.</returns>
    public static bool IsInRangeExclusively(this int number, int left, int right)
    {
        return left < number && number < right;
    }

    /// <summary>
    /// Checks whether <paramref name="number"/> is between <paramref name="left"/> and <paramref name="right"/>, including both bounds.
    /// </summary>
    /// <remarks>
    /// Always <see langword="false"/> when <paramref name="left"/> is greater than <paramref name="right"/>.
    /// </remarks>
    /// <param name="number">The number to check.</param>
    /// <param name="left">The inclusive lower bound.</param>
    /// <param name="right">The inclusive upper bound.</param>
    /// <returns><see langword="true"/> if <paramref name="number"/> is between <paramref name="left"/> and <paramref name="right"/>, including both bounds; otherwise <see langword="false"/>.</returns>
    public static bool IsInRangeInclusively(this int number, int left, int right)
    {
        return left <= number && number <= right;
    }
}
