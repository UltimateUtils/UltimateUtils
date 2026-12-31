using System.Globalization;
using UltimateUtils.Extensions;

namespace UltimateUtils.UnitTests.Extensions;

public class DateTimeExtensionsTests
{
    #region Fluent construction

    [Test]
    public void MonthMethods_CreateTheDate()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(2025.January(24), Is.EqualTo(new DateTime(2025, 1, 24)));
            Assert.That(2025.Jan(24), Is.EqualTo(new DateTime(2025, 1, 24)));
            Assert.That(2025.February(24), Is.EqualTo(new DateTime(2025, 2, 24)));
            Assert.That(2025.Feb(24), Is.EqualTo(new DateTime(2025, 2, 24)));
            Assert.That(2025.March(24), Is.EqualTo(new DateTime(2025, 3, 24)));
            Assert.That(2025.Mar(24), Is.EqualTo(new DateTime(2025, 3, 24)));
            Assert.That(2025.April(24), Is.EqualTo(new DateTime(2025, 4, 24)));
            Assert.That(2025.Apr(24), Is.EqualTo(new DateTime(2025, 4, 24)));
            Assert.That(2025.May(24), Is.EqualTo(new DateTime(2025, 5, 24)));
            Assert.That(2025.June(24), Is.EqualTo(new DateTime(2025, 6, 24)));
            Assert.That(2025.Jun(24), Is.EqualTo(new DateTime(2025, 6, 24)));
            Assert.That(2025.July(24), Is.EqualTo(new DateTime(2025, 7, 24)));
            Assert.That(2025.Jul(24), Is.EqualTo(new DateTime(2025, 7, 24)));
            Assert.That(2025.August(24), Is.EqualTo(new DateTime(2025, 8, 24)));
            Assert.That(2025.Aug(24), Is.EqualTo(new DateTime(2025, 8, 24)));
            Assert.That(2025.September(24), Is.EqualTo(new DateTime(2025, 9, 24)));
            Assert.That(2025.Sep(24), Is.EqualTo(new DateTime(2025, 9, 24)));
            Assert.That(2025.October(24), Is.EqualTo(new DateTime(2025, 10, 24)));
            Assert.That(2025.Oct(24), Is.EqualTo(new DateTime(2025, 10, 24)));
            Assert.That(2025.November(24), Is.EqualTo(new DateTime(2025, 11, 24)));
            Assert.That(2025.Nov(24), Is.EqualTo(new DateTime(2025, 11, 24)));
            Assert.That(2025.December(24), Is.EqualTo(new DateTime(2025, 12, 24)));
            Assert.That(2025.Dec(24), Is.EqualTo(new DateTime(2025, 12, 24)));
        }
    }

    [Test]
    public void MonthMethods_DayDoesNotExist_ThrowArgumentOutOfRangeException()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(2024.Feb(29), Is.EqualTo(new DateTime(2024, 2, 29)));
            Assert.That(() => 2025.Feb(29), Throws.InstanceOf<ArgumentOutOfRangeException>());
        }
    }

    #endregion

    #region At

    [TestCase(DateTimeKind.Unspecified)]
    [TestCase(DateTimeKind.Utc)]
    [TestCase(DateTimeKind.Local)]
    public void At_WithoutKind_ReplacesTheTimeAndKeepsTheKind(DateTimeKind kind)
    {
        var date = new DateTime(2025, 1, 24, 1, 2, 3, 4, 5, kind);
        var expected = new DateTime(2025, 1, 24, 14, 47, 39, kind);

        DateTime[] results =
        [
            date.At(new TimeOnly(14, 47, 39)),
            date.At(14, 47, 39),
            date.At(14, 47, 39, 123),
            date.At(14, 47, 39, 123, 456),
        ];

        using (Assert.EnterMultipleScope())
        {
            Assert.That(results[0], Is.EqualTo(expected));
            Assert.That(results[1], Is.EqualTo(expected));
            Assert.That(results[2], Is.EqualTo(expected.AddMilliseconds(123)));
            Assert.That(results[3], Is.EqualTo(expected.AddMilliseconds(123).AddMicroseconds(456)));

            // The equality of DateTime ignores Kind.
            Assert.That(results.Select(result => result.Kind), Is.All.EqualTo(kind));
        }
    }

    [Test]
    public void At_WithKind_ReplacesTheTimeAndTheKind()
    {
        var date = new DateTime(2025, 1, 24, 1, 2, 3, 4, 5, DateTimeKind.Local);
        var expected = new DateTime(2025, 1, 24, 14, 47, 39);

        DateTime[] results =
        [
            date.At(new TimeOnly(14, 47, 39), DateTimeKind.Utc),
            date.At(14, 47, 39, DateTimeKind.Utc),
            date.At(14, 47, 39, 123, DateTimeKind.Utc),
            date.At(14, 47, 39, 123, 456, DateTimeKind.Utc),
        ];

        using (Assert.EnterMultipleScope())
        {
            Assert.That(results[0], Is.EqualTo(expected));
            Assert.That(results[1], Is.EqualTo(expected));
            Assert.That(results[2], Is.EqualTo(expected.AddMilliseconds(123)));
            Assert.That(results[3], Is.EqualTo(expected.AddMilliseconds(123).AddMicroseconds(456)));
            Assert.That(results.Select(result => result.Kind), Is.All.EqualTo(DateTimeKind.Utc));
        }
    }

    [Test]
    public void At_InvalidTime_ThrowsArgumentOutOfRangeException()
    {
        Assert.That(() => 2025.Jan(24).At(24, 0, 0), Throws.InstanceOf<ArgumentOutOfRangeException>());
    }

    #endregion

    #region In

    [Test]
    public void In_ReadsTheDateInTheCalendar()
    {
        var calendar = new KoreanLunisolarCalendar();

        using (Assert.EnterMultipleScope())
        {
            // Seollal, the 1st day of the 1st lunar month
            Assert.That(2025.Jan(1).In(calendar), Is.EqualTo(new DateTime(2025, 1, 29)));

            // Chuseok, the 15th day of the 8th lunar month: number 9, because 2025 has a leap month after the 6th
            Assert.That(2025.Sep(15).In(calendar), Is.EqualTo(new DateTime(2025, 10, 6)));
        }
    }

    [Test]
    public void In_KeepsTheTimeAndTheKind()
    {
        DateTime dateTime = new DateTime(2025, 1, 24, 14, 47, 39, 123, 456, DateTimeKind.Utc).AddTicks(7);

        DateTime result = dateTime.In(new KoreanLunisolarCalendar());

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.TimeOfDay, Is.EqualTo(dateTime.TimeOfDay));
            Assert.That(result.Kind, Is.EqualTo(DateTimeKind.Utc));
        }
    }

    [Test]
    public void In_DateDoesNotExistInTheCalendar_ThrowsArgumentOutOfRangeException()
    {
        // A lunar month has at most 30 days.
        Assert.That(
            () => 2025.Jan(31).In(new KoreanLunisolarCalendar()),
            Throws.InstanceOf<ArgumentOutOfRangeException>());
    }

    #endregion
}
