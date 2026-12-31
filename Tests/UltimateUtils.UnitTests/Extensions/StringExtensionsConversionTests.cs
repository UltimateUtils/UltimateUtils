using System.Globalization;
using UltimateUtils.Extensions;

namespace UltimateUtils.UnitTests.Extensions;

// The provider writes the plus sign as "#", and the current culture as "@". The invariant culture reads neither,
// so a test fails if the wrong culture is used. Unlike the minus sign, this works for the unsigned types, too.
public class StringExtensionsConversionTests
{
    private static readonly NumberFormatInfo Provider = new() { PositiveSign = "#" };

    private CultureInfo _originalCulture;

    [SetUp]
    public void SetUp()
    {
        _originalCulture = CultureInfo.CurrentCulture;

        var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        culture.NumberFormat.PositiveSign = "@";
        CultureInfo.CurrentCulture = culture;
    }

    [TearDown]
    public void TearDown()
    {
        CultureInfo.CurrentCulture = _originalCulture;
    }

    [Test]
    public void Conversions_WithoutProvider_UseInvariantCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("+12".ToInt(), Is.EqualTo(12));
            Assert.That("+12".ToLong(), Is.EqualTo(12L));
            Assert.That("+12".ToShort(), Is.EqualTo((short)12));
            Assert.That("+12".ToUInt(), Is.EqualTo(12U));
            Assert.That("+12".ToULong(), Is.EqualTo(12UL));
            Assert.That("+12".ToUShort(), Is.EqualTo((ushort)12));
        }
    }

    [Test]
    public void Conversions_WithProvider_UseProvider()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("#12".ToInt(Provider), Is.EqualTo(12));
            Assert.That("#12".ToLong(Provider), Is.EqualTo(12L));
            Assert.That("#12".ToShort(Provider), Is.EqualTo((short)12));
            Assert.That("#12".ToUInt(Provider), Is.EqualTo(12U));
            Assert.That("#12".ToULong(Provider), Is.EqualTo(12UL));
            Assert.That("#12".ToUShort(Provider), Is.EqualTo((ushort)12));
        }
    }

    [Test]
    public void Conversions_WithNullProvider_UseCurrentCulture()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That("@12".ToInt(null), Is.EqualTo(12));
            Assert.That("@12".ToLong(null), Is.EqualTo(12L));
            Assert.That("@12".ToShort(null), Is.EqualTo((short)12));
            Assert.That("@12".ToUInt(null), Is.EqualTo(12U));
            Assert.That("@12".ToULong(null), Is.EqualTo(12UL));
            Assert.That("@12".ToUShort(null), Is.EqualTo((ushort)12));
        }
    }

    [Test]
    public void Conversions_Null_ReturnZero()
    {
        string? text = null;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(text.ToInt(), Is.Zero);
            Assert.That(text.ToLong(), Is.Zero);
            Assert.That(text.ToShort(), Is.Zero);
            Assert.That(text.ToUInt(), Is.Zero);
            Assert.That(text.ToULong(), Is.Zero);
            Assert.That(text.ToUShort(), Is.Zero);

            Assert.That(text.ToInt(Provider), Is.Zero);
            Assert.That(text.ToLong(Provider), Is.Zero);
            Assert.That(text.ToShort(Provider), Is.Zero);
            Assert.That(text.ToUInt(Provider), Is.Zero);
            Assert.That(text.ToULong(Provider), Is.Zero);
            Assert.That(text.ToUShort(Provider), Is.Zero);
        }
    }

    [TestCase("")]
    [TestCase("abc")]
    [TestCase("1.5")]
    [TestCase("@12")]
    public void Conversions_InvalidText_ThrowFormatException(string text)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(() => text.ToInt(), Throws.TypeOf<FormatException>());
            Assert.That(() => text.ToLong(), Throws.TypeOf<FormatException>());
            Assert.That(() => text.ToShort(), Throws.TypeOf<FormatException>());
            Assert.That(() => text.ToUInt(), Throws.TypeOf<FormatException>());
            Assert.That(() => text.ToULong(), Throws.TypeOf<FormatException>());
            Assert.That(() => text.ToUShort(), Throws.TypeOf<FormatException>());
        }
    }

    [Test]
    public void Conversions_OutOfRange_ThrowOverflowException()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(() => "2147483648".ToInt(), Throws.TypeOf<OverflowException>());
            Assert.That(() => "9223372036854775808".ToLong(), Throws.TypeOf<OverflowException>());
            Assert.That(() => "32768".ToShort(), Throws.TypeOf<OverflowException>());
            Assert.That(() => "-1".ToUInt(), Throws.TypeOf<OverflowException>());
            Assert.That(() => "-1".ToULong(), Throws.TypeOf<OverflowException>());
            Assert.That(() => "-1".ToUShort(), Throws.TypeOf<OverflowException>());
        }
    }
}
