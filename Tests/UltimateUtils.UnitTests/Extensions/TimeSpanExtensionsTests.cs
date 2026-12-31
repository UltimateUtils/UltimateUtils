using UltimateUtils.Extensions;

namespace UltimateUtils.UnitTests.Extensions;

public class TimeSpanExtensionsTests
{
    [Test]
    public void SingleUnit()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(2.Days(), Is.EqualTo(new TimeSpan(2, 0, 0, 0)));
            Assert.That(2.Hours(), Is.EqualTo(new TimeSpan(2, 0, 0)));
            Assert.That(2.Minutes(), Is.EqualTo(new TimeSpan(0, 2, 0)));
            Assert.That(2.Seconds(), Is.EqualTo(new TimeSpan(0, 0, 2)));
            Assert.That((-2).Hours(), Is.EqualTo(new TimeSpan(-2, 0, 0)));
        }
    }

    [Test]
    public void Additions_AreSummed()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(1.Days(2.Hours(13.Minutes(42.Seconds()))), Is.EqualTo(new TimeSpan(1, 2, 13, 42)));
            Assert.That(1.Days(2.Hours(), 13.Minutes(), 42.Seconds()), Is.EqualTo(new TimeSpan(1, 2, 13, 42)));
            Assert.That(2.Hours(13.Minutes(), 42.Seconds()), Is.EqualTo(new TimeSpan(2, 13, 42)));
            Assert.That(13.Minutes(42.Seconds(), 1.Seconds()), Is.EqualTo(new TimeSpan(0, 13, 43)));
            Assert.That(42.Seconds(1.Seconds(), 2.Seconds()), Is.EqualTo(new TimeSpan(0, 0, 45)));
        }
    }
}
