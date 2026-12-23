using System;
using System.Collections.Generic;
namespace Sh7058;

public sealed class CanFrame { public int Ch, Mb, Id, Dlc; public bool Ext; public byte[] Data = new byte[8]; public double Ms; }

/// SH7058 peripherals. Registers are kept in reg[] (halfwords), the logic is in the On* methods.
/// Offset r = address & FFFF (C000-FFFF).
public sealed class Io
{
    readonly Bus bus;
    readonly ushort[] reg = new ushort[0x2000];        // C000..FFFF
    readonly ushort[] seen = new ushort[0x2000];       // flag bits that were read as 1 (needed before they can be cleared)
    public readonly ushort[] Adc = new ushort[32];     // 10-bit samples of the analog inputs
    public readonly ushort[] Pins = new ushort[16];    // input pin states, indexed as in Port()
    public bool IrqDirty, ResetRequest; public int IrqVector, IrqLevel;
    public Func<int, int, int> SciTx;                  // (channel, byte) -> reply (synchronous mode) or -1
    public Action<CanFrame> CanTx;
    public Action<int, bool, long> PulseEdge;          // (0-15 = DCNT8A-P, start?, CPU cycle)
    public readonly Dictionary<int, int> Unmodeled = new();   // writes to registers that have no logic here
    public readonly long[] IrqCount = new long[256];

    public Io(Bus b) { bus = b; for (int i = 0; i < 16; i++) Pins[i] = 0xFFFF; }

    ref ushort G(int r) => ref reg[(r - 0xC000) >> 1];
    static int Hi(int v) => v >> 8 & 0xFF;

    // ---------- reset ----------
    public void Reset()
    {
        Array.Clear(reg); Array.Clear(seen);
        last = bus.Cpu?.Cycles ?? 0; rem = 0;
        G(0xF70A) = 0x0081;                           // CKSEL=1 (x8)
        for (int r = 0xF444; r <= 0xF454; r += 2) G(r) = 0xFFFF;
        for (int r = 0xF604; r <= 0xF622; r += 2) G(r) = 0xFFFF;
        foreach (int b in new[] { 0xF4A2, 0xF4C2, 0xF4E2 }) for (int i = 0; i < 8; i += 2) G(b + i) = 0xFFFF;
        for (int b = 0xF500; b <= 0xF580; b += 0x80) { for (int i = 0; i < 8; i += 2) { G(b + i) = 1; G(b + 8 + i) = G(b + 0x10 + i) = G(b + 0x18 + i) = 0xFFFF; } }
        G(0xF5C2) = G(0xF5C4) = 0xFFFF;
        G(0xF6D4) = G(0xF6D6) = 0xFFFF; G(0xF6D8) = 0xFF00; G(0xF6DC) = 0xFFFF; G(0xF6E0) = 0xFF00;
        G(0xF6C2) = 1; G(0xF6C6) = 1; G(0xF6CC) = 1;
        for (int c = 0; c < 5; c++) { int b = 0xF000 + c * 8; G(b) = 0x00FF; G(b + 2) = 0x00FF; G(b + 4) = 0x8400; G(b + 6) = 0xF200; txBusy[c] = rxBusy[c] = -1; }
        G(0xF716) = G(0xF71C) = 0xFFFF;
        G(0xF818) = 0x000F; G(0xF838) = 0x000F; G(0xF858) = 0x080F;
        G(0xED18) = 0x8000;                           // NMIL: NMI pin high
        G(0xEC10) = 0x1800; G(0xEC12) = 0x001F;
        foreach (int b in new[] { 0xD000, 0xD800 }) { G(b) = 1; G(b + 2) = 0x000C; G(b + 8) = 1; G(b + 0xA) = 0xFFFF; G(b + 0x50) = G(b + 0x52) = 0xFFFF; }
        for (int i = 0; i < 3; i++) adcBusy[i] = -1;
        Array.Clear(cnt); Array.Clear(dRun); canBusy[0] = canBusy[1] = -1;
        foreach (var t in timers) t.Frac = 0;
        IrqDirty = true; IrqLevel = 0; wdtFrac = 0;
    }

    // ---------- CPU access ----------
    public uint Read16(uint r)
    {
        if (Timed(r)) Sync(); int a = (int)r; uint v = Value(a);
        seen[(a - 0xC000) >> 1] |= (ushort)v; return v;
    }
    public uint Read8(uint r)
    {
        if (Timed(r)) Sync(); int a = (int)r & ~1; bool hi = (r & 1) == 0; uint v = Value(a);
        seen[(a - 0xC000) >> 1] |= (ushort)(v & (hi ? 0xFF00u : 0xFFu));
        return hi ? v >> 8 : v & 0xFF;
    }
    public uint Read32(uint r) => Read16(r) << 16 | Read16(r + 2);
    public void Write16(uint r, uint v) { if (Timed(r)) Sync(); Store((int)r, (int)v, 0xFFFF); }
    public void Write8(uint r, uint v) { if (Timed(r)) Sync(); int a = (int)r & ~1; if ((r & 1) == 0) Store(a, (int)v << 8, 0xFF00); else Store(a, (int)v, 0xFF); }
    public void Write32(uint r, uint v) { Sync(); Store((int)r, (int)(v >> 16), 0xFFFF); Store((int)r + 2, (int)(v & 0xFFFF), 0xFFFF); }
    static bool Timed(uint r) => r < 0xED00 || r >= 0xF000 && (r < 0xF720 || r >= 0xF800);   // INTC and the ports do not depend on time
    /// Reads a register without side effects.
    public ushort Peek(int r) => (ushort)Value(r);

    // port: index, direction address, data address
    static readonly (int ior, int dr)[] ports = {
        (0xF720,0xF726),(0xF730,0xF738),(0xF73A,0xF73E),(0xF740,0xF746),(0xF750,0xF754),(0xF748,0xF74E),
        (0xF760,0xF764),(0xF728,0xF72C),(0xF766,0xF76C),(0xF770,0xF778),(0xF756,0xF75E) };   // A B C D E F G H J K L
    public const string PortNames = "ABCDEFGHJKL";

    uint Value(int a)
    {
        if (a >= 0xF720 && a < 0xF780)
            for (int i = 0; i < ports.Length; i++)
                if (ports[i].dr == a) { int io = G(ports[i].ior); return (uint)(G(a) & io | Pins[i] & ~io & 0xFFFF); }
        switch (a)
        {
            case 0xF780: return Pins[0];
            case 0xF782: return Pins[1];
            case 0xF784: return Pins[3];
            case 0xF786: return Pins[8];
            case 0xF788: return Pins[10];
            case 0xEC12: return (uint)(G(a) & 0xFF);
            case 0xED18: return (uint)(G(a) | 0x8000);
        }
        return G(a);
    }

    void W0C(int a, int v, int mask)                   // writing 0 clears a flag only if it was read as 1 before
    {
        ref ushort s = ref seen[(a - 0xC000) >> 1];
        int clr = s & ~v & mask; G(a) = (ushort)(G(a) & ~clr); s = (ushort)(s & ~clr); IrqDirty = true;
    }

    void Store(int a, int v, int mask)
    {
        ref ushort g = ref G(a); int old = g, nv = old & ~mask | v & mask;
        switch (a)
        {
            // WDT
            case 0xEC10:
                if (mask != 0xFFFF) return;
                if (Hi(v) == 0x5A) g = (ushort)(old & 0xFF00 | v & 0xFF);
                else if (Hi(v) == 0xA5)
                {
                    int t = v & 0xFF; if ((old & 0x8000) != 0 && (seen[(a - 0xC000) >> 1] & 0x8000) == 0) t |= 0x80;
                    else t &= (old >> 8 & 0x80) | 0x7F;
                    g = (ushort)((t & 0x20) == 0 ? t << 8 | 0x1800 : (t | 0x18) << 8 | old & 0xFF); IrqDirty = true;
                }
                return;
            case 0xEC12:
                if (mask != 0xFFFF) return;
                if (Hi(v) == 0xA5) g = (ushort)(old & ~0x80 | old & v & 0x80); else if (Hi(v) == 0x5A) g = (ushort)(old & 0x80 | v & 0x60 | 0x1F);
                return;
            // ATU flags
            case 0xF42C: case 0xF45E: case 0xF460: case 0xF480: case 0xF522: case 0xF5A2: case 0xF5CA:
            case 0xF62C: case 0xF62E: case 0xF66A: case 0xF69E: case 0xF6E8: case 0xED1A:
                W0C(a, v, mask); return;
            case 0xF666:                              // DSTR: only 1 can be written
                for (int i = 0; i < 16; i++) if ((v & mask & 1 << i) != 0 && G(0xF640 + 2 * i) != 0) StartPulse(i);
                return;
            case 0xF430: case 0xF432: g = (ushort)nv; timers0Frac = 0; return;
            case 0xF424: case 0xF426: case 0xF428: case 0xF404: case 0xF406: case 0xF408: case 0xF40A: g = (ushort)nv; return;
            // CMT
            case 0xF712: case 0xF718: { int keep = old & 0x80; W0C(a, v, mask & 0x80); g = (ushort)(nv & ~0x80 | G(a) & 0x80 & keep); IrqDirty = true; return; }
            // A/D
            case 0xF818: AdcCtl(0, v, mask); return;
            case 0xF838: AdcCtl(1, v, mask); return;
            case 0xF858: AdcCtl(2, v, mask); return;
            // DMAC
            case 0xECB0: { int k = old & 6; W0C(a, v, mask & 6); g = (ushort)(nv & ~6 | G(a) & k); IrqDirty = true; return; }
        }
        if (a >= 0xF000 && a < 0xF028) { SciWrite((a - 0xF000) >> 3, a & 6, v, mask); return; }
        if (a >= 0xECC0 && a < 0xED00 && (a & 0xF) == 0xE)      // CHCRx, lower half: TE is cleared by writing 0 after reading it
        {
            int te = old & 2; W0C(a, v, mask & 2); g = (ushort)(nv & ~2 | G(a) & te); IrqDirty = true; dmaKick = true; return;
        }
        if (a >= 0xD000 && a < 0xE000) { CanWrite(a >= 0xD800 ? 1 : 0, a & 0x7FF, v, mask); return; }
        g = (ushort)nv;
        IrqDirty = true;
        if (a >= 0xE800 && a < 0xE808 || a >= 0xEC00 && a < 0xEC10) Unmodeled[a] = Unmodeled.GetValueOrDefault(a) + 1;
    }

    // ---------- time ----------
    public long SyncTicks, Syncs, Evals; long last; int rem;
    public void Sync()
    {
        long now = bus.Cpu.Cycles; long d = now - last;
        if (d < 4) return;
        Syncs++; long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
        last = now; Wdt((int)d);
        d += rem; rem = (int)(d & 3); int p = (int)(d >> 2);       // Pphi = phi/4
        Timers(p); Cmt(p); Sci(p); AdcTick(p); CanTick(p); Dma(); SyncTicks += System.Diagnostics.Stopwatch.GetTimestamp() - t0;
    }

    int wdtFrac; static readonly int[] wdtDiv = { 2, 64, 128, 256, 512, 1024, 4096, 8192 };
    void Wdt(int phi)
    {
        ref ushort g = ref G(0xEC10); if ((g & 0x2000) == 0) return;
        int div = wdtDiv[g >> 8 & 7]; wdtFrac += phi; int n = wdtFrac / div; if (n == 0) return; wdtFrac -= n * div;
        int c = (g & 0xFF) + n; g = (ushort)(g & 0xFF00 | c & 0xFF);
        if (c > 0xFF)
        {
            if ((g & 0x4000) != 0) { G(0xEC12) |= 0x80; WdtOverflows++; if ((G(0xEC12) & 0x40) != 0) ResetRequest = true; }
            else { g |= 0x8000; IrqDirty = true; }
        }
    }
    public int WdtOverflows;

    void Cmt(int p)
    {
        int str = G(0xF710);
        for (int i = 0; i < 2; i++)
        {
            if ((str & 1 << i) == 0) continue;
            int b = 0xF712 + i * 6; int div = 8 << 2 * (G(b) & 3);
            cnt[i] += p; int n = cnt[i] / div; if (n == 0) continue; cnt[i] -= n * div;
            int c = G(b + 2) + n, top = G(b + 4);
            if (G(b + 2) <= top && c >= top) { G(b) |= 0x80; IrqDirty = true; c = top == 0 ? 0 : (c - top) % (top + 1); }
            G(b + 2) = (ushort)c;
        }
    }
    readonly int[] cnt = new int[2];

    // ---------- ATU-II: channels 1-5, 6-7, 11 ----------
    sealed class T16 { public int Tcnt, Tcr, Str, Tsr, Ovf, Frac; public bool TcrHi; public int StrMask, Psc = 0xF404; public (int gr, int flag, int tsr)[] Cmp; public int Ch; public char Kind; }
    readonly List<T16> timers = MakeTimers();
    static List<T16> MakeTimers()
    {
        var l = new List<T16>();
        (int, int, int)[] Eight(int b, int tsr) { var x = new (int, int, int)[8]; for (int i = 0; i < 8; i++) x[i] = (b + 2 * i, 1 << i, tsr); return x; }
        l.Add(new T16 { Ch = 1, Kind = 'A', Tcnt = 0xF440, Tcr = 0xF45C, Str = 0xF400, StrMask = 2, Tsr = 0xF45E, Ovf = 0x100, Cmp = Eight(0xF444, 0xF45E) });
        l.Add(new T16 { Ch = 1, Kind = 'B', Tcnt = 0xF442, Tcr = 0xF45C, TcrHi = true, Str = 0xF400, StrMask = 8, Tsr = 0xF460, Ovf = 0x100, Cmp = new[] { (0xF454, 1, 0xF460) } });
        l.Add(new T16 { Ch = 2, Kind = 'A', Tcnt = 0xF600, Tcr = 0xF62A, Str = 0xF400, StrMask = 4, Tsr = 0xF62C, Ovf = 0x100, Cmp = Eight(0xF604, 0xF62C) });
        l.Add(new T16 { Ch = 2, Kind = 'B', Tcnt = 0xF602, Tcr = 0xF62A, TcrHi = true, Str = 0xF400, StrMask = 8, Tsr = 0xF62E, Ovf = 0x100, Cmp = Eight(0xF614, 0xF62E) });
        for (int c = 3; c <= 5; c++)
        {
            int b = 0xF4A0 + (c - 3) * 0x20, s = (c - 3) * 5; var x = new (int, int, int)[4];
            for (int i = 0; i < 4; i++) x[i] = (b + 2 + 2 * i, 1 << s + i, 0xF480);
            l.Add(new T16 { Ch = c, Kind = 'A', Tcnt = b, Tcr = b + 0xC, TcrHi = true, Str = 0xF400, StrMask = 1 << c + 1, Tsr = 0xF480, Ovf = 1 << s + 4, Cmp = x });
        }
        l.Add(new T16 { Ch = 11, Kind = 'A', Tcnt = 0xF5C0, Tcr = 0xF5C8, TcrHi = true, Str = 0xF402, StrMask = 0x100, Tsr = 0xF5CA, Ovf = 0x100, Cmp = new[] { (0xF5C2, 1, 0xF5CA), (0xF5C4, 2, 0xF5CA) } });
        return l;
    }
    int Tior(T16 t, int i)                             // 4-bit function code of register GRx
    {
        int w;
        switch (t.Ch)
        {
            case 1: w = G(i < 4 ? 0xF458 : 0xF45A); return i < 4 ? Nib(w, i) : Nib(w, i - 4);
            case 2: w = G(i < 4 ? 0xF626 : 0xF628); return i < 4 ? Nib(w, i) : Nib(w, i - 4);
            case 11: w = G(0xF5C6) >> 8; return w >> 4 * i & 7;
            default: return Nib(G(t.Tcnt + 0xA), i);
        }
    }
    static int Nib(int w, int i) => (i < 2 ? w & 0xFF : w >> 8) >> 4 * (i & 1) & 15;  // B|A in the low byte, D|C in the high byte

    int Psc(int r, bool hi = true) => ((hi ? G(r) >> 8 : G(r) & 0xFF) & 31) + 1;
    int timers0Frac;
    void Timers(int p)
    {
        int str = G(0xF400);
        CrankTick(p, str);
        if ((str & 1) != 0) Timer0(p);
        foreach (var t in timers)
        {
            if ((G(t.Str) & t.StrMask) == 0) continue;
            int tcr = t.TcrHi ? G(t.Tcr) >> 8 : G(t.Tcr) & 0xFF, sel = tcr & 15, n;
            if (sel <= 5) { int div = Psc(0xF404) << sel; t.Frac += p; n = t.Frac / div; t.Frac -= n * div; }
            else if (sel == 8) { n = agck; } else if (sel == 9) { n = agckm; } else n = 0;
            if (n != 0) Count(t, n);
            if (sel == 9 && f10Clear)
            {
                int bit = t.Ch == 1 ? (t.Kind == 'A' ? 0x10 : 0x40) : t.Ch == 2 ? (t.Kind == 'A' ? 0x20 : 0x80) : 0;
                if ((G(0xF6E4) >> 8 & bit) != 0) G(t.Tcnt) = 0;
            }
        }
        Pwm(p, 0xF500, 0xF406, str >> 8 & 15); Pwm(p, 0xF580, 0xF408, str >> 12 & 15);
        Down(p);
        agck = agckm = 0; f10Clear = false;
    }
    void Count(T16 t, int n)
    {
        int c0 = G(t.Tcnt), c1 = c0 + n;
        bool pwm = t.Ch >= 3 && t.Ch <= 5 && (G(0xF484) >> 8 & 1 << t.Ch - 3) != 0;
        int clearAt = -1;
        for (int i = 0; i < t.Cmp.Length; i++)
        {
            var (gr, flag, tsr) = t.Cmp[i];
            int mode = t.Kind == 'B' && t.Ch <= 2 ? 1 : Tior(t, i);
            if (t.Kind == 'B' && t.Ch == 1) mode = 1;
            bool compare = pwm || (mode & 4) == 0 && (mode & 3) != 0 || t.Ch >= 3 && t.Ch <= 5 && (mode & 12) == 8;
            if (!compare) continue;
            int g = G(gr); if (g <= c0) g += 0x10000;
            if (g > c1) continue;
            G(tsr) |= (ushort)flag; IrqDirty = true;
            if (t.Ch == 1 && t.Kind == 'A') Link(i, true); else if (t.Ch == 2) Link(8 + i, t.Kind == 'B');
            else if (t.Ch == 1) for (int k = 0; k < 8; k++) Link(k, false);
            if (t.Ch >= 3 && t.Ch <= 5 && (pwm ? i == 3 : (mode & 8) != 0) && (clearAt < 0 || g < clearAt)) clearAt = g;
        }
        if (clearAt >= 0) c1 -= clearAt;
        else if (c1 > 0xFFFF) { G(t.Tsr) |= (ushort)t.Ovf; IrqDirty = true; }
        G(t.Tcnt) = (ushort)c1;
    }
    void Timer0(int p)
    {
        int div = Psc(0xF404); timers0Frac += p; int n = timers0Frac / div; if (n == 0) return; timers0Frac -= n * div;
        uint c0 = (uint)(G(0xF430) << 16 | G(0xF432)), c1 = c0 + (uint)n;
        G(0xF430) = (ushort)(c1 >> 16); G(0xF432) = (ushort)c1;
        if (c1 < c0) { G(0xF42C) |= 0x10; IrqDirty = true; }
        Itv(0xF424, 6, 0x20, 2); Itv(0xF426, 10, 0x40, 0); Itv(0xF428, 10, 0x80, 1);
        void Itv(int r, int bit, int flag, int ad)
        {
            int w = G(r) >> 8; if (w == 0) return;
            for (int i = 0; i < 4; i++)
            {
                if ((w & 0x11 << i) == 0) continue;
                uint half = 1u << bit + i;                      // rising bit = passing an odd multiple of half
                if (((c1 + half) >> bit + i + 1) == ((c0 + half) >> bit + i + 1)) continue;
                if ((w & 1 << i) != 0) { G(0xF42C) |= (ushort)flag; IrqDirty = true; }
                if ((w & 16 << i) != 0) AdcTrigger(ad);
            }
        }
    }
    readonly int[,] pwmFrac = new int[2, 4];
    void Pwm(int p, int b, int psc, int run)
    {
        if (run == 0) return; int k = b == 0xF500 ? 0 : 1, pre = Psc(psc);
        for (int i = 0; i < 4; i++)
        {
            if ((run & 1 << i) == 0) continue;
            int w = G(b + 0x20); int tcr = i < 2 ? w & 0xFF : w >> 8; int div = pre << (tcr >> 4 * (i & 1) & 7);
            pwmFrac[k, i] += p; int n = pwmFrac[k, i] / div; if (n == 0) continue; pwmFrac[k, i] -= n * div;
            int c = G(b + 2 * i) + n, top = Math.Max((int)G(b + 8 + 2 * i), 1);
            if (c > top) { c = (c - 1) % top + 1; G(b + 0x18 + 2 * i) = G(b + 0x10 + 2 * i); G(b + 0x22) |= (ushort)(1 << i); IrqDirty = true; DmaReq(k == 0 ? 0x15 + i : 0x19 + i); }
            G(b + 2 * i) = (ushort)c;
        }
    }

    // ---------- channel 8: one-shot down-counters (injection, ignition) ----------
    readonly bool[] dRun = new bool[16]; int dFracA, dFracB;
    void StartPulse(int i)
    {
        if (i >= 8 && (G(0xF66E) & 0x8000) != 0 && G(0xF660) != 0 && !dRun[i]) G(0xF640 + 2 * i) = G(0xF660);
        if (G(0xF640 + 2 * i) == 0 || dRun[i]) return;
        dRun[i] = true; G(0xF666) |= (ushort)(1 << i); PulseEdge?.Invoke(i, true, bus.Cpu.Cycles);
    }
    void StopPulse(int i)
    {
        if (!dRun[i]) return;
        dRun[i] = false; G(0xF640 + 2 * i) = 0; G(0xF666) &= (ushort)~(1 << i); G(0xF66A) |= (ushort)(1 << i); IrqDirty = true;
        PulseEdge?.Invoke(i, false, bus.Cpu.Cycles);
    }
    void Link(int i, bool start)
    {
        if (start) { if ((G(0xF662) & 1 << i) != 0) StartPulse(i); }
        else if ((G(0xF664) & 1 << i) != 0) StopPulse(i);
    }
    void Down(int p)
    {
        if (G(0xF666) == 0) return; int pre = Psc(0xF404), tcr = G(0xF668) >> 8;
        int da = pre << (tcr & 7), db = pre << (tcr >> 4 & 7);
        dFracA += p; int na = dFracA / da; dFracA -= na * da; dFracB += p; int nb = dFracB / db; dFracB -= nb * db;
        for (int i = 0; i < 16; i++)
        {
            if (!dRun[i]) continue; int c = G(0xF640 + 2 * i) - (i < 8 ? na : nb);
            if (c <= 0) StopPulse(i); else G(0xF640 + 2 * i) = (ushort)c;
        }
    }

    // ---------- channel 10: crank angle clock ----------
    int agck, agckm, e10; bool f10Clear; double f10a, c10;
    /// Edge on TI10 (crankshaft position sensor).
    public void CrankEdge()
    {
        Sync();
        int ckeg = G(0xF6E4) >> 8 & 3; if (ckeg == 0) return;
        bool run = (G(0xF400) & 0x80) != 0; int tior = G(0xF6E2) >> 8, sh = 5 + (tior >> 4 & 3);
        uint t = (uint)(G(0xF6C0) << 16 | G(0xF6C2));
        G(0xF6D0) = (ushort)(t >> 16); G(0xF6D2) = (ushort)t; G(0xF6C0) = 0; G(0xF6C2) = 1;
        G(0xF6E8) |= 2; IrqDirty = true;
        int b = G(0xF6C4) >> 8;
        if (b == G(0xF6D8) >> 8) { G(0xF6E8) |= 4; if ((G(0xF6E4) & 0x800) != 0) Capture0(3); }
        G(0xF6C4) = (ushort)((b + 1 & 0xFF) << 8);
        if ((G(0xF6E8) & 8) != 0 && (G(0xF6EA) & 0x18) == 0x18) gEdge = true;
        G(0xF6CE) = 0;
        if (run)
        {
            if ((tior & 0x80) == 0) G(0xF6DA) = (ushort)Math.Min(t >> sh, 0xFFFF);
            int d = G(0xF6C8) >> 8; G(0xF6CA) = (ushort)(d << sh); e10 = d << sh;
            if (d == 0) { G(0xF6CC) = 1; }
            G(0xF6C8) = (ushort)((d + 1 & 0xFF) << 8); agck++;
        }
    }
    bool gEdge;
    void CrankTick(int p, int str)
    {
        if ((str & 0x80) == 0) return;
        int div = Psc(0xF40A); f10a += p; int n = (int)(f10a / div); f10a -= (double)n * div;
        if (n > 0)
        {
            uint c0 = (uint)(G(0xF6C0) << 16 | G(0xF6C2)), c1 = c0 + (uint)n, o = (uint)(G(0xF6D4) << 16 | G(0xF6D6));
            if (c0 < o && c1 >= o) { G(0xF6E8) |= 1; IrqDirty = true; }
            G(0xF6C0) = (ushort)(c1 >> 16); G(0xF6C2) = (ushort)c1;
            int rl = G(0xF6DA);
            if (rl > 0)                                       // multiplied clock AGCK1
            {
                c10 += n; int k = (int)(c10 / rl); c10 -= (double)k * rl;
                if (k > 0)
                {
                    int g0 = G(0xF6CE), g1 = g0 + k; G(0xF6CE) = (ushort)Math.Min(g1, 0xFFFF);
                    if ((G(0xF6E2) >> 8 & 7) == 1 && g0 < G(0xF6DC) && g1 >= G(0xF6DC)) { G(0xF6E8) |= 8; IrqDirty = true; }
                    int sh = 5 + (G(0xF6E2) >> 12 & 3), lim = (G(0xF6E2) & 0x4000) != 0 ? (G(0xF6C8) >> 8) << sh : 0xFFFF;
                    G(0xF6CA) = (ushort)Math.Min(G(0xF6CA) + k, Math.Max(lim, G(0xF6CA)));
                }
            }
        }
        int f = G(0xF6CC), e = G(0xF6CA), top = G(0xF6E6);
        if (f < e) { int nf = Math.Min(e, f + p); if (top != 0 && f < top && nf >= top) { nf = top; f10Clear = true; } if (nf > f) { agckm += nf - f; G(0xF6CC) = (ushort)nf; } }
    }
    /// Edge on input TI0x (0=A..3=D): captures TCNT0.
    public void Capture0(int i, bool rising = true)
    {
        int mode = G(0xF42A) >> 8 >> 2 * i & 3;
        if (i != 3 || (G(0xF6E4) & 0x800) == 0) { if (mode == 0 || mode == 1 && !rising || mode == 2 && rising) return; }
        int r = i == 3 ? 0xF420 : 0xF434 + 4 * i;
        G(r) = G(0xF430); G(r + 2) = G(0xF432); G(0xF42C) |= (ushort)(1 << i); IrqDirty = true; DmaReq(0x11 + i);
        if (i == 0) { G(0xF456) = G(0xF440); G(0xF624) = G(0xF600); }           // twin capture: OSBR1, OSBR2
    }

    // ---------- SCI ----------
    readonly int[] txBusy = new int[5], rxBusy = new int[5]; readonly int[] txByte = new int[5];
    readonly Queue<byte>[] rxq = { new(), new(), new(), new(), new() };
    public void SciFeed(int ch, params byte[] data) { foreach (var b in data) rxq[ch].Enqueue(b); }
    public int SciPending(int ch) => rxq[ch].Count;
    int BitP(int ch) { int s = G(0xF000 + ch * 8); int n = s >> 8 & 3, N = s & 0xFF; return ((s & 0x8000) != 0 ? 4 : 32) * (N + 1) << 2 * n; }
    int FrameP(int ch) { int s = G(0xF000 + ch * 8) >> 8; return BitP(ch) * ((s & 0x80) != 0 ? 8 : 10 + ((s & 0x20) != 0 ? 1 : 0) - ((s & 0x40) != 0 ? 1 : 0) + ((s & 8) != 0 ? 1 : 0)); }
    void SciWrite(int ch, int o, int v, int mask)
    {
        int b = 0xF000 + ch * 8; ref ushort g = ref G(b + o); int old = g;
        if (o == 4)                                      // SSR | RDR
        {
            if ((mask & 0xFF00) == 0) return;
            int keep = old & 0x0400; W0C(b + 4, v, 0xF800); g = (ushort)(g & ~0x0100 | v & 0x0100 | keep);
            if ((g & 0x8000) == 0) { g = (ushort)(g & ~0x0400); SciStart(ch); }
            return;
        }
        g = (ushort)(old & ~mask | v & mask); IrqDirty = true;
        if (o == 2)
        {
            if ((mask & 0xFF00) != 0 && (g & 0x2000) == 0) { G(b + 4) |= 0x8400; txBusy[ch] = -1; }
            if ((mask & 0xFF) != 0) tdrFull[ch] = true;
        }
    }
    readonly bool[] tdrFull = new bool[5];
    void SciStart(int ch)
    {
        int b = 0xF000 + ch * 8;
        if ((G(b + 2) & 0x2000) == 0 || txBusy[ch] >= 0) return;
        txByte[ch] = G(b + 2) & 0xFF; tdrFull[ch] = false; txBusy[ch] = FrameP(ch); G(b + 4) |= 0x8000; IrqDirty = true;
        DmaReq(1 + 2 * ch);
    }
    void Sci(int p)
    {
        for (int ch = 0; ch < 5; ch++)
        {
            int b = 0xF000 + ch * 8;
            if (txBusy[ch] >= 0 && (txBusy[ch] -= p) < 0)
            {
                int r = SciTx?.Invoke(ch, txByte[ch]) ?? -1; bool sync = (G(b) & 0x8000) != 0;
                if (sync && (G(b + 2) & 0x1000) != 0) Rx(ch, r < 0 ? 0xFF : r);
                txBusy[ch] = -1;
                if ((G(b + 4) & 0x8000) == 0) SciStart(ch); else { G(b + 4) |= 0x0400; IrqDirty = true; }
            }
            if (rxq[ch].Count > 0 && (G(b + 2) & 0x1000) != 0)
            {
                if (rxBusy[ch] < 0) rxBusy[ch] = FrameP(ch);
                if ((rxBusy[ch] -= p) < 0) { Rx(ch, rxq[ch].Dequeue()); rxBusy[ch] = -1; }
            }
        }
    }
    void Rx(int ch, int v)
    {
        int s = 0xF004 + ch * 8;
        if ((G(s) & 0x4000) != 0) G(s) |= 0x2000;            // ORER
        else { G(s) = (ushort)(G(s) & 0xFF00 | v & 0xFF | 0x4000); DmaReq(2 + 2 * ch); }
        IrqDirty = true;
    }

    // ---------- A/D ----------
    readonly int[] adcBusy = new int[3]; static readonly int[] adcCsr = { 0xF818, 0xF838, 0xF858 };
    void AdcCtl(int m, int v, int mask)
    {
        ref ushort g = ref G(adcCsr[m]); int old = g;
        W0C(adcCsr[m], v, mask & 0x8000); int adf = G(adcCsr[m]) & 0x8000;
        g = (ushort)((old & ~mask | v & mask) & 0x7FFF | adf | 0x0F);
        if ((g & 0x20) == 0) adcBusy[m] = -1; else if ((old & 0x20) == 0) AdcStart(m);
        IrqDirty = true;
    }
    void AdcTrigger(int m)
    {
        ref ushort g = ref G(adcCsr[m]); if ((g & 0x80) == 0 || (g & 0x20) != 0) return;
        int trg = m == 0 ? G(0xF76E) >> 8 : m == 1 ? G(0xF72E) >> 8 : G(0xF72E) & 0xFF; if ((trg & 0x80) != 0) return;
        g |= 0x20; AdcStart(m);
    }
    void AdcChannels(int m, Action<int> f)
    {
        int s = G(adcCsr[m]) >> 8, mode = s >> 4 & 3, ch = s & (m == 2 ? 7 : 15), b = m * 12;
        if (mode == 0) { f(b + ch); return; }
        int groups = mode == 1 ? 1 : mode == 2 ? 2 : 3, g0 = mode == 1 ? ch >> 2 : 0;
        for (int g = 0; g < groups; g++) for (int i = 0; i <= (ch & 3); i++) f(b + (g0 + g) * 4 + i);
    }
    void AdcStart(int m) { int n = 0; AdcChannels(m, _ => n++); adcBusy[m] = n * ((G(adcCsr[m]) & 0x40) != 0 ? 134 : 266); }
    void AdcTick(int p)
    {
        for (int m = 0; m < 3; m++)
        {
            if (adcBusy[m] < 0 || (adcBusy[m] -= p) >= 0) continue;
            AdcChannels(m, c => { if (c < 32) G(AdcReg(c)) = (ushort)(Adc[c] << 6); });
            ref ushort g = ref G(adcCsr[m]); g |= 0x8000; IrqDirty = true; DmaReq(0xB + m);
            if ((g & 0x3000) != 0 && (g & 0x10) != 0) AdcStart(m); else { g &= 0xFFDF; adcBusy[m] = -1; }
        }
    }
    public static int AdcReg(int c) => c < 12 ? 0xF800 + 2 * c : c < 24 ? 0xF820 + 2 * (c - 12) : 0xF840 + 2 * (c - 24);

    // ---------- DMAC ----------
    bool dmaKick; uint dmaReq; readonly bool[] dmaOwns = new bool[32];
    void DmaReq(int src) { dmaReq |= 1u << src; dmaKick = true; }
    bool DmaClaims(int src)                              // a source served by the DMAC does not interrupt the CPU
    {
        if ((G(0xECB0) & 1) == 0) return false;
        for (int c = 0; c < 4; c++) if ((G(0xECCC + c * 16) & 31) == src && (G(0xECCE + c * 16) & 3) == 1) return true;
        return false;
    }
    void Dma()
    {
        if (!dmaKick) return; dmaKick = false;
        if ((G(0xECB0) & 7) != 1) { dmaReq = 0; return; }
        for (int c = 0; c < 4; c++)
        {
            int b = 0xECC0 + c * 16; int lo = G(b + 0xE); if ((lo & 3) != 1) continue;
            int rs = G(b + 0xC) & 31; if (rs == 0) continue;
            bool auto = rs == 0x1F;
            if (rs is 1 or 3 or 5 or 7 or 9)             // SCI TX: level request from TDRE (with TIE)
            {
                int s = 0xF000 + (rs >> 1) * 8; if ((G(s + 4) & 0x8000) == 0 || (G(s + 2) & 0xA000) != 0xA000) continue;
            }
            else if (rs is 2 or 4 or 6 or 8 or 10) { int s = 0xF000 + ((rs >> 1) - 1) * 8; if ((G(s + 4) & 0x4000) == 0 || (G(s + 2) & 0x4000) == 0) continue; }
            else if (!auto && (dmaReq & 1u << rs) == 0) continue;
            int guard = 0;
            do Transfer(c, b, rs); while (auto && (G(b + 0xE) & 2) == 0 && ++guard < 0x10000);
            dmaReq &= ~(1u << rs);
            if (rs <= 10 && (G(b + 0xE) & 2) == 0) dmaKick = true;
        }
        dmaReq = 0;
    }
    void Transfer(int c, int b, int rs)
    {
        int m = G(b + 0xE); int size = 1 << (m >> 4 & 3);
        uint s = (uint)(G(b) << 16 | G(b + 2)), d = (uint)(G(b + 4) << 16 | G(b + 6)), n = (uint)((G(b + 8) & 0xFF) << 16 | G(b + 10));
        int sm = m >> 12 & 3, dm = m >> 8 & 3;
        uint v = size == 1 ? bus.R8(s) : size == 2 ? bus.R16(s) : bus.R32(s);
        if (size == 1) bus.W8(d, v); else if (size == 2) bus.W16(d, v); else bus.W32(d, v);
        s += (uint)(sm == 1 ? size : sm == 2 ? -size : 0); d += (uint)(dm == 1 ? size : dm == 2 ? -size : 0); n = n - 1 & 0xFFFFFF;
        G(b) = (ushort)(s >> 16); G(b + 2) = (ushort)s; G(b + 4) = (ushort)(d >> 16); G(b + 6) = (ushort)d; G(b + 8) = (ushort)(n >> 16); G(b + 10) = (ushort)n;
        if (n == 0) { G(b + 0xE) |= 2; IrqDirty = true; }
        if (rs is 1 or 3 or 5 or 7 or 9) { int k = rs >> 1; G(0xF004 + k * 8) &= 0x7BFF; SciStart(k); }
        else if (rs is 2 or 4 or 6 or 8 or 10) G(0xF004 + ((rs >> 1) - 1) * 8) &= 0xBFFF;
        else if (rs >= 0xB && rs <= 0xD) G(adcCsr[rs - 0xB]) &= 0x7FFF;
        DmaTransfers++;
    }
    public long DmaTransfers;

    // ---------- HCAN-II (simplified: transmission is always acknowledged, reception goes through CanRx) ----------
    readonly int[] canBusy = new int[2], canMb = new int[2];
    static int CanB(int ch) => ch == 0 ? 0xD000 : 0xD800;
    void CanWrite(int ch, int o, int v, int mask)
    {
        int b = CanB(ch); ref ushort g = ref G(b + o); int nv = g & ~mask | v & mask;
        switch (o)
        {
            case 0: g = (ushort)nv; ref ushort gsr = ref G(b + 2);
                gsr = (ushort)(gsr & ~0x18 | ((nv & 1) != 0 ? 8 : 0) | ((nv & 2) != 0 ? 0x10 : 0)); if ((nv & 1) != 0) G(b + 8) |= 1; IrqDirty = true; return;
            case 2: case 0x40 when false: return;
            case 8: g &= (ushort)~(v & mask & 0xF0F9 | v & mask & 1); IrqDirty = true; return;      // cleared by writing 1
            case 0x20: case 0x22: g |= (ushort)(v & mask); return;                                  // TXPR
            case 0x28: case 0x2A: G(b + o - 8) &= (ushort)~(v & mask); G(b + o + 0x10) |= (ushort)(v & mask); return;   // TXCR -> ABACK
            case 0x30: case 0x32: case 0x38: case 0x3A: case 0x40: case 0x42: case 0x48: case 0x4A: case 0x58: case 0x5A:
                g &= (ushort)~(v & mask); IrqDirty = true; return;
        }
        g = (ushort)nv; IrqDirty = true;
    }
    void CanTick(int p)
    {
        for (int ch = 0; ch < 2; ch++)
        {
            int b = CanB(ch); if ((G(b) & 3) != 0) continue;
            if (canBusy[ch] >= 0)
            {
                if ((canBusy[ch] -= p) >= 0) continue; canBusy[ch] = -1;
                int mb = canMb[ch], w = mb >= 16 ? 0 : 2, bit = 1 << (mb & 15), a = b + 0x100 + mb * 0x20;
                G(b + 0x20 + w) &= (ushort)~bit; G(b + 0x30 + w) |= (ushort)bit; IrqDirty = true;
                var f = new CanFrame { Ch = ch, Mb = mb, Ms = bus.Cpu.Cycles / 80000.0, Ext = (G(a) & 4) != 0, Id = G(a) >> 4 & 0x7FF, Dlc = G(a + 4) & 15 };
                if (f.Ext) f.Id = f.Id << 18 | (G(a) & 3) << 16 | G(a + 2);
                for (int i = 0; i < 8; i++) f.Data[i] = (byte)((i & 1) == 0 ? G(a + 8 + i) >> 8 : G(a + 8 + i - 1));
                CanTx?.Invoke(f); CanSent[ch]++;
            }
            uint pr = (uint)(G(b + 0x20) << 16 | G(b + 0x22)); if (pr == 0) continue;
            for (int mb = 31; mb > 0; mb--) if ((pr & 1u << mb) != 0) { canMb[ch] = mb; canBusy[ch] = 20 * 230; break; }   // ~0.23 ms: 8-byte frame at 500 kbit/s
        }
    }
    public readonly long[] CanSent = new long[2];
    /// Delivers a frame from outside; it goes to the first matching receive mailbox.
    public bool CanRx(int ch, int id, byte[] data)
    {
        Sync(); int b = CanB(ch); if ((G(b) & 3) != 0) return false;
        for (int mb = 31; mb >= 0; mb--)
        {
            int a = b + 0x100 + mb * 0x20, mbc = G(a + 4) >> 8 & 7; if (mbc != 2 && mbc != 3 && mbc != 4) continue;
            int lafm = G(a + 0x10) >> 4 & 0x7FF; if (((G(a) >> 4 & 0x7FF) & ~lafm) != (id & ~lafm)) continue;
            G(a) = (ushort)(id << 4); G(a + 4) = (ushort)(G(a + 4) & 0xFFF0 | data.Length);
            for (int i = 0; i < data.Length; i++) { ref ushort g = ref G(a + 8 + (i & ~1)); g = (ushort)((i & 1) == 0 ? g & 0xFF | data[i] << 8 : g & 0xFF00 | data[i]); }
            int w = mb >= 16 ? 0 : 2; ushort bit = (ushort)(1 << (mb & 15));
            if ((G(b + 0x40 + w) & bit) != 0) G(b + 0x58 + w) |= bit;
            G(b + 0x40 + w) |= bit; IrqDirty = true; return true;
        }
        return false;
    }

    // ---------- INTC ----------
    int Ipr(int reg0, int nib) => G(0xED00 + 2 * reg0) >> 12 - 4 * nib & 15;
    public void EvalIrq()
    {
        Evals++; IrqDirty = false; int best = 0, vec = 0;
        void Try(bool active, int v, int r, int n) { if (!active) return; int l = Ipr(r, n); if (l > best) { best = l; vec = v; } }
        int isr = G(0xED1A) & 0xFF; if (isr != 0) for (int i = 0; i < 8; i++) Try((isr & 0x80 >> i) != 0, 64 + i, i / 4, i % 4);
        for (int c = 0; c < 4; c++) Try((G(0xECCE + 16 * c) & 6) == 6, 72 + 2 * c, 2, c / 2);
        // ATU0
        int s = G(0xF42C), e = G(0xF42E);
        Try((s & 0xE0) != 0, 80, 2, 2);
        int a = s & e;
        if (a != 0) { Try((a & 1) != 0, 84, 2, 3); Try((a & 2) != 0, 86, 2, 3); Try((a & 4) != 0, 88, 3, 0); Try((a & 8) != 0, 90, 3, 0); Try((a & 16) != 0, 92, 3, 1); }
        // ATU1, ATU2 (GRx and the second set of flags share vectors)
        a = G(0xF45E) & G(0xF462) | G(0xF460) & G(0xF464);
        if (a != 0) { for (int i = 0; i < 8; i++) Try((a & 1 << i) != 0, 96 + i, 3, 2 + i / 4); Try((a & 0x100) != 0, 104, 4, 0); }
        a = G(0xF62C) & G(0xF630) | G(0xF62E) & G(0xF632);
        if (a != 0) { for (int i = 0; i < 8; i++) Try((a & 1 << i) != 0, 108 + i, 4, 1 + i / 4); Try((a & 0x100) != 0, 116, 4, 3); }
        a = G(0xF480) & G(0xF482);
        if (a != 0) for (int c = 0; c < 3; c++) { for (int i = 0; i < 4; i++) Try((a >> 5 * c + i & 1) != 0, 120 + 8 * c + i, c == 2 ? 6 : 5, c == 1 ? 2 : 0); Try((a >> 5 * c + 4 & 1) != 0, 124 + 8 * c, c == 2 ? 6 : 5, c == 1 ? 3 : 1); }
        a = G(0xF522) & G(0xF524) & 15; if (a != 0) for (int i = 0; i < 4; i++) Try((a & 1 << i) != 0 && !DmaClaims(0x15 + i), 144 + i, 6, 2);
        a = G(0xF5A2) & G(0xF5A4) & 15; if (a != 0) for (int i = 0; i < 4; i++) Try((a & 1 << i) != 0 && !DmaClaims(0x19 + i), 148 + i, 6, 3);
        a = G(0xF66A) & G(0xF66C); if (a != 0) for (int i = 0; i < 16; i++) Try((a & 1 << i) != 0, 152 + i, 7, i / 4);
        a = G(0xF69E) & G(0xF6A0); if (a != 0) for (int i = 0; i < 6; i++) Try((a & 1 << i) != 0, i < 5 ? 168 + i : 174, 8, i / 4);
        s = G(0xF6E8); e = G(0xF6EA); a = s & e;
        if (a != 0) { Try((a & 1) != 0, 176, 8, 2); Try((a & 4) != 0, 178, 8, 2); Try((a & 2) != 0 || (a & 8) != 0 && ((e & 0x10) == 0 || gEdge), 180, 8, 3); }
        a = G(0xF5CA) & G(0xF5CC); if (a != 0) { Try((a & 1) != 0, 184, 9, 0); Try((a & 2) != 0, 186, 9, 0); Try((a & 0x100) != 0, 187, 9, 0); }
        Try((G(0xF712) & 0xC0) == 0xC0, 188, 9, 1); Try((G(0xF818) & 0xC000) == 0xC000 && !DmaClaims(0xB), 190, 9, 1);
        Try((G(0xF718) & 0xC0) == 0xC0, 192, 9, 2); Try((G(0xF838) & 0xC000) == 0xC000 && !DmaClaims(0xC), 194, 9, 2);
        Try((G(0xF858) & 0xC000) == 0xC000 && !DmaClaims(0xD), 196, 9, 3);
        for (int c = 0; c < 5; c++)
        {
            int scr = G(0xF002 + 8 * c) >> 8, ssr = G(0xF004 + 8 * c) >> 8, r = c == 4 ? 11 : 10, n = c & 3; if ((scr & 0xC4) == 0) continue;
            if ((scr & 0x40) != 0) { Try((ssr & 0x38) != 0, 200 + 4 * c, r, n); Try((ssr & 0x40) != 0 && !DmaClaims(2 + 2 * c), 201 + 4 * c, r, n); }
            if ((scr & 0x20) != 0) { Try((scr & 0x80) != 0 && (ssr & 0x80) != 0 && !DmaClaims(1 + 2 * c), 202 + 4 * c, r, n); Try((scr & 4) != 0 && (ssr & 4) != 0, 203 + 4 * c, r, n); }
        }
        Try((G(0xEC10) & 0xC000) == 0x8000, 224, 11, 2);
        for (int ch = 0; ch < 2; ch++)
        {
            int b = CanB(ch), im = ~G(b + 0xA), v0 = ch == 0 ? 220 : 228, n = ch == 0 ? 1 : 3;
            int rx = (G(b + 0x40) & ~G(b + 0x50)) | (G(b + 0x42) & ~G(b + 0x52)), rf = (G(b + 0x48) & ~G(b + 0x50)) | (G(b + 0x4A) & ~G(b + 0x52));
            int tx = (G(b + 0x30) | G(b + 0x38)) & ~G(b + 0x50) | (G(b + 0x32) | G(b + 0x3A)) & ~G(b + 0x52);
            ref ushort irr = ref G(b + 8); irr = (ushort)(irr & ~0x0106 | (rx != 0 ? 2 : 0) | (rf != 0 ? 4 : 0) | (tx != 0 ? 0x100 : 0));
            int act = irr & im;
            Try((act & 0x60) != 0, v0, 11, n); Try((act & 0xF299) != 0, v0 + 1, 11, n); Try((act & 6) != 0, v0 + 2, 11, n); Try((act & 0x100) != 0, v0 + 3, 11, n);
        }
        IrqLevel = best; IrqVector = vec;
    }
    public void Acknowledge(int vec)
    {
        IrqCount[vec]++;
        if (vec == 180) gEdge = false;
        IrqDirty = true;
    }
    /// Request on line IRQn (falling edge).
    public void Irq(int n) { G(0xED1A) |= (ushort)(0x80 >> n); IrqDirty = true; }
}
