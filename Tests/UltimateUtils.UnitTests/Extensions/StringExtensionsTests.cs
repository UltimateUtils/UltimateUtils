using UltimateUtils.Extensions;

namespace UltimateUtils.UnitTests.Extensions;

public class StringExtensionsTests
{
    [TestCase(null, true, true)]
    [TestCase("", true, true)]
    [TestCase(" \t\n", false, true)]
    [TestCase("a", false, false)]
    public void NullOrEmpty_NullOrWhiteSpace(string? text, bool isNullOrEmpty, bool isNullOrWhiteSpace)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(text.IsNullOrEmpty(), Is.EqualTo(isNullOrEmpty));
            Assert.That(text.IsNotNullOrEmpty(), Is.EqualTo(!isNullOrEmpty));
            Assert.That(text.IsNullOrWhiteSpace(), Is.EqualTo(isNullOrWhiteSpace));
            Assert.That(text.IsNotNullOrWhiteSpace(), Is.EqualTo(!isNullOrWhiteSpace));
        }
    }

    [Test]
    public void JoinToString_Strings()
    {
        string?[] items = ["a", null, "b"];

        using (Assert.EnterMultipleScope())
        {
            Assert.That(items.JoinToString(), Is.EqualTo("ab"));
            Assert.That(items.JoinToString(", "), Is.EqualTo("a, , b"));
            Assert.That(Array.Empty<string>().JoinToString(", "), Is.Empty);
        }
    }

    [Test]
    public void JoinToString_NonStrings()
    {
        int[] items = [1, 2, 3];

        using (Assert.EnterMultipleScope())
        {
            Assert.That(items.JoinToString(), Is.EqualTo("123"));
            Assert.That(items.JoinToString("-"), Is.EqualTo("1-2-3"));
        }
    }

    [Test]
    [SetCulture("de-DE")]
    public void JoinToString_NonStrings_UsesCurrentCulture()
    {
        double[] items = [1.5, 2.5];

        Assert.That(items.JoinToString("; "), Is.EqualTo("1,5; 2,5"));
    }
}
