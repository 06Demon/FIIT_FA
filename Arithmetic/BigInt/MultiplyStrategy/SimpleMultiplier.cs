using Arithmetic.BigInt.Interfaces;

namespace Arithmetic.BigInt.MultiplyStrategy;

internal class SimpleMultiplier : IMultiplier
{
    private const int HalfBits = sizeof(uint) * 4;
    private const uint HalfMask = (1u << HalfBits) - 1;
    public BetterBigInteger Multiply(BetterBigInteger a, BetterBigInteger b)
    {
        var a_digits = a.GetDigits();
        var b_digits = b.GetDigits();

        if (a_digits.Length == 1 && a_digits[0] == 0) return new BetterBigInteger(new uint[] { 0 });
        if (b_digits.Length == 1 && b_digits[0] == 0) return new BetterBigInteger(new uint[] { 0 });

        uint[] res = new uint[a_digits.Length + b_digits.Length];

        for (int i = 0; i < a_digits.Length; i++)
        {
            uint accumulator = 0;
            uint a_i = a_digits[i];

            uint aRight = a_i & HalfMask;
            uint aLeft  = a_i >> HalfBits;

            for (int j = 0; j < b_digits.Length; j++)
            {
                uint b_j = b_digits[j];
                uint bRight = b_j & HalfMask;
                uint bLeft  = b_j >> HalfBits;

                uint p0 = aRight * bRight;
                uint p1 = aRight * bLeft;
                uint p2 = aLeft  * bRight;
                uint p3 = aLeft  * bLeft;

                uint resRight = res[i + j] & HalfMask;
                uint resLeft  = res[i + j] >> HalfBits;
                uint accumulatorRight = accumulator & HalfMask;
                uint accumulatorLeft  = accumulator >> HalfBits;

                uint lowSum = (p0 & HalfMask) + resRight + accumulatorRight;
                uint lowCarry = lowSum >> HalfBits;

                uint midSum = (p0 >> HalfBits) + (p1 & HalfMask) + (p2 & HalfMask)
                            + resLeft + accumulatorLeft + lowCarry;
                uint midCarry = midSum >> HalfBits;

                uint highSum = p3 + (p1 >> HalfBits) + (p2 >> HalfBits) + midCarry;

                res[i + j] = (midSum << HalfBits) | (lowSum & HalfMask);

                accumulator = highSum;
            }

            if (accumulator > 0)
            {
                res[i + b_digits.Length] += accumulator;
            }
        }

        return new BetterBigInteger(res, a.IsNegative != b.IsNegative);
    }
}