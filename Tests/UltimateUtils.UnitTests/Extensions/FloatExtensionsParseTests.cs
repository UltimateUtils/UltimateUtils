using System.Globalization;
using UltimateUtils.Extensions;

namespace UltimateUtils.UnitTests.Extensions;

// Each text can be read in one culture only: "1,234.5" in the invariant culture, "1.234,5" in de-DE,
// and "1234,5" as 1234.5 in the current culture, fr-FR. So a test fails if the wrong culture is used.
[SetCulture("fr-FR")]
public class FloatExtensionsParseTests
{
    private const NumberStyles Style =
        NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint;

    private static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");

    #region Parse

    [Test]
    public void ParseToFloat_WithoutProvider_UsesInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1,234.5".ParseToFloat(), Is.EqualTo(1234.5f));
            Assert.That("1,234.5".AsSpan().ParseToFloat(), Is.EqualTo(1234.5f));
            Assert.That("1,234.5"u8.ParseToFloat(), Is.EqualTo(1234.5f));
        }
    }

    [Test]
    public void ParseToFloat_WithStyle_UsesStyleAndInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("(1,234.5)".ParseToFloat(Style), Is.EqualTo(-1234.5f));
            Assert.That("(1,234.5)".AsSpan().ParseToFloat(Style), Is.EqualTo(-1234.5f));
            Assert.That("(1,234.5)"u8.ParseToFloat(Style), Is.EqualTo(-1234.5f));
        }
    }

    [Test]
    public void ParseToFloat_WithProvider_UsesProvider()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1.234,5".ParseToFloat(German), Is.EqualTo(1234.5f));
            Assert.That("1.234,5".AsSpan().ParseToFloat(German), Is.EqualTo(1234.5f));
            Assert.That("1.234,5"u8.ParseToFloat(German), Is.EqualTo(1234.5f));
        }
    }

    [Test]
    public void ParseToFloat_WithNullProvider_UsesCurrentCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1234,5".ParseToFloat(null), Is.EqualTo(1234.5f));
            Assert.That("1234,5".AsSpan().ParseToFloat(null), Is.EqualTo(1234.5f));
            Assert.That("1234,5"u8.ParseToFloat(null), Is.EqualTo(1234.5f));
        }
    }

    [Test]
    public void ParseToFloat_WithStyleAndProvider_UsesBoth()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("(1.234,5)".ParseToFloat(Style, German), Is.EqualTo(-1234.5f));
            Assert.That("(1.234,5)".AsSpan().ParseToFloat(Style, German), Is.EqualTo(-1234.5f));
            Assert.That("(1.234,5)"u8.ParseToFloat(Style, German), Is.EqualTo(-1234.5f));
        }
    }

    [TestCase("")]
    [TestCase("abc")]
    [TestCase("1.2.3")]
    public void ParseToFloat_InvalidText_ThrowsFormatException(string text)
    {
        Assert.That(() => text.ParseToFloat(), Throws.TypeOf<FormatException>());
    }

    [Test]
    public void ParseToFloat_Null_ThrowsArgumentNullException()
    {
        string text = null!;

        Assert.That(() => text.ParseToFloat(), Throws.ArgumentNullException);
    }

    [Test]
    public void ParseToFloat_TooLarge_ReturnsInfinity()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1e999".ParseToFloat(), Is.EqualTo(float.PositiveInfinity));
            Assert.That("-1e999".ParseToFloat(), Is.EqualTo(float.NegativeInfinity));
        }
    }

    #endregion

    #region TryParse

    [Test]
    public void TryParse_WithoutProvider_UsesInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1,234.5".TryParse(out float fromString), Is.True);
            Assert.That("1,234.5".AsSpan().TryParse(out float fromChars), Is.True);
            Assert.That("1,234.5"u8.TryParse(out float fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(1234.5f));
        }
    }

    [Test]
    public void TryParse_WithStyle_UsesStyleAndInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("(1,234.5)".TryParse(Style, out float fromString), Is.True);
            Assert.That("(1,234.5)".AsSpan().TryParse(Style, out float fromChars), Is.True);
            Assert.That("(1,234.5)"u8.TryParse(Style, out float fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(-1234.5f));
        }
    }

    [Test]
    public void TryParse_WithProvider_UsesProvider()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1.234,5".TryParse(German, out float fromString), Is.True);
            Assert.That("1.234,5".AsSpan().TryParse(German, out float fromChars), Is.True);
            Assert.That("1.234,5"u8.TryParse(German, out float fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(1234.5f));
        }
    }

    [Test]
    public void TryParse_WithNullProvider_UsesCurrentCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1234,5".TryParse(null, out float fromString), Is.True);
            Assert.That("1234,5".AsSpan().TryParse(null, out float fromChars), Is.True);
            Assert.That("1234,5"u8.TryParse(null, out float fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(1234.5f));
        }
    }

    [Test]
    public void TryParse_WithStyleAndProvider_UsesBoth()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("(1.234,5)".TryParse(Style, German, out float fromString), Is.True);
            Assert.That("(1.234,5)".AsSpan().TryParse(Style, German, out float fromChars), Is.True);
            Assert.That("(1.234,5)"u8.TryParse(Style, German, out float fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(-1234.5f));
        }
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("abc")]
    public void TryParse_InvalidText_ReturnsFalseAndZero(string? text)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(text.TryParse(out float result), Is.False);
            Assert.That(result, Is.Zero);
        }
    }

    [Test]
    public void TryParseToFloat_WithoutProvider_UsesInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1,234.5".TryParseToFloat(out float fromString), Is.True);
            Assert.That("1,234.5".AsSpan().TryParseToFloat(out float fromChars), Is.True);
            Assert.That("1,234.5"u8.TryParseToFloat(out float fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(1234.5f));
        }
    }

    [Test]
    public void TryParseToFloat_WithStyle_UsesStyleAndInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("(1,234.5)".TryParseToFloat(Style, out float fromString), Is.True);
            Assert.That("(1,234.5)".AsSpan().TryParseToFloat(Style, out float fromChars), Is.True);
            Assert.That("(1,234.5)"u8.TryParseToFloat(Style, out float fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(-1234.5f));
        }
    }

    [Test]
    public void TryParseToFloat_WithProvider_UsesProvider()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1.234,5".TryParseToFloat(German, out float fromString), Is.True);
            Assert.That("1.234,5".AsSpan().TryParseToFloat(German, out float fromChars), Is.True);
            Assert.That("1.234,5"u8.TryParseToFloat(German, out float fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(1234.5f));
        }
    }

    [Test]
    public void TryParseToFloat_WithNullProvider_UsesCurrentCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1234,5".TryParseToFloat(null, out float fromString), Is.True);
            Assert.That("1234,5".AsSpan().TryParseToFloat(null, out float fromChars), Is.True);
            Assert.That("1234,5"u8.TryParseToFloat(null, out float fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(1234.5f));
        }
    }

    [Test]
    public void TryParseToFloat_WithStyleAndProvider_UsesBoth()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("(1.234,5)".TryParseToFloat(Style, German, out float fromString), Is.True);
            Assert.That("(1.234,5)".AsSpan().TryParseToFloat(Style, German, out float fromChars), Is.True);
            Assert.That("(1.234,5)"u8.TryParseToFloat(Style, German, out float fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(-1234.5f));
        }
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("abc")]
    public void TryParseToFloat_InvalidText_ReturnsFalseAndZero(string? text)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(text.TryParseToFloat(out float result), Is.False);
            Assert.That(result, Is.Zero);
        }
    }

    #endregion
}
