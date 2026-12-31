using UltimateUtils.Extensions;

namespace UltimateUtils.UnitTests.Extensions;

public class FloatExtensionsTests
{
    [TestCase(1.5f, true, false)]
    [TestCase(-1.5f, false, true)]
    [TestCase(0, false, false)]
    [TestCase(-0.0f, false, false)]
    [TestCase(float.NaN, false, false)]
    [TestCase(float.PositiveInfinity, true, false)]
    [TestCase(float.NegativeInfinity, false, true)]
    public void IsPositive_IsNegative(float number, bool isPositive, bool isNegative)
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
    [TestCase(2.5f, ExpectedResult = false)]
    public bool IsInteger(float number)
    {
        return number.IsInteger();
    }

    [TestCase(2, true, false)]
    [TestCase(0, true, false)]
    [TestCase(-4, true, false)]
    [TestCase(3, false, true)]
    [TestCase(-3, false, true)]
    [TestCase(2.5f, false, false)]
    public void IsEvenInteger_IsOddInteger(float number, bool isEven, bool isOdd)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(number.IsEvenInteger(), Is.EqualTo(isEven));
            Assert.That(number.IsOddInteger(), Is.EqualTo(isOdd));
        }
    }

    [TestCase(1.5f, 1.5f, 2, 1)]
    [TestCase(-1.5f, 1.5f, -1, -2)]
    [TestCase(2, 2, 2, 2)]
    public void Abs_Ceiling_Floor(float number, float abs, float ceiling, float floor)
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
            Assert.That(1.5f.IsFinite(), Is.True);
            Assert.That(float.NaN.IsFinite(), Is.False);
            Assert.That(float.PositiveInfinity.IsFinite(), Is.False);
            Assert.That(float.NegativeInfinity.IsFinite(), Is.False);

            Assert.That(1.5f.IsInfinity(), Is.False);
            Assert.That(float.NaN.IsInfinity(), Is.False);
            Assert.That(float.PositiveInfinity.IsInfinity(), Is.True);
            Assert.That(float.NegativeInfinity.IsInfinity(), Is.True);

            Assert.That(1.5f.IsNaN(), Is.False);
            Assert.That(float.NaN.IsNaN(), Is.True);
            Assert.That(float.PositiveInfinity.IsNaN(), Is.False);
        }
    }

    [Test]
    public void IsPositiveInfinity_IsNegativeInfinity()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(float.PositiveInfinity.IsPositiveInfinity(), Is.True);
            Assert.That(float.NegativeInfinity.IsPositiveInfinity(), Is.False);
            Assert.That(1.5f.IsPositiveInfinity(), Is.False);

            Assert.That(float.NegativeInfinity.IsNegativeInfinity(), Is.True);
            Assert.That(float.PositiveInfinity.IsNegativeInfinity(), Is.False);
            Assert.That(1.5f.IsNegativeInfinity(), Is.False);
        }
    }

    [TestCase(1, ExpectedResult = true)]
    [TestCase(1024, ExpectedResult = true)]
    [TestCase(0.5f, ExpectedResult = true)]
    [TestCase(3, ExpectedResult = false)]
    [TestCase(0, ExpectedResult = false)]
    [TestCase(-2, ExpectedResult = false)]
    [TestCase(float.NaN, ExpectedResult = false)]
    [TestCase(float.PositiveInfinity, ExpectedResult = false)]
    public bool IsPowerOfTwo(float number)
    {
        return number.IsPowerOfTwo();
    }

    [Test]
    public void IsInteger_NotFinite_ReturnsFalse()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(float.NaN.IsInteger(), Is.False);
            Assert.That(float.PositiveInfinity.IsInteger(), Is.False);
        }
    }

    [TestCase(2, 10, 1024)]
    [TestCase(2, -1, 0.5f)]
    [TestCase(9, 0.5f, 3)]
    [TestCase(-8, 0.5f, float.NaN)]
    public void Pow(float number, float power, float expected)
    {
        Assert.That(number.Pow(power), Is.EqualTo(expected).Within(1e-5f));
    }

    [TestCase(8, 3, 2)]
    [TestCase(-8, 3, -2)]
    [TestCase(16, 4, 2)]
    [TestCase(-8, 2, float.NaN)]
    public void RootN(float number, int n, float expected)
    {
        Assert.That(number.RootN(n), Is.EqualTo(expected).Within(1e-5f));
    }

    [TestCase(9, 3)]
    [TestCase(0, 0)]
    [TestCase(-1, float.NaN)]
    public void Sqrt(float number, float expected)
    {
        Assert.That(number.Sqrt(), Is.EqualTo(expected).Within(1e-5f));
    }
}
