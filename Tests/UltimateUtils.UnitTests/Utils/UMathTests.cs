using UltimateUtils.Utils;

namespace UltimateUtils.UnitTests.Utils;

public class UMathTests
{
    #region Gcd

    [TestCase(12, 18, 6)]
    [TestCase(18, 12, 6)]
    [TestCase(7, 13, 1)]
    [TestCase(-12, 18, 6)]
    [TestCase(-12, -18, 6)]
    [TestCase(0, 5, 5)]
    [TestCase(5, 0, 5)]
    [TestCase(0, 0, 0)]
    [TestCase(int.MinValue, -1, 1)]
    [TestCase(int.MinValue, 6, 2)]
    public void Gcd(int a, int b, int expected)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(UMath.Gcd(a, b), Is.EqualTo(expected));
            Assert.That(UMath.GetGcd(a, b), Is.EqualTo(expected));
            Assert.That(UMath.Gcd((long)a, b), Is.EqualTo(expected));
            Assert.That(UMath.GetGcd((long)a, b), Is.EqualTo(expected));
        }
    }

    [TestCase(6_000_000_000, 4_000_000_000, 2_000_000_000)]
    [TestCase(long.MinValue, -1, 1)]
    public void Gcd_Long(long a, long b, long expected)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(UMath.Gcd(a, b), Is.EqualTo(expected));
            Assert.That(UMath.GetGcd(a, b), Is.EqualTo(expected));
        }
    }

    [Test]
    public void Gcd_ResultDoesNotFit_ThrowsOverflowException()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(() => UMath.Gcd(int.MinValue, 0), Throws.TypeOf<OverflowException>());
            Assert.That(() => UMath.Gcd(long.MinValue, 0), Throws.TypeOf<OverflowException>());
        }
    }

    #endregion

    #region Lcm

    [TestCase(4, 6, 12)]
    [TestCase(-4, 6, 12)]
    [TestCase(-4, -6, 12)]
    [TestCase(0, 5, 0)]
    [TestCase(5, 0, 0)]
    [TestCase(int.MaxValue, int.MaxValue, int.MaxValue)] // a * b overflows, but the LCM fits.
    public void Lcm(int a, int b, int expected)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(UMath.Lcm(a, b), Is.EqualTo(expected));
            Assert.That(UMath.GetLcm(a, b), Is.EqualTo(expected));
            Assert.That(UMath.Lcm((long)a, b), Is.EqualTo(expected));
            Assert.That(UMath.GetLcm((long)a, b), Is.EqualTo(expected));
        }
    }

    [Test]
    public void Lcm_ResultDoesNotFit_ThrowsOverflowException()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(() => UMath.Lcm(int.MaxValue, 2), Throws.TypeOf<OverflowException>());
            Assert.That(() => UMath.Lcm(int.MinValue, 1), Throws.TypeOf<OverflowException>());
            Assert.That(() => UMath.Lcm(long.MaxValue, 2), Throws.TypeOf<OverflowException>());
            Assert.That(UMath.Lcm((long)int.MaxValue, 2), Is.EqualTo(4294967294));
        }
    }

    #endregion

    #region Pow

    [TestCase(2, 10, 1024)]
    [TestCase(5, 0, 1)]
    [TestCase(0, 0, 1)]
    [TestCase(0, 5, 0)]
    [TestCase(-3, 3, -27)]
    [TestCase(-3, 4, 81)]
    [TestCase(-1, int.MaxValue, -1)]
    [TestCase(3, 39, 4052555153018976267)] // Not exact as a double.
    [TestCase(2, 62, 4611686018427387904)]
    [TestCase(-2, 63, long.MinValue)]
    public void Pow(int n, int power, long expected)
    {
        Assert.That(UMath.Pow(n, power), Is.EqualTo(expected));
    }

    [TestCase(2, 63)]
    [TestCase(3, 40)]
    [TestCase(-2, 64)]
    public void Pow_ResultDoesNotFit_ThrowsOverflowException(int n, int power)
    {
        Assert.That(() => UMath.Pow(n, power), Throws.TypeOf<OverflowException>());
    }

    [Test]
    public void Pow_NegativePower_ThrowsArgumentOutOfRangeException()
    {
        Assert.That(() => UMath.Pow(2, -1), Throws.InstanceOf<ArgumentOutOfRangeException>());
    }

    #endregion

    #region PrimeFactorization

    [TestCase(1, new int[0], new int[0])]
    [TestCase(2, new[] { 2 }, new[] { 1 })]
    [TestCase(49, new[] { 7 }, new[] { 2 })]
    [TestCase(360, new[] { 2, 3, 5 }, new[] { 3, 2, 1 })]
    [TestCase(1 << 30, new[] { 2 }, new[] { 30 })]
    [TestCase(int.MaxValue, new[] { int.MaxValue }, new[] { 1 })]
    public void PrimeFactorization(int number, int[] primes, int[] exponents)
    {
        Dictionary<int, int> expected =
            primes.Zip(exponents).ToDictionary(pair => pair.First, pair => pair.Second);
        Dictionary<long, int> expectedLong =
            expected.ToDictionary(pair => (long)pair.Key, pair => pair.Value);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(UMath.PrimeFactorization(number), Is.EquivalentTo(expected));
            Assert.That(UMath.GetPrimeFactorization(number), Is.EquivalentTo(expected));
            Assert.That(UMath.PrimeFactorization((long)number), Is.EquivalentTo(expectedLong));
            Assert.That(UMath.GetPrimeFactorization((long)number), Is.EquivalentTo(expectedLong));
        }
    }

    [Test]
    public void PrimeFactorization_PrimeFactorLargerThanInt()
    {
        // 2147483659 is the smallest prime above int.MaxValue.
        Assert.That(
            UMath.PrimeFactorization(4 * 2147483659L),
            Is.EquivalentTo(new Dictionary<long, int> { [2] = 2, [2147483659] = 1 }));
    }

    [TestCase(0)]
    [TestCase(-6)]
    public void PrimeFactorization_NotPositive_ThrowsArgumentException(int number)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(() => UMath.PrimeFactorization(number), Throws.ArgumentException);
            Assert.That(() => UMath.PrimeFactorization((long)number), Throws.ArgumentException);
        }
    }

    #endregion
}
