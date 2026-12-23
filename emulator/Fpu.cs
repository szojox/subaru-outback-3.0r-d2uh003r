using System;
namespace Sh7058;

/// SH-2E FPU: single precision only, always rounds towards zero, denormals = 0,
/// overflow = largest finite number, qNaN = 7FBFFFFF (bit 22 = sNaN, the opposite of IEEE/x86).
/// Source: SH7058 Hardware Manual REJ09B0046, section 3.
public static class Fpu
{
    public const uint QNAN = 0x7FBFFFFF, PINF = 0x7F800000, NINF = 0xFF800000, MAX = 0x7F7FFFFF;
    public const int V = 16, Z = 8;                       // numbered as in the cause field (E=32,V=16,Z=8,O=4,U=2,I=1)

    public static bool IsNaN(uint a) => (a & 0x7FFFFFFF) > PINF;
    public static bool IsSNaN(uint a) => IsNaN(a) && (a & 0x400000) != 0;
    static bool IsInf(uint a) => (a & 0x7FFFFFFF) == PINF;
    static uint Fl(uint a) => (a & 0x7F800000) == 0 ? a & 0x80000000 : a;   // denormal -> signed zero
    static double D(uint a) => BitConverter.UInt32BitsToSingle(a);
    static uint Sgn(uint a) => a & 0x80000000;

    /// Truncates the exact value d+err to single precision towards zero (|err| < ulp(d)/2).
    static uint Trunc(double d, double err, uint zeroSign)
    {
        if (d == 0) return zeroSign;
        ulong b = BitConverter.DoubleToUInt64Bits(d);
        uint s = (uint)(b >> 32) & 0x80000000;
        // the exact value is slightly closer to zero than d: step back by one double ulp, truncation does the rest
        if (err != 0 && (err < 0) != (d < 0)) b--;
        int e = (int)(b >> 52 & 0x7FF) - 1023 + 127;
        uint m = (uint)(b >> 29) & 0x7FFFFF;
        if (e >= 255) return s | MAX;
        if (e <= 0) return s;
        return s | (uint)e << 23 | m;
    }

    static uint NanResult(uint a, uint b, ref int c) { if (IsSNaN(a) || IsSNaN(b)) c |= V; return QNAN; }

    static uint AddD(double x, double y, uint zs)
    {
        double s = x + y, bb = s - x, err = (x - (s - bb)) + (y - bb);     // TwoSum: s+err == x+y exactly
        return Trunc(s, err, zs);
    }

    public static uint Add(uint m, uint n, ref int c)      // FRn + FRm
    {
        m = Fl(m); n = Fl(n);
        if (IsNaN(m) || IsNaN(n)) return NanResult(m, n, ref c);
        if (IsInf(m) && IsInf(n)) { if (m != n) { c |= V; return QNAN; } return n; }
        if (m == NINF && n == MAX) return PINF;            // erratum, section 3.6 (1)
        if (IsInf(m)) return m;
        if (IsInf(n)) return n;
        return AddD(D(n), D(m), (m & 0x7FFFFFFF) == 0 && (n & 0x7FFFFFFF) == 0 ? Sgn(m) & Sgn(n) : 0);
    }

    public static uint Sub(uint m, uint n, ref int c)      // FRn - FRm
    {
        if (IsNaN(m) || IsNaN(n)) return NanResult(m, n, ref c);
        return Add(m ^ 0x80000000, n, ref c);              // erratum (2) follows from (1)
    }

    public static uint Mul(uint m, uint n, ref int c)
    {
        m = Fl(m); n = Fl(n);
        if (IsNaN(m) || IsNaN(n)) return NanResult(m, n, ref c);
        uint s = Sgn(m ^ n);
        if (IsInf(m) || IsInf(n))
        {
            if ((m & 0x7FFFFFFF) == 0 || (n & 0x7FFFFFFF) == 0) { c |= V; return QNAN; }
            return s | PINF;
        }
        return Trunc(D(n) * D(m), 0, s);                   // 48 bits fit exactly in a double
    }

    public static uint Div(uint m, uint n, ref int c)      // FRn / FRm
    {
        m = Fl(m); n = Fl(n);
        if (IsNaN(m) || IsNaN(n)) return NanResult(m, n, ref c);
        uint s = Sgn(m ^ n);
        bool mz = (m & 0x7FFFFFFF) == 0, nz = (n & 0x7FFFFFFF) == 0;
        if ((mz && nz) || (IsInf(m) && IsInf(n))) { c |= V; return QNAN; }
        if (IsInf(n)) return s | PINF;
        if (mz) { c |= Z; return s | PINF; }
        if (nz || IsInf(m)) return s;
        return Trunc(D(n) / D(m), 0, s);                   // a 24b/24b quotient is never closer than 2^-53 to an ulp boundary
    }

    /// FR0*FRm+FRn, truncated once at the end.
    public static uint Mac(uint f0, uint m, uint n, ref int c)
    {
        f0 = Fl(f0); m = Fl(m); n = Fl(n);
        if (IsNaN(f0) || IsNaN(m) || IsNaN(n)) { if (IsSNaN(n)) c |= V; return NanResult(f0, m, ref c); }
        bool inf = IsInf(f0) || IsInf(m);
        uint ps = Sgn(f0 ^ m);
        if (inf)
        {
            if ((f0 & 0x7FFFFFFF) == 0 || (m & 0x7FFFFFFF) == 0) { c |= V; return QNAN; }
            if (IsInf(n) && Sgn(n) != ps) { c |= V; return QNAN; }
            return ps | PINF;
        }
        if (IsInf(n)) return n;
        double p = D(f0) * D(m);
        uint zs = p == 0 && (n & 0x7FFFFFFF) == 0 ? ps & Sgn(n) : 0;
        return AddD(p, D(n), zs);
    }

    public static bool Eq(uint m, uint n, ref int c)
    {
        if (IsNaN(m) || IsNaN(n)) { if (IsSNaN(m) || IsSNaN(n)) c |= V; return false; }
        return D(Fl(n)) == D(Fl(m));
    }
    public static bool Gt(uint m, uint n, ref int c)       // FRn > FRm
    {
        if (IsNaN(m) || IsNaN(n)) { c |= V; return false; }
        return D(Fl(n)) > D(Fl(m));
    }
    public static uint FromInt(int v) => v == 0 ? 0 : Trunc(v, 0, 0);
    public static uint ToInt(uint a, ref int c)
    {
        if (IsNaN(a)) { c |= V; return 0x80000000; }
        double d = D(Fl(a));
        if (d >= 2147483648.0) { c |= V; return 0x7FFFFFFF; }
        if (d < -2147483648.0) { c |= V; return 0x80000000; }
        return (uint)(int)d;
    }
}
