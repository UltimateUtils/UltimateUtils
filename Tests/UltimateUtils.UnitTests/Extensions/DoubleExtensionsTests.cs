using UltimateUtils.Extensions;

namespace UltimateUtils.UnitTests.Extensions;

public class DoubleExtensionsTests
{
    [TestCase(1.5, true, false)]
    [TestCase(-1.5, false, true)]
    [TestCase(0, false, false)]
    [TestCase(-0.0d, false, false)]
    [TestCase(double.NaN, false, false)]
    [TestCase(double.PositiveInfinity, true, false)]
    [TestCase(double.NegativeInfinity, false, true)]
    public void IsPositive_IsNegative(double number, bool isPositive, bool isNegative)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(number.IsPositive(), Is.EqualTo(isPositive));
            Assert.That(number.IsNegative(), Is.EqualTo(isNegative));
        }
    }

    [TestCase(2, ExpectedResult = true)]
    [TestCase(-3, ExpectedResult = true)]
    [TestCase(0, ExpectedResult = true)]
    [TestCase(2.5, ExpectedResult = false)]
    public bool IsInteger(double number)
    {
        return number.IsInteger();
    }

    [TestCase(2, true, false)]
    [TestCase(0, true, false)]
    [TestCase(-4, true, false)]
    [TestCase(3, false, true)]
    [TestCase(-3, false, true)]
    [TestCase(2.5, false, false)]
    public void IsEvenInteger_IsOddInteger(double number, bool isEven, bool isOdd)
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
    public void Abs_Ceiling_Floor(double number, double abs, double ceiling, double floor)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(number.Abs(), Is.EqualTo(abs));
            Assert.That(number.Ceiling(), Is.EqualTo(ceiling));
            Assert.That(number.Floor(), Is.EqualTo(floor));
        }
    }

    [Test]
    public void IsFinite_IsInfinity_IsNaN()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(1.5d.IsFinite(), Is.True);
            Assert.That(double.NaN.IsFinite(), Is.False);
            Assert.That(double.PositiveInfinity.IsFinite(), Is.False);
            Assert.That(double.NegativeInfinity.IsFinite(), Is.False);

            Assert.That(1.5d.IsInfinity(), Is.False);
            Assert.That(double.NaN.IsInfinity(), Is.False);
            Assert.That(double.PositiveInfinity.IsInfinity(), Is.True);
            Assert.That(double.NegativeInfinity.IsInfinity(), Is.True);

            Assert.That(1.5d.IsNaN(), Is.False);
            Assert.That(double.NaN.IsNaN(), Is.True);
            Assert.That(double.PositiveInfinity.IsNaN(), Is.False);
        }
    }

    [Test]
    public void IsPositiveInfinity_IsNegativeInfinity()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(double.PositiveInfinity.IsPositiveInfinity(), Is.True);
            Assert.That(double.NegativeInfinity.IsPositiveInfinity(), Is.False);
            Assert.That(1.5d.IsPositiveInfinity(), Is.False);

            Assert.That(double.NegativeInfinity.IsNegativeInfinity(), Is.True);
            Assert.That(double.PositiveInfinity.IsNegativeInfinity(), Is.False);
            Assert.That(1.5d.IsNegativeInfinity(), Is.False);
        }
    }

    [TestCase(1, ExpectedResult = true)]
    [TestCase(1024, ExpectedResult = true)]
    [TestCase(0.5, ExpectedResult = true)]
    [TestCase(3, ExpectedResult = false)]
    [TestCase(0, ExpectedResult = false)]
    [TestCase(-2, ExpectedResult = false)]
    [TestCase(double.NaN, ExpectedResult = false)]
    [TestCase(double.PositiveInfinity, ExpectedResult = false)]
    public bool IsPowerOfTwo(double number)
    {
        return number.IsPowerOfTwo();
    }

    [Test]
    public void IsInteger_NotFinite_ReturnsFalse()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(double.NaN.IsInteger(), Is.False);
            Assert.That(double.PositiveInfinity.IsInteger(), Is.False);
        }
    }

    [TestCase(2, 10, 1024)]
    [TestCase(2, -1, 0.5)]
    [TestCase(9, 0.5, 3)]
    [TestCase(-8, 0.5, double.NaN)]
    public void Pow(double number, double power, double expected)
    {
        Assert.That(number.Pow(power), Is.EqualTo(expected).Within(1e-5d));
    }

    [TestCase(8, 3, 2)]
    [TestCase(-8, 3, -2)]
    [TestCase(16, 4, 2)]
    [TestCase(-8, 2, double.NaN)]
    public void RootN(double number, int n, double expected)
    {
        Assert.That(number.RootN(n), Is.EqualTo(expected).Within(1e-5d));
    }

    [TestCase(9, 3)]
    [TestCase(0, 0)]
    [TestCase(-1, double.NaN)]
    public void Sqrt(double number, double expected)
    {
        Assert.That(number.Sqrt(), Is.EqualTo(expected).Within(1e-5d));
    }
}
