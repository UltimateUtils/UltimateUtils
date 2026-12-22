namespace UltimateUtils.Extensions;

public static partial class DecimalExtensions
{
    /// <summary>
    /// Returns whether <paramref name="number"/> is less than zero.
    /// </summary>
    /// <remarks>
    /// Zero is neither positive nor negative.
    /// This differs from <see cref="decimal.IsNegative(decimal)"/>, which only checks the sign bit.
    /// </remarks>
    public static bool IsNegative(this decimal number)
    {
        return number < 0;
    }

    /// <summary>
    /// Returns whether <paramref name="number"/> is greater than zero.
    /// </summary>
    /// <remarks>
    /// Zero is neither positive nor negative.
    /// This differs from <see cref="decimal.IsPositive(decimal)"/>, which only checks the sign bit.
    /// </remarks>
    public static bool IsPositive(this decimal number)
    {
        return number > 0;
    }

    public static bool IsInteger(this decimal number)
    {
        return decimal.IsInteger(number);
    }

    public static bool IsEvenInteger(this decimal number)
    {
        return decimal.IsEvenInteger(number);
    }

    public static bool IsOddInteger(this decimal number)
    {
        return decimal.IsOddInteger(number);
    }

    public static decimal Abs(this decimal number)
    {
        return Math.Abs(number);
    }

    public static decimal Ceiling(this decimal number)
    {
        return Math.Ceiling(number);
    }

    public static decimal Floor(this decimal number)
    {
        return Math.Floor(number);
    }
}
