using UltimateUtils.Extensions;

namespace UltimateUtils.UnitTests.Extensions;

public class DecimalExtensionsConversionTests
{
    // A value halfway between two integers goes to the even one.
    [TestCase(0, 0)]
    [TestCase(2.4, 2)]
    [TestCase(2.5, 2)]
    [TestCase(2.6, 3)]
    [TestCase(3.5, 4)]
    public void Conversions_RoundToNearestOrEven(decimal number, int expected)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(number.ToInt(), Is.EqualTo(expected));
            Assert.That(number.ToLong(), Is.EqualTo(expected));
            Assert.That(number.ToShort(), Is.EqualTo(expected));
            Assert.That(number.ToUInt(), Is.EqualTo(expected));
            Assert.That(number.ToULong(), Is.EqualTo(expected));
            Assert.That(number.ToUShort(), Is.EqualTo(expected));
        }
    }

    [TestCase(-2.5, -2)]
    [TestCase(-2.6, -3)]
    [TestCase(-3.5, -4)]
    public void SignedConversions_Negative_RoundToNearestOrEven(decimal number, int expected)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(number.ToInt(), Is.EqualTo(expected));
            Assert.That(number.ToLong(), Is.EqualTo(expected));
            Assert.That(number.ToShort(), Is.EqualTo(expected));
        }
    }

    [Test]
    public void Conversions_TooLarge_ThrowOverflowException()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(() => 2147483648m.ToInt(), Throws.TypeOf<OverflowException>());
            Assert.That(() => 1e19m.ToLong(), Throws.TypeOf<OverflowException>());
            Assert.That(() => 32768m.ToShort(), Throws.TypeOf<OverflowException>());
            Assert.That(() => 4294967296m.ToUInt(), Throws.TypeOf<OverflowException>());
            Assert.That(() => 1e20m.ToULong(), Throws.TypeOf<OverflowException>());
            Assert.That(() => 65536m.ToUShort(), Throws.TypeOf<OverflowException>());
        }
    }

    [Test]
    public void UnsignedConversions_Negative_ThrowOverflowException()
    {
        const decimal number = -1;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(() => number.ToUInt(), Throws.TypeOf<OverflowException>());
            Assert.That(() => number.ToULong(), Throws.TypeOf<OverflowException>());
            Assert.That(() => number.ToUShort(), Throws.TypeOf<OverflowException>());
        }
    }
}
