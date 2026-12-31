using System.Globalization;
using UltimateUtils.Extensions;

namespace UltimateUtils.UnitTests.Extensions;

// The provider writes the minus sign as "~", and the current culture (sv-SE) as U+2212.
// The invariant culture reads neither, so a test fails if the wrong culture is used.
[SetCulture("sv-SE")]
public class IntegerExtensionsParseTests
{
    private const NumberStyles Style = NumberStyles.AllowLeadingSign | NumberStyles.AllowThousands;

    private static readonly NumberFormatInfo Provider = new() { NegativeSign = "~" };

    #region Parse

    [Test]
    public void ParseToInt_WithoutProvider_UsesInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(" -12 ".ParseToInt(), Is.EqualTo(-12));
            Assert.That(" -12 ".AsSpan().ParseToInt(), Is.EqualTo(-12));
            Assert.That(" -12 "u8.ParseToInt(), Is.EqualTo(-12));

            Assert.That(() => "\u221212".ParseToInt(), Throws.TypeOf<FormatException>());
            Assert.That(() => "\u221212".AsSpan().ParseToInt(), Throws.TypeOf<FormatException>());
            Assert.That(() => "\u221212"u8.ParseToInt(), Throws.TypeOf<FormatException>());
        }
    }

    [Test]
    public void ParseToInt_WithStyle_UsesStyleAndInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("-1,234".ParseToInt(Style), Is.EqualTo(-1234));
            Assert.That("-1,234".AsSpan().ParseToInt(Style), Is.EqualTo(-1234));
            Assert.That("-1,234"u8.ParseToInt(Style), Is.EqualTo(-1234));
        }
    }

    [Test]
    public void ParseToInt_WithProvider_UsesProvider()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("~12".ParseToInt(Provider), Is.EqualTo(-12));
            Assert.That("~12".AsSpan().ParseToInt(Provider), Is.EqualTo(-12));
            Assert.That("~12"u8.ParseToInt(Provider), Is.EqualTo(-12));
        }
    }

    [Test]
    public void ParseToInt_WithNullProvider_UsesCurrentCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("\u221212".ParseToInt(null), Is.EqualTo(-12));
            Assert.That("\u221212".AsSpan().ParseToInt(null), Is.EqualTo(-12));
            Assert.That("\u221212"u8.ParseToInt(null), Is.EqualTo(-12));
        }
    }

    [Test]
    public void ParseToInt_WithStyleAndProvider_UsesBoth()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("~1,234".ParseToInt(Style, Provider), Is.EqualTo(-1234));
            Assert.That("~1,234".AsSpan().ParseToInt(Style, Provider), Is.EqualTo(-1234));
            Assert.That("~1,234"u8.ParseToInt(Style, Provider), Is.EqualTo(-1234));
        }
    }

    [Test]
    public void ParseToInt_Char_ReadsTheDigit()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That('7'.ParseToInt(), Is.EqualTo(7));
            Assert.That('a'.ParseToInt(NumberStyles.HexNumber), Is.EqualTo(10));
            Assert.That('7'.ParseToInt(Provider), Is.EqualTo(7));
            Assert.That('a'.ParseToInt(NumberStyles.HexNumber, Provider), Is.EqualTo(10));

            Assert.That(() => 'a'.ParseToInt(), Throws.TypeOf<FormatException>());
        }
    }

    [TestCase("")]
    [TestCase("abc")]
    [TestCase("1.5")]
    [TestCase("1,234")]
    public void ParseToInt_InvalidText_ThrowsFormatException(string text)
    {
        Assert.That(() => text.ParseToInt(), Throws.TypeOf<FormatException>());
    }

    [TestCase("2147483648")]
    [TestCase("-2147483649")]
    public void ParseToInt_OutOfRange_ThrowsOverflowException(string text)
    {
        Assert.That(() => text.ParseToInt(), Throws.TypeOf<OverflowException>());
    }

    [Test]
    public void ParseToInt_Null_ThrowsArgumentNullException()
    {
        string text = null!;

        Assert.That(() => text.ParseToInt(), Throws.ArgumentNullException);
    }

    #endregion

    #region TryParse

    [Test]
    public void TryParseToInt_WithoutProvider_UsesInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("-12".TryParseToInt(out int fromString), Is.True);
            Assert.That("-12".AsSpan().TryParseToInt(out int fromChars), Is.True);
            Assert.That("-12"u8.TryParseToInt(out int fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(-12));

            Assert.That("\u221212".TryParseToInt(out _), Is.False);
            Assert.That("\u221212".AsSpan().TryParseToInt(out _), Is.False);
            Assert.That("\u221212"u8.TryParseToInt(out _), Is.False);
        }
    }

    [Test]
    public void TryParseToInt_WithStyle_UsesStyleAndInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("-1,234".TryParseToInt(Style, out int fromString), Is.True);
            Assert.That("-1,234".AsSpan().TryParseToInt(Style, out int fromChars), Is.True);
            Assert.That("-1,234"u8.TryParseToInt(Style, out int fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(-1234));
        }
    }

    [Test]
    public void TryParseToInt_WithProvider_UsesProvider()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("~12".TryParseToInt(Provider, out int fromString), Is.True);
            Assert.That("~12".AsSpan().TryParseToInt(Provider, out int fromChars), Is.True);
            Assert.That("~12"u8.TryParseToInt(Provider, out int fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(-12));
        }
    }

    [Test]
    public void TryParseToInt_WithNullProvider_UsesCurrentCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("\u221212".TryParseToInt(null, out int fromString), Is.True);
            Assert.That("\u221212".AsSpan().TryParseToInt(null, out int fromChars), Is.True);
            Assert.That("\u221212"u8.TryParseToInt(null, out int fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(-12));
        }
    }

    [Test]
    public void TryParseToInt_WithStyleAndProvider_UsesBoth()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("~1,234".TryParseToInt(Style, Provider, out int fromString), Is.True);
            Assert.That("~1,234".AsSpan().TryParseToInt(Style, Provider, out int fromChars), Is.True);
            Assert.That("~1,234"u8.TryParseToInt(Style, Provider, out int fromBytes), Is.True);

            Assert.That(new[] { fromString, fromChars, fromBytes }, Is.All.EqualTo(-1234));
        }
    }

    [Test]
    public void TryParseToInt_Char_ReadsTheDigit()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That('7'.TryParseToInt(out int digit), Is.True);
            Assert.That('7'.TryParseToInt(Provider, out int digitWithProvider), Is.True);
            Assert.That(new[] { digit, digitWithProvider }, Is.All.EqualTo(7));

            Assert.That('a'.TryParseToInt(NumberStyles.HexNumber, out int hex), Is.True);
            Assert.That('a'.TryParseToInt(NumberStyles.HexNumber, Provider, out int hexWithProvider), Is.True);
            Assert.That(new[] { hex, hexWithProvider }, Is.All.EqualTo(10));

            Assert.That('a'.TryParseToInt(out _), Is.False);
        }
    }

    [Test]
    public void TryParseToInt_NullableChar_ReadsTheDigit()
    {
        char? seven = '7';
        char? a = 'a';

        using (Assert.EnterMultipleScope())
        {
            Assert.That(seven.TryParseToInt(out int digit), Is.True);
            Assert.That(seven.TryParseToInt(Provider, out int digitWithProvider), Is.True);
            Assert.That(new[] { digit, digitWithProvider }, Is.All.EqualTo(7));

            Assert.That(a.TryParseToInt(NumberStyles.HexNumber, out int hex), Is.True);
            Assert.That(a.TryParseToInt(NumberStyles.HexNumber, Provider, out int hexWithProvider), Is.True);
            Assert.That(new[] { hex, hexWithProvider }, Is.All.EqualTo(10));
        }
    }

    [Test]
    public void TryParseToInt_NullChar_ReturnsFalseAndZero()
    {
        char? number = null;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(number.TryParseToInt(out int result1), Is.False);
            Assert.That(number.TryParseToInt(NumberStyles.Integer, out int result2), Is.False);
            Assert.That(number.TryParseToInt(Provider, out int result3), Is.False);
            Assert.That(number.TryParseToInt(NumberStyles.Integer, Provider, out int result4), Is.False);

            Assert.That(new[] { result1, result2, result3, result4 }, Is.All.Zero);
        }
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("abc")]
    [TestCase("1.5")]
    [TestCase("2147483648")]
    public void TryParseToInt_InvalidText_ReturnsFalseAndZero(string? text)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(text.TryParseToInt(out int result), Is.False);
            Assert.That(result, Is.Zero);
        }
    }

    #endregion
}
