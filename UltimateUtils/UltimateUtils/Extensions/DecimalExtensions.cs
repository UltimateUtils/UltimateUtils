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

    /// <summary>
    /// Returns the absolute value of <paramref name="number"/>.
    /// </summary>
    /// <remarks>
    /// Put a negative literal in parentheses: <c>(-2.5m).Abs() == 2.5m</c>. Without them, the minus sign is applied to the result: <c>-2.5m.Abs() == -2.5m</c>.
    /// </remarks>
    public static decimal Abs(this decimal number)
    {
        return Math.Abs(number);
    }

    /// <summary>
    /// Rounds <paramref name="number"/> up to an integer.
    /// </summary>
    /// <remarks>
    /// Put a negative literal in parentheses: <c>(-1.5m).Ceiling() == -1</c>. Without them, the minus sign is applied to the result: <c>-1.5m.Ceiling() == -2</c>.
    /// </remarks>
    public static decimal Ceiling(this decimal number)
    {
        return Math.Ceiling(number);
    }

    /// <summary>
    /// Rounds <paramref name="number"/> down to an integer.
    /// </summary>
    /// <remarks>
    /// Put a negative literal in parentheses: <c>(-1.5m).Floor() == -2</c>. Without them, the minus sign is applied to the result: <c>-1.5m.Floor() == -1</c>.
    /// </remarks>
    public static decimal Floor(this decimal number)
    {
        return Math.Floor(number);
    }
}
