namespace UltimateUtils.Extensions;

public static partial class FloatExtensions
{
    public static bool IsFinite(this float number)
    {
        return float.IsFinite(number);
    }

    public static bool IsInfinity(this float number)
    {
        return float.IsInfinity(number);
    }

    public static bool IsNaN(this float number)
    {
        return float.IsNaN(number);
    }

    /// <summary>
    /// Returns whether <paramref name="number"/> is less than zero.
    /// </summary>
    /// <remarks>
    /// Zero (including <c>-0.0</c>) and NaN are neither positive nor negative.
    /// This differs from <see cref="float.IsNegative(float)"/>, which only checks the sign bit.
    /// </remarks>
    public static bool IsNegative(this float number)
    {
        return number < 0;
    }

    /// <summary>
    /// Returns whether <paramref name="number"/> is greater than zero.
    /// </summary>
    /// <remarks>
    /// Zero (including <c>-0.0</c>) and NaN are neither positive nor negative.
    /// This differs from <see cref="float.IsPositive(float)"/>, which only checks the sign bit.
    /// </remarks>
    public static bool IsPositive(this float number)
    {
        return number > 0;
    }

    public static bool IsNegativeInfinity(this float number)
    {
        return float.IsNegativeInfinity(number);
    }

    public static bool IsPositiveInfinity(this float number)
    {
        return float.IsPositiveInfinity(number);
    }

    public static bool IsPowerOfTwo(this float number)
    {
        return float.IsPow2(number);
    }

    public static bool IsInteger(this float number)
    {
        return float.IsInteger(number);
    }

    public static bool IsEvenInteger(this float number)
    {
        return float.IsEvenInteger(number);
    }

    public static bool IsOddInteger(this float number)
    {
        return float.IsOddInteger(number);
    }

    public static float Pow(this float number, float power)
    {
        return float.Pow(number, power);
    }

    public static float RootN(this float number, int n)
    {
        return float.RootN(number, n);
    }

    public static float Sqrt(this float number)
    {
        return float.Sqrt(number);
    }

    public static float Abs(this float number)
    {
        return MathF.Abs(number);
    }

    public static float Ceiling(this float number)
    {
        return MathF.Ceiling(number);
    }

    public static float Floor(this float number)
    {
        return MathF.Floor(number);
    }
}
