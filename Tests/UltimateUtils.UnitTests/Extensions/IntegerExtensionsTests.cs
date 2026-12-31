using UltimateUtils.Extensions;

namespace UltimateUtils.UnitTests.Extensions;

public class IntegerExtensionsTests
{
    [TestCase(0, true)]
    [TestCase(2, true)]
    [TestCase(-2, true)]
    [TestCase(int.MinValue, true)]
    [TestCase(1, false)]
    [TestCase(-1, false)]
    [TestCase(int.MaxValue, false)]
    public void IsEven_IsOdd(int number, bool isEven)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(number.IsEven(), Is.EqualTo(isEven));
            Assert.That(number.IsOdd(), Is.EqualTo(!isEven));
        }
    }

    [TestCase(1, ExpectedResult = true)]
    [TestCase(2, ExpectedResult = true)]
    [TestCase(1 << 30, ExpectedResult = true)]
    [TestCase(0, ExpectedResult = false)]
    [TestCase(6, ExpectedResult = false)]
    [TestCase(-2, ExpectedResult = false)]
    [TestCase(int.MinValue, ExpectedResult = false)]
    public bool IsPowerOfTwo(int number)
    {
        return number.IsPowerOfTwo();
    }

    [TestCase(1, true, false, false)]
    [TestCase(0, false, true, false)]
    [TestCase(-1, false, false, true)]
    public void IsPositive_IsZero_IsNegative(int number, bool isPositive, bool isZero, bool isNegative)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(number.IsPositive(), Is.EqualTo(isPositive));
            Assert.That(number.IsZero(), Is.EqualTo(isZero));
            Assert.That(number.IsNegative(), Is.EqualTo(isNegative));
        }
    }

    [Test]
    public void IsPrime_UpTo100_FindsExactlyThePrimes()
    {
        int[] expected =
            [2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89, 97];

        Assert.That(Enumerable.Range(-10, 111).Where(number => number.IsPrime()), Is.EqualTo(expected));
    }

    [TestCase(int.MaxValue, ExpectedResult = true)]
    [TestCase(46337 * 46337, ExpectedResult = false)] // The largest square of a prime that fits in int.
    [TestCase(int.MaxValue - 2, ExpectedResult = false)]
    [TestCase(int.MinValue, ExpectedResult = false)]
    public bool IsPrime_NearTheLimits(int number)
    {
        return number.IsPrime();
    }

    [TestCase(0, "0", "0", "0")]
    [TestCase(10, "1010", "12", "a")]
    [TestCase(255, "11111111", "377", "ff")]
    [TestCase(-1, "11111111111111111111111111111111", "37777777777", "ffffffff")]
    public void ToBinaryString_ToOctalString_ToHexString(int number, string binary, string octal, string hex)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(number.ToBinaryString(), Is.EqualTo(binary));
            Assert.That(number.ToOctalString(), Is.EqualTo(octal));
            Assert.That(number.ToHexString(), Is.EqualTo(hex));
        }
    }

    [TestCase(0, 1, 3, false, false)]
    [TestCase(1, 1, 3, false, true)]
    [TestCase(2, 1, 3, true, true)]
    [TestCase(3, 1, 3, false, true)]
    [TestCase(4, 1, 3, false, false)]
    [TestCase(2, 3, 1, false, false)] // left > right
    public void IsInRangeExclusively_IsInRangeInclusively(
        int number,
        int left,
        int right,
        bool exclusively,
        bool inclusively)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(number.IsInRangeExclusively(left, right), Is.EqualTo(exclusively));
            Assert.That(number.IsInRangeInclusively(left, right), Is.EqualTo(inclusively));
        }
    }
}
