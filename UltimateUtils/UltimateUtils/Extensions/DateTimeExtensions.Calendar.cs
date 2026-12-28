using System.Globalization;

namespace UltimateUtils.Extensions;

public static partial class DateTimeExtensions
{
    /// <summary>
    /// Creates a <see cref="DateTime"/> by reading the year, month and day numbers of
    /// <paramref name="dateTime"/> as a date in <paramref name="calendar"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This does not convert between calendars: <c>2025.Jan(24).In(calendar)</c> is the same as
    /// <c>new DateTime(2025, 1, 24, calendar)</c>. The time of day and the <see cref="DateTime.Kind"/> are kept.
    /// </para>
    /// <para>
    /// The month is the month number in <paramref name="calendar"/>. In lunisolar calendars a leap month
    /// takes a number of its own, so the months after it are shifted by one.
    /// </para>
    /// <para>
    /// Dates that do not exist in the Gregorian calendar (e.g. February 30 or a 13th month) cannot be
    /// written this way; use the <see cref="DateTime"/> constructor instead.
    /// </para>
    /// </remarks>
    /// <param name="dateTime">The year, month, day and time of day to use.</param>
    /// <param name="calendar">The calendar in which to read the year, month and day.</param>
    /// <returns>The <see cref="DateTime"/> for that date in <paramref name="calendar"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The date does not exist in <paramref name="calendar"/>.</exception>
    public static DateTime In(this DateTime dateTime, Calendar calendar)
    {
        // The constructor only goes down to microseconds, so add the remaining 100 ns ticks back.
        return new DateTime(
            dateTime.Year,
            dateTime.Month,
            dateTime.Day,
            dateTime.Hour,
            dateTime.Minute,
            dateTime.Second,
            dateTime.Millisecond,
            dateTime.Microsecond,
            calendar,
            dateTime.Kind)
            .AddTicks(dateTime.Ticks % TimeSpan.TicksPerMicrosecond);
    }
}
