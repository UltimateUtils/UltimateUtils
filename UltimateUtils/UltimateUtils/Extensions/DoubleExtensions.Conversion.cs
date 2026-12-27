namespace UltimateUtils.Extensions;

public static partial class DoubleExtensions
{
    /// <summary>
    /// Converts <paramref name="number"/> to an <see cref="int"/>, rounding to the nearest integer.
    /// </summary>
    /// <remarks>
    /// A value halfway between two integers is rounded to the even one: <c>2.5</c> gives <c>2</c> and <c>3.5</c> gives <c>4</c>. A cast truncates instead.
    /// </remarks>
    /// <param name="number">The number to convert.</param>
    /// <returns>The rounded value.</returns>
    /// <exception cref="OverflowException">The rounded value is outside the range of <see cref="int"/>, or <paramref name="number"/> is NaN.</exception>
    public static int ToInt(this double number)
    {
        return Convert.ToInt32(number);
    }

    /// <summary>
    /// Converts <paramref name="number"/> to a <see cref="long"/>, rounding to the nearest integer.
    /// </summary>
    /// <remarks>
    /// A value halfway between two integers is rounded to the even one: <c>2.5</c> gives <c>2</c> and <c>3.5</c> gives <c>4</c>. A cast truncates instead.
    /// </remarks>
    /// <param name="number">The number to convert.</param>
    /// <returns>The rounded value.</returns>
    /// <exception cref="OverflowException">The rounded value is outside the range of <see cref="long"/>, or <paramref name="number"/> is NaN.</exception>
    public static long ToLong(this double number)
    {
        return Convert.ToInt64(number);
    }

    /// <summary>
    /// Converts <paramref name="number"/> to a <see cref="short"/>, rounding to the nearest integer.
    /// </summary>
    /// <remarks>
    /// A value halfway between two integers is rounded to the even one: <c>2.5</c> gives <c>2</c> and <c>3.5</c> gives <c>4</c>. A cast truncates instead.
    /// </remarks>
    /// <param name="number">The number to convert.</param>
    /// <returns>The rounded value.</returns>
    /// <exception cref="OverflowException">The rounded value is outside the range of <see cref="short"/>, or <paramref name="number"/> is NaN.</exception>
    public static short ToShort(this double number)
    {
        return Convert.ToInt16(number);
    }

    /// <summary>
    /// Converts <paramref name="number"/> to a <see cref="uint"/>, rounding to the nearest integer.
    /// </summary>
    /// <remarks>
    /// A value halfway between two integers is rounded to the even one: <c>2.5</c> gives <c>2</c> and <c>3.5</c> gives <c>4</c>. A cast truncates instead.
    /// </remarks>
    /// <param name="number">The number to convert.</param>
    /// <returns>The rounded value.</returns>
    /// <exception cref="OverflowException">The rounded value is outside the range of <see cref="uint"/>, or <paramref name="number"/> is NaN.</exception>
    public static uint ToUInt(this double number)
    {
        return Convert.ToUInt32(number);
    }

    /// <summary>
    /// Converts <paramref name="number"/> to a <see cref="ulong"/>, rounding to the nearest integer.
    /// </summary>
    /// <remarks>
    /// A value halfway between two integers is rounded to the even one: <c>2.5</c> gives <c>2</c> and <c>3.5</c> gives <c>4</c>. A cast truncates instead.
    /// </remarks>
    /// <param name="number">The number to convert.</param>
    /// <returns>The rounded value.</returns>
    /// <exception cref="OverflowException">The rounded value is outside the range of <see cref="ulong"/>, or <paramref name="number"/> is NaN.</exception>
    public static ulong ToULong(this double number)
    {
        return Convert.ToUInt64(number);
    }

    /// <summary>
    /// Converts <paramref name="number"/> to a <see cref="ushort"/>, rounding to the nearest integer.
    /// </summary>
    /// <remarks>
    /// A value halfway between two integers is rounded to the even one: <c>2.5</c> gives <c>2</c> and <c>3.5</c> gives <c>4</c>. A cast truncates instead.
    /// </remarks>
    /// <param name="number">The number to convert.</param>
    /// <returns>The rounded value.</returns>
    /// <exception cref="OverflowException">The rounded value is outside the range of <see cref="ushort"/>, or <paramref name="number"/> is NaN.</exception>
    public static ushort ToUShort(this double number)
    {
        return Convert.ToUInt16(number);
    }
}
