using System.Globalization;
using UltimateUtils.Extensions;

namespace UltimateUtils.UnitTests.Extensions;

// Each text can be read in one culture only: "1,234.5" in the invariant culture, "1.234,5" in de-DE,
// and "1234,5" as 1234.5 in the current culture, fr-FR. So a test fails if the wrong culture is used.
[SetCulture("fr-FR")]
public class DoubleExtensionsParseTests
{
    private const NumberStyles Style =
        NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint;

    private static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");

    #region Parse

    [Test]
    public void ParseToDouble_WithoutProvider_UsesInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1,234.5".ParseToDouble(), Is.EqualTo(1234.5d));
            Assert.That("1,234.5".AsSpan().ParseToDouble(), Is.EqualTo(1234.5d));
            Assert.That("1,234.5"u8.ParseToDouble(), Is.EqualTo(1234.5d));
        }
    }

    [Test]
    public void ParseToDouble_WithStyle_UsesStyleAndInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("(1,234.5)".ParseToDouble(Style), Is.EqualTo(-1234.5d));
            Assert.That("(1,234.5)".AsSpan().ParseToDouble(Style), Is.EqualTo(-1234.5d));
            Assert.That("(1,234.5)"u8.ParseToDouble(Style), Is.EqualTo(-1234.5d));
        }
    }

    [Test]
    public void ParseToDouble_WithProvider_UsesProvider()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1.234,5".ParseToDouble(German), Is.EqualTo(1234.5d));
            Assert.That("1.234,5".AsSpan().ParseToDouble(German), Is.EqualTo(1234.5d));
            Assert.That("1.234,5"u8.ParseToDouble(German), Is.EqualTo(1234.5d));
        }
    }

    [Test]
    public void ParseToDouble_WithNullProvider_UsesCurrentCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1234,5".ParseToDouble(null), Is.EqualTo(1234.5d));
            Assert.That("1234,5".AsSpan().ParseToDouble(null), Is.EqualTo(1234.5d));
            Assert.That("1234,5"u8.ParseToDouble(null), Is.EqualTo(1234.5d));
        }
    }

    [Test]
    public void ParseToDouble_WithStyleAndProvider_UsesBoth()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("(1.234,5)".ParseToDouble(Style, German), Is.EqualTo(-1234.5d));
            Assert.That("(1.234,5)".AsSpan().ParseToDouble(Style, German), Is.EqualTo(-1234.5d));
            Assert.That("(1.234,5)"u8.ParseToDouble(Style, German), Is.EqualTo(-1234.5d));
        }
    }

    [TestCase("")]
    [TestCase("abc")]
    [TestCase("1.2.3")]
    public void ParseToDouble_InvalidText_ThrowsFormatException(string text)
    {
        Assert.That(() => text.ParseToDouble(), Throws.TypeOf<FormatException>());
    }

    [Test]
    public void ParseToDouble_Null_ThrowsArgumentNullException()
    {
        string text = null!;

        Assert.That(() => text.ParseToDouble(), Throws.ArgumentNullException);
    }

    [Test]
    public void ParseToDouble_TooLarge_ReturnsInfinity()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1e999".ParseToDouble(), Is.EqualTo(double.PositiveInfinity));
            Assert.That("-1e999".ParseToDouble(), Is.EqualTo(double.NegativeInfinity));
        }
    }

    #endregion

    #region TryParse

    [Test]
    public void TryParse_WithoutProvider_UsesInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1,234.5".TryParse(out double fromString), Is.True);
            Assert.That("1,234.5".AsSpan().TryParse(out double fromChars), Is.True);
            Assert.That("1,234.5"u8.TryParse(out double fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(1234.5d));
        }
    }

    [Test]
    public void TryParse_WithStyle_UsesStyleAndInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("(1,234.5)".TryParse(Style, out double fromString), Is.True);
            Assert.That("(1,234.5)".AsSpan().TryParse(Style, out double fromChars), Is.True);
            Assert.That("(1,234.5)"u8.TryParse(Style, out double fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(-1234.5d));
        }
    }

    [Test]
    public void TryParse_WithProvider_UsesProvider()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1.234,5".TryParse(German, out double fromString), Is.True);
            Assert.That("1.234,5".AsSpan().TryParse(German, out double fromChars), Is.True);
            Assert.That("1.234,5"u8.TryParse(German, out double fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(1234.5d));
        }
    }

    [Test]
    public void TryParse_WithNullProvider_UsesCurrentCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1234,5".TryParse(null, out double fromString), Is.True);
            Assert.That("1234,5".AsSpan().TryParse(null, out double fromChars), Is.True);
            Assert.That("1234,5"u8.TryParse(null, out double fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(1234.5d));
        }
    }

    [Test]
    public void TryParse_WithStyleAndProvider_UsesBoth()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("(1.234,5)".TryParse(Style, German, out double fromString), Is.True);
            Assert.That("(1.234,5)".AsSpan().TryParse(Style, German, out double fromChars), Is.True);
            Assert.That("(1.234,5)"u8.TryParse(Style, German, out double fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(-1234.5d));
        }
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("abc")]
    public void TryParse_InvalidText_ReturnsFalseAndZero(string? text)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(text.TryParse(out double result), Is.False);
            Assert.That(result, Is.Zero);
        }
    }

    [Test]
    public void TryParseToDouble_WithoutProvider_UsesInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1,234.5".TryParseToDouble(out double fromString), Is.True);
            Assert.That("1,234.5".AsSpan().TryParseToDouble(out double fromChars), Is.True);
            Assert.That("1,234.5"u8.TryParseToDouble(out double fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(1234.5d));
        }
    }

    [Test]
    public void TryParseToDouble_WithStyle_UsesStyleAndInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("(1,234.5)".TryParseToDouble(Style, out double fromString), Is.True);
            Assert.That("(1,234.5)".AsSpan().TryParseToDouble(Style, out double fromChars), Is.True);
            Assert.That("(1,234.5)"u8.TryParseToDouble(Style, out double fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(-1234.5d));
        }
    }

    [Test]
    public void TryParseToDouble_WithProvider_UsesProvider()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1.234,5".TryParseToDouble(German, out double fromString), Is.True);
            Assert.That("1.234,5".AsSpan().TryParseToDouble(German, out double fromChars), Is.True);
            Assert.That("1.234,5"u8.TryParseToDouble(German, out double fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(1234.5d));
        }
    }

    [Test]
    public void TryParseToDouble_WithNullProvider_UsesCurrentCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1234,5".TryParseToDouble(null, out double fromString), Is.True);
            Assert.That("1234,5".AsSpan().TryParseToDouble(null, out double fromChars), Is.True);
            Assert.That("1234,5"u8.TryParseToDouble(null, out double fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(1234.5d));
        }
    }

    [Test]
    public void TryParseToDouble_WithStyleAndProvider_UsesBoth()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("(1.234,5)".TryParseToDouble(Style, German, out double fromString), Is.True);
            Assert.That("(1.234,5)".AsSpan().TryParseToDouble(Style, German, out double fromChars), Is.True);
            Assert.That("(1.234,5)"u8.TryParseToDouble(Style, German, out double fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(-1234.5d));
        }
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("abc")]
    public void TryParseToDouble_InvalidText_ReturnsFalseAndZero(string? text)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(text.TryParseToDouble(out double result), Is.False);
            Assert.That(result, Is.Zero);
        }
    }

    #endregion
}
