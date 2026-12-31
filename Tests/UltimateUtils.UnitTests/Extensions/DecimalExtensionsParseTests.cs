using System.Globalization;
using UltimateUtils.Extensions;

namespace UltimateUtils.UnitTests.Extensions;

// Each text can be read in one culture only: "1,234.5" in the invariant culture, "1.234,5" in de-DE,
// and "1234,5" as 1234.5 in the current culture, fr-FR. So a test fails if the wrong culture is used.
[SetCulture("fr-FR")]
public class DecimalExtensionsParseTests
{
    private const NumberStyles Style =
        NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint;

    private static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");

    #region Parse

    [Test]
    public void ParseToDecimal_WithoutProvider_UsesInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1,234.5".ParseToDecimal(), Is.EqualTo(1234.5m));
            Assert.That("1,234.5".AsSpan().ParseToDecimal(), Is.EqualTo(1234.5m));
            Assert.That("1,234.5"u8.ParseToDecimal(), Is.EqualTo(1234.5m));
        }
    }

    [Test]
    public void ParseToDecimal_WithStyle_UsesStyleAndInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("(1,234.5)".ParseToDecimal(Style), Is.EqualTo(-1234.5m));
            Assert.That("(1,234.5)".AsSpan().ParseToDecimal(Style), Is.EqualTo(-1234.5m));
            Assert.That("(1,234.5)"u8.ParseToDecimal(Style), Is.EqualTo(-1234.5m));
        }
    }

    [Test]
    public void ParseToDecimal_WithProvider_UsesProvider()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1.234,5".ParseToDecimal(German), Is.EqualTo(1234.5m));
            Assert.That("1.234,5".AsSpan().ParseToDecimal(German), Is.EqualTo(1234.5m));
            Assert.That("1.234,5"u8.ParseToDecimal(German), Is.EqualTo(1234.5m));
        }
    }

    [Test]
    public void ParseToDecimal_WithNullProvider_UsesCurrentCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1234,5".ParseToDecimal(null), Is.EqualTo(1234.5m));
            Assert.That("1234,5".AsSpan().ParseToDecimal(null), Is.EqualTo(1234.5m));
            Assert.That("1234,5"u8.ParseToDecimal(null), Is.EqualTo(1234.5m));
        }
    }

    [Test]
    public void ParseToDecimal_WithStyleAndProvider_UsesBoth()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("(1.234,5)".ParseToDecimal(Style, German), Is.EqualTo(-1234.5m));
            Assert.That("(1.234,5)".AsSpan().ParseToDecimal(Style, German), Is.EqualTo(-1234.5m));
            Assert.That("(1.234,5)"u8.ParseToDecimal(Style, German), Is.EqualTo(-1234.5m));
        }
    }

    [TestCase("")]
    [TestCase("abc")]
    [TestCase("1.2.3")]
    public void ParseToDecimal_InvalidText_ThrowsFormatException(string text)
    {
        Assert.That(() => text.ParseToDecimal(), Throws.TypeOf<FormatException>());
    }

    [Test]
    public void ParseToDecimal_Null_ThrowsArgumentNullException()
    {
        string text = null!;

        Assert.That(() => text.ParseToDecimal(), Throws.ArgumentNullException);
    }

    [Test]
    public void ParseToDecimal_TooLarge_ThrowsOverflowException()
    {
        // decimal.MaxValue + 1
        Assert.That(() => "79228162514264337593543950336".ParseToDecimal(), Throws.TypeOf<OverflowException>());
    }

    #endregion

    #region TryParse

    [Test]
    public void TryParse_WithoutProvider_UsesInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1,234.5".TryParse(out decimal fromString), Is.True);
            Assert.That("1,234.5".AsSpan().TryParse(out decimal fromChars), Is.True);
            Assert.That("1,234.5"u8.TryParse(out decimal fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(1234.5m));
        }
    }

    [Test]
    public void TryParse_WithStyle_UsesStyleAndInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("(1,234.5)".TryParse(Style, out decimal fromString), Is.True);
            Assert.That("(1,234.5)".AsSpan().TryParse(Style, out decimal fromChars), Is.True);
            Assert.That("(1,234.5)"u8.TryParse(Style, out decimal fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(-1234.5m));
        }
    }

    [Test]
    public void TryParse_WithProvider_UsesProvider()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1.234,5".TryParse(German, out decimal fromString), Is.True);
            Assert.That("1.234,5".AsSpan().TryParse(German, out decimal fromChars), Is.True);
            Assert.That("1.234,5"u8.TryParse(German, out decimal fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(1234.5m));
        }
    }

    [Test]
    public void TryParse_WithNullProvider_UsesCurrentCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1234,5".TryParse(null, out decimal fromString), Is.True);
            Assert.That("1234,5".AsSpan().TryParse(null, out decimal fromChars), Is.True);
            Assert.That("1234,5"u8.TryParse(null, out decimal fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(1234.5m));
        }
    }

    [Test]
    public void TryParse_WithStyleAndProvider_UsesBoth()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("(1.234,5)".TryParse(Style, German, out decimal fromString), Is.True);
            Assert.That("(1.234,5)".AsSpan().TryParse(Style, German, out decimal fromChars), Is.True);
            Assert.That("(1.234,5)"u8.TryParse(Style, German, out decimal fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(-1234.5m));
        }
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("abc")]
    public void TryParse_InvalidText_ReturnsFalseAndZero(string? text)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(text.TryParse(out decimal result), Is.False);
            Assert.That(result, Is.Zero);
        }
    }

    [Test]
    public void TryParseToDecimal_WithoutProvider_UsesInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1,234.5".TryParseToDecimal(out decimal fromString), Is.True);
            Assert.That("1,234.5".AsSpan().TryParseToDecimal(out decimal fromChars), Is.True);
            Assert.That("1,234.5"u8.TryParseToDecimal(out decimal fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(1234.5m));
        }
    }

    [Test]
    public void TryParseToDecimal_WithStyle_UsesStyleAndInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("(1,234.5)".TryParseToDecimal(Style, out decimal fromString), Is.True);
            Assert.That("(1,234.5)".AsSpan().TryParseToDecimal(Style, out decimal fromChars), Is.True);
            Assert.That("(1,234.5)"u8.TryParseToDecimal(Style, out decimal fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(-1234.5m));
        }
    }

    [Test]
    public void TryParseToDecimal_WithProvider_UsesProvider()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1.234,5".TryParseToDecimal(German, out decimal fromString), Is.True);
            Assert.That("1.234,5".AsSpan().TryParseToDecimal(German, out decimal fromChars), Is.True);
            Assert.That("1.234,5"u8.TryParseToDecimal(German, out decimal fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(1234.5m));
        }
    }

    [Test]
    public void TryParseToDecimal_WithNullProvider_UsesCurrentCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("1234,5".TryParseToDecimal(null, out decimal fromString), Is.True);
            Assert.That("1234,5".AsSpan().TryParseToDecimal(null, out decimal fromChars), Is.True);
            Assert.That("1234,5"u8.TryParseToDecimal(null, out decimal fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(1234.5m));
        }
    }

    [Test]
    public void TryParseToDecimal_WithStyleAndProvider_UsesBoth()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("(1.234,5)".TryParseToDecimal(Style, German, out decimal fromString), Is.True);
            Assert.That("(1.234,5)".AsSpan().TryParseToDecimal(Style, German, out decimal fromChars), Is.True);
            Assert.That("(1.234,5)"u8.TryParseToDecimal(Style, German, out decimal fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(-1234.5m));
        }
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("abc")]
    public void TryParseToDecimal_InvalidText_ReturnsFalseAndZero(string? text)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(text.TryParseToDecimal(out decimal result), Is.False);
            Assert.That(result, Is.Zero);
        }
    }

    #endregion
}
