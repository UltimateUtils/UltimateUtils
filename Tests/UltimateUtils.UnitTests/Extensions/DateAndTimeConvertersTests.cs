using UltimateUtils.Extensions;

namespace UltimateUtils.UnitTests.Extensions;

public class DateAndTimeConvertersTests
{
    private static readonly DateTime DateTime = new(2025, 1, 24, 14, 47, 39);

    [Test]
    public void DateTime_ToDateOnly_ToTimeOnly()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(DateTime.ToDateOnly(), Is.EqualTo(new DateOnly(2025, 1, 24)));
            Assert.That(DateTime.ToTimeOnly(), Is.EqualTo(new TimeOnly(14, 47, 39)));
        }
    }

    [Test]
    public void DateTime_ToDateTimeOffset_WithOffset_KeepsTheTime()
    {
        DateTimeOffset result = DateTime.ToDateTimeOffset(TimeSpan.FromHours(9));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.DateTime, Is.EqualTo(DateTime));
            Assert.That(result.Offset, Is.EqualTo(TimeSpan.FromHours(9)));
        }
    }

    [Test]
    public void DateTime_ToDateTimeOffset_WithoutOffset_UsesLocalOffset()
    {
        DateTimeOffset result = DateTime.ToDateTimeOffset();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.DateTime, Is.EqualTo(DateTime));
            Assert.That(result.Offset, Is.EqualTo(TimeZoneInfo.Local.GetUtcOffset(DateTime)));
        }
    }

    [Test]
    public void DateTime_ToDateTimeOffset_Utc_OnlyAcceptsZeroOffset()
    {
        DateTime utc = DateTime.SpecifyKind(DateTime, DateTimeKind.Utc);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(utc.ToDateTimeOffset().Offset, Is.EqualTo(TimeSpan.Zero));
            Assert.That(utc.ToDateTimeOffset(TimeSpan.Zero).Offset, Is.EqualTo(TimeSpan.Zero));
            Assert.That(() => utc.ToDateTimeOffset(TimeSpan.FromHours(9)), Throws.ArgumentException);
        }
    }

    [Test]
    public void TimeSpan_ToTimeOnly()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(new TimeSpan(14, 47, 39).ToTimeOnly(), Is.EqualTo(new TimeOnly(14, 47, 39)));
            Assert.That(
                () => TimeSpan.FromDays(1).ToTimeOnly(),
                Throws.InstanceOf<ArgumentOutOfRangeException>());
        }
    }

    [Test]
    public void DateOnly_ToDateTime()
    {
        var date = new DateOnly(2025, 1, 24);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(date.ToDateTime(), Is.EqualTo(new DateTime(2025, 1, 24)));
            Assert.That(date.ToDateTime(new TimeOnly(14, 47, 39)), Is.EqualTo(DateTime));
        }
    }

    [Test]
    public void DateOnly_ToDateTimeOffset_IsAtMidnight()
    {
        var date = new DateOnly(2025, 1, 24);
        var midnight = new DateTime(2025, 1, 24);

        DateTimeOffset withOffset = date.ToDateTimeOffset(TimeSpan.FromHours(9));
        DateTimeOffset withoutOffset = date.ToDateTimeOffset();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(withOffset.DateTime, Is.EqualTo(midnight));
            Assert.That(withOffset.Offset, Is.EqualTo(TimeSpan.FromHours(9)));
            Assert.That(withoutOffset.DateTime, Is.EqualTo(midnight));
            Assert.That(withoutOffset.Offset, Is.EqualTo(TimeZoneInfo.Local.GetUtcOffset(midnight)));
        }
    }
}
