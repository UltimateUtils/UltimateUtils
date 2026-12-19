namespace UltimateUtils.Extensions;

public static partial class DateTimeExtensions
{
    // The overloads without a DateTimeKind keep the Kind of `date`, so a UTC or local date stays
    // UTC or local instead of becoming Unspecified.

    public static DateTime At(this DateTime date, TimeOnly time)
    {
        return new DateTime(date.ToDateOnly(), time, date.Kind);
    }

    public static DateTime At(
        this DateTime date,
        TimeOnly time,
        DateTimeKind kind)
    {
        return new DateTime(
            date.ToDateOnly(),
            time,
            kind);
    }

    public static DateTime At(
        this DateTime date,
        int hour,
        int minute,
        int second)
    {
        return new DateTime(
            date.Year,
            date.Month,
            date.Day,
            hour,
            minute,
            second,
            date.Kind);
    }

    public static DateTime At(
        this DateTime date,
        int hour,
        int minute,
        int second,
        DateTimeKind kind)
    {
        return new DateTime(
            date.Year,
            date.Month,
            date.Day,
            hour,
            minute,
            second,
            kind);
    }

    public static DateTime At(
        this DateTime date,
        int hour,
        int minute,
        int second,
        int millisecond)
    {
        return new DateTime(
            date.Year,
            date.Month,
            date.Day,
            hour,
            minute,
            second,
            millisecond,
            date.Kind);
    }

    public static DateTime At(
        this DateTime date,
        int hour,
        int minute,
        int second,
        int millisecond,
        DateTimeKind kind)
    {
        return new DateTime(
            date.Year,
            date.Month,
            date.Day,
            hour,
            minute,
            second,
            millisecond,
            kind);
    }

    public static DateTime At(
        this DateTime date,
        int hour,
        int minute,
        int second,
        int millisecond,
        int microsecond)
    {
        return new DateTime(
            date.Year,
            date.Month,
            date.Day,
            hour,
            minute,
            second,
            millisecond,
            microsecond,
            date.Kind);
    }

    public static DateTime At(
        this DateTime date,
        int hour,
        int minute,
        int second,
        int millisecond,
        int microsecond,
        DateTimeKind kind)
    {
        return new DateTime(
            date.Year,
            date.Month,
            date.Day,
            hour,
            minute,
            second,
            millisecond,
            microsecond,
            kind);
    }
}
