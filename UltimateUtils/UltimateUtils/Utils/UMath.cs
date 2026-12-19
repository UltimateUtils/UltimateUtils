namespace UltimateUtils.Utils;

public static class UMath
{
    public static int GetGcd(int a, int b)
    {
        return _GetGcd(a, b);
    }

    public static int Gcd(int a, int b)
    {
        return _GetGcd(a, b);
    }

    public static long GetGcd(long a, long b)
    {
        return _GetGcd(a, b);
    }

    public static long Gcd(long a, long b)
    {
        return _GetGcd(a, b);
    }

    public static int GetLcm(int a, int b)
    {
        return _GetLcm(a, b);
    }

    public static int Lcm(int a, int b)
    {
        return _GetLcm(a, b);
    }

    public static long GetLcm(long a, long b)
    {
        return _GetLcm(a, b);
    }

    public static long Lcm(long a, long b)
    {
        return _GetLcm(a, b);
    }

    // Exact integer exponentiation by squaring. Going through Math.Pow lost precision above 2^53
    // and turned an overflow into a platform-dependent value; this throws OverflowException instead.
    public static long Pow(int n, int power)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(power);

        long result = 1;
        long factor = n;

        while (power != 0)
        {
            if ((power & 1) != 0)
                result = checked(result * factor);

            power >>= 1;

            // Square only while bits remain: a square left unused could overflow
            // even though the result fits.
            if (power != 0)
                factor = checked(factor * factor);
        }

        return result;
    }

    public static Dictionary<int, int> GetPrimeFactorization(int number)
    {
        return _GetPrimeFactorization(number);
    }

    public static Dictionary<int, int> PrimeFactorization(int number)
    {
        return _GetPrimeFactorization(number);
    }

    public static Dictionary<long, int> GetPrimeFactorization(long number)
    {
        return _GetPrimeFactorization(number);
    }

    public static Dictionary<long, int> PrimeFactorization(long number)
    {
        return _GetPrimeFactorization(number);
    }

    #region private

    // The GCD is always non-negative, whatever the signs of the arguments.
    // Euclid runs on the unsigned magnitudes: |int.MinValue| does not fit in int, and a signed
    // `int.MinValue % -1` throws. The only GCD that does not fit, 2^31 (e.g. Gcd(int.MinValue, 0)),
    // throws OverflowException.
    private static int _GetGcd(int a, int b)
    {
        uint x = _UnsignedAbs(a);
        uint y = _UnsignedAbs(b);

        while (y != 0)
        {
            uint temp = x;
            x = y;
            y = temp % y;
        }

        return checked((int)x);
    }

    private static long _GetGcd(long a, long b)
    {
        ulong x = _UnsignedAbs(a);
        ulong y = _UnsignedAbs(b);

        while (y != 0)
        {
            ulong temp = x;
            x = y;
            y = temp % y;
        }

        return checked((long)x);
    }

    private static uint _UnsignedAbs(int value)
    {
        return value < 0 ? unchecked(0u - (uint)value) : (uint)value;
    }

    private static ulong _UnsignedAbs(long value)
    {
        return value < 0 ? unchecked(0ul - (ulong)value) : (ulong)value;
    }

    // The LCM is always non-negative, and 0 when either argument is 0.
    // Divide before multiplying so the intermediate `a * b` cannot overflow when the LCM itself fits,
    // and use `checked` so an LCM that does not fit throws OverflowException instead of wrapping.
    private static int _GetLcm(int a, int b)
    {
        if (a == 0 || b == 0)
            return 0;

        return checked(Math.Abs(a / _GetGcd(a, b)) * Math.Abs(b));
    }

    private static long _GetLcm(long a, long b)
    {
        if (a == 0 || b == 0)
            return 0;

        return checked(Math.Abs(a / _GetGcd(a, b)) * Math.Abs(b));
    }

    private static Dictionary<int, int> _GetPrimeFactorization(int number)
    {
        if (number <= 0)
            throw new ArgumentException("Should be positive.", nameof(number));

        var primeFactorization = new Dictionary<int, int>();

        // Trial division only up to sqrt(number): `factor <= number / factor` cannot overflow,
        // unlike `factor * factor <= number` or iterating `factor` all the way up to `number`.
        // After 2, only odd candidates are tried.
        {
            const int factor = 2;
            int count = 0;

            while (number % factor == 0)
            {
                number /= factor;
                ++count;
            }

            if (count != 0)
                primeFactorization[factor] = count;
        }

        for (int factor = 3; factor <= number / factor; factor += 2)
        {
            int count = 0;

            while (number % factor == 0)
            {
                number /= factor;
                ++count;
            }

            if (count != 0)
                primeFactorization[factor] = count;
        }

        // Whatever remains above 1 is a prime factor larger than sqrt of the original number.
        if (number > 1)
            primeFactorization[number] = 1;

        return primeFactorization;
    }

    private static Dictionary<long, int> _GetPrimeFactorization(long number)
    {
        if (number <= 0)
            throw new ArgumentException("Should be positive.", nameof(number));

        var primeFactorization = new Dictionary<long, int>();

        // `factor` must be long: for a long input it can exceed int.MaxValue, which used to overflow.
        {
            const long factor = 2;
            int count = 0;

            while (number % factor == 0)
            {
                number /= factor;
                ++count;
            }

            if (count != 0)
                primeFactorization[factor] = count;
        }

        for (long factor = 3; factor <= number / factor; factor += 2)
        {
            int count = 0;

            while (number % factor == 0)
            {
                number /= factor;
                ++count;
            }

            if (count != 0)
                primeFactorization[factor] = count;
        }

        if (number > 1)
            primeFactorization[number] = 1;

        return primeFactorization;
    }

    #endregion
}
