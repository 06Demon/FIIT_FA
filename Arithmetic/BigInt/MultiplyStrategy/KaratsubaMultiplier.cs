using System;
using Arithmetic.BigInt.Interfaces;

namespace Arithmetic.BigInt.MultiplyStrategy;

internal class KaratsubaMultiplier : IMultiplier
{
    private const int HalfBits = sizeof(uint) * 4;
    private const uint HalfMask = (1u << HalfBits) - 1;
    private const int Threshold = 32;

    public BetterBigInteger Multiply(BetterBigInteger a, BetterBigInteger b)
    {
        var res = Multiply(a.GetDigits(), b.GetDigits());
        return new BetterBigInteger(res, a.IsNegative != b.IsNegative);
    }

    private uint[] Multiply(ReadOnlySpan<uint> a, ReadOnlySpan<uint> b)
    {
        if (a.Length == 0 || b.Length == 0)
            return new uint[] { 0 };

        if (a.Length <= Threshold || b.Length <= Threshold)
        {
            return SimpleMultiply(a, b);
        }

        int m = Math.Max(a.Length, b.Length) / 2;

        ReadOnlySpan<uint> low1 = a.Slice(0, Math.Min(m, a.Length));
        ReadOnlySpan<uint> high1 = m < a.Length ? a.Slice(m) : ReadOnlySpan<uint>.Empty;

        ReadOnlySpan<uint> low2 = b.Slice(0, Math.Min(m, b.Length));
        ReadOnlySpan<uint> high2 = m < b.Length ? b.Slice(m) : ReadOnlySpan<uint>.Empty;

        uint[] z0 = Multiply(low1, low2);
        uint[] z2 = Multiply(high1, high2);

        uint[] sumA = Add(low1, high1);
        uint[] sumB = Add(low2, high2);
        uint[] z1 = Multiply(sumA, sumB);

        uint[] subZ1 = Subtract(Subtract(z1, z0), z2);

        return Combine(z0, subZ1, z2, m);
    }

    private uint[] SimpleMultiply(ReadOnlySpan<uint> a, ReadOnlySpan<uint> b)
    {
        if (a.Length == 0 || b.Length == 0)
            return new uint[] { 0 };

        uint[] res = new uint[a.Length + b.Length];

        for (int i = 0; i < a.Length; i++)
        {
            uint carry = 0;
            uint ai = a[i];

            uint aL = ai & HalfMask;
            uint aH = ai >> HalfBits;

            for (int j = 0; j < b.Length; j++)
            {
                uint bj = b[j];
                uint bL = bj & HalfMask;
                uint bH = bj >> HalfBits;

                uint p0 = aL * bL;
                uint p1 = aL * bH;
                uint p2 = aH * bL;
                uint p3 = aH * bH;

                uint resL = res[i + j] & HalfMask;
                uint resH = res[i + j] >> HalfBits;
                uint carryL = carry & HalfMask;
                uint carryH = carry >> HalfBits;

                uint lowSum = (p0 & HalfMask) + resL + carryL;
                uint lowCarry = lowSum >> HalfBits;

                uint midSum = (p0 >> HalfBits) + (p1 & HalfMask) + (p2 & HalfMask) + resH + carryH + lowCarry;
                uint midCarry = midSum >> HalfBits;

                uint highSum = p3 + (p1 >> HalfBits) + (p2 >> HalfBits) + midCarry;

                res[i + j] = (midSum << HalfBits) | (lowSum & HalfMask);
                carry = highSum;
            }

            int index = i + b.Length;
            while (carry > 0 && index < res.Length)
            {
                uint sum = res[index] + carry;
                res[index] = sum;
                carry = sum < res[index] ? 1u : 0u;
                index++;
            }
            if (carry > 0)
            {
                Array.Resize(ref res, index + 1);
                res[index] = carry;
            }
        }
        return res;
    }

    private uint[] Add(ReadOnlySpan<uint> a, ReadOnlySpan<uint> b)
    {
        int maxLen = Math.Max(a.Length, b.Length);
        uint[] res = new uint[maxLen + 1];
        uint carry = 0;
        for (int i = 0; i < maxLen || carry > 0; i++)
        {
            uint aDigit = (i < a.Length) ? a[i] : 0;
            uint bDigit = (i < b.Length) ? b[i] : 0;

            uint aLow = aDigit & HalfMask;
            uint aHigh = aDigit >> HalfBits;

            uint bLow = bDigit & HalfMask;
            uint bHigh = bDigit >> HalfBits;

            uint sumLow = aLow + bLow + carry;
            uint sumHigh = aHigh + bHigh + (sumLow >> HalfBits);

            res[i] = (sumHigh << HalfBits) | (sumLow & HalfMask);
            carry = sumHigh >> HalfBits;
        }
        return res;
    }

    private uint[] Subtract(ReadOnlySpan<uint> a, ReadOnlySpan<uint> b)
    {
        uint[] res = new uint[a.Length];
        long borrow = 0;
        for (int i = 0; i < a.Length; i++)
        {
            long aDigit = a[i];
            long bDigit = (i < b.Length) ? b[i] : 0;

            long diff = aDigit - bDigit - borrow;
            if (diff < 0)
            {
                diff += 0x100000000L;
                borrow = 1;
            }
            else
            {
                borrow = 0;
            }
            res[i] = (uint)diff;
        }
        return res;
    }

    private uint[] Combine(ReadOnlySpan<uint> z0, ReadOnlySpan<uint> z1, ReadOnlySpan<uint> z2, int m)
    {
        int len = Math.Max(z0.Length, Math.Max(z1.Length + m, z2.Length + 2 * m)) + 1;
        uint[] res = new uint[len];
        AddInPlace(res, z0, 0);
        AddInPlace(res, z1, m);
        AddInPlace(res, z2, 2 * m);
        return res;
    }

    private void AddInPlace(uint[] res, ReadOnlySpan<uint> val, int offset)
    {
        uint carry = 0;
        for (int i = 0; i < val.Length || carry > 0; i++)
        {
            if (offset + i >= res.Length) break;

            uint resDigit = res[offset + i];
            uint valDigit = (i < val.Length) ? val[i] : 0;

            uint resLow = resDigit & HalfMask;
            uint resHigh = resDigit >> HalfBits;

            uint valLow = valDigit & HalfMask;
            uint valHigh = valDigit >> HalfBits;

            uint sumLow = resLow + valLow + carry;
            uint sumHigh = resHigh + valHigh + (sumLow >> HalfBits);

            res[offset + i] = (sumHigh << HalfBits) | (sumLow & HalfMask);
            carry = sumHigh >> HalfBits;
        }
    }
}