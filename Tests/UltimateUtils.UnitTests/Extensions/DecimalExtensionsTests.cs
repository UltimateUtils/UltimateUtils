using UltimateUtils.Extensions;

namespace UltimateUtils.UnitTests.Extensions;

public class DecimalExtensionsTests
{
    [TestCase(1.5, true, false)]
    [TestCase(-1.5, false, true)]
    [TestCase(0, false, false)]
    public void IsPositive_IsNegative(decimal number, bool isPositive, bool isNegative)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(number.IsPositive(), Is.EqualTo(isPositive));
            Assert.That(number.IsNegative(), Is.EqualTo(isNegative));
        }
    }

    [Test]
    public void IsPositive_IsNegative_NegativeZero_ReturnFalse()
    {
        decimal negativeZero = decimal.Negate(0m);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(negativeZero.IsPositive(), Is.False);
            Assert.That(negativeZero.IsNegative(), Is.False);
        }
    }

    [TestCase(2, ExpectedResult = true)]
    [TestCase(-3, ExpectedResult = true)]
    [TestCase(0, ExpectedResult = true)]
    [TestCase(2.5, ExpectedResult = false)]
    public bool IsInteger(decimal number)
    {
        return number.IsInteger();
    }

    [TestCase(2, true, false)]
    [TestCase(0, true, false)]
    [TestCase(-4, true, false)]
    [TestCase(3, false, true)]
    [TestCase(-3, false, true)]
    [TestCase(2.5, false, false)]
    public void IsEvenInteger_IsOddInteger(decimal number, bool isEven, bool isOdd)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(number.IsEvenInteger(), Is.EqualTo(isEven));
            Assert.That(number.IsOddInteger(), Is.EqualTo(isOdd));
        }
    }

    [TestCase(1.5, 1.5, 2, 1)]
    [TestCase(-1.5, 1.5, -1, -2)]
    [TestCase(2, 2, 2, 2)]
    public void Abs_Ceiling_Floor(decimal number, decimal abs, decimal ceiling, decimal floor)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(number.Abs(), Is.EqualTo(abs));
            Assert.That(number.Ceiling(), Is.EqualTo(ceiling));
            Assert.That(number.Floor(), Is.EqualTo(floor));
        }
    }
}
