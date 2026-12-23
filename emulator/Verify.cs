using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Threading.Tasks;
namespace Sh7058;

/// Compares two D2UH003R ROMs by running their own code. The addresses are valid for this calibration only.
/// ERROR = something is broken (exceptions, checksums, changed code). NOTE = a difference in behavior that you have to judge yourself.
static class Verify
{
    internal sealed class Ctx
    {
        public readonly Machine M; byte[] ram; uint[] r, fr; uint fpscr; public readonly List<string> Faults = new();
        public Ctx(string rom, double ms, int adc = 0)
        {
            M = new Machine(rom); M.Cpu.OnFault = (v, pc, d) => { if (Faults.Count < 20) Faults.Add($"vector {v} pc={pc:X} {d}"); };
            for (int i = 0; i < 32; i++) M.Io.Adc[i] = (ushort)adc;
            M.RunMs(ms);
            ram = (byte[])M.Bus.Ram.Clone(); r = (uint[])M.Cpu.R.Clone(); fr = (uint[])M.Cpu.FR.Clone(); fpscr = M.Cpu.FPSCR;
        }
        /// From now on it starts from the same RAM as the other machine: only the ROM differs.
        public void ShareState(Ctx x) { ram = x.ram; r = x.r; fr = x.fr; fpscr = x.fpscr; }
        /// Restores RAM and registers to the state after start-up; the stack goes below the live program stack.
        public void Restore() { Array.Copy(ram, M.Bus.Ram, ram.Length); Array.Copy(r, M.Cpu.R, 16); Array.Copy(fr, M.Cpu.FR, 16); M.Cpu.SetFPSCR(fpscr); M.Cpu.IMask = 15; }
        public byte[] Ram => M.Bus.Ram;
        public byte B(uint a) => Ram[a & 0xFFFF];
        public void B(uint a, int v) => Ram[a & 0xFFFF] = (byte)v;
        public uint L(uint a) => (uint)(B(a) << 24 | B(a + 1) << 16 | B(a + 2) << 8 | B(a + 3));
        public float F(uint a) => BitConverter.UInt32BitsToSingle(L(a));
        public void F(uint a, float f) { uint v = BitConverter.SingleToUInt32Bits(f); for (int i = 0; i < 4; i++) B(a + (uint)i, (int)(v >> 24 - 8 * i)); }
        public float RomF(uint a) => BitConverter.UInt32BitsToSingle(M.Bus.R32(a));
        public uint Call(uint f, uint r4 = 0, float fr4 = 0, float fr5 = 0)
        {
            var c = M.Cpu; uint sp = c.R[15]; c.R[15] = sp - 0x40 & ~3u; c.R[4] = r4; c.FR[4] = BitConverter.SingleToUInt32Bits(fr4); c.FR[5] = BitConverter.SingleToUInt32Bits(fr5);
            if (!M.Call(f)) throw new Exception($"function {f:X} did not return (pc={c.PC:X})");
            c.R[15] = sp; return c.R[0];
        }
        public float Fr0 => BitConverter.UInt32BitsToSingle(M.Cpu.FR[0]);
    }

    static int bad; static void Say(bool ok, string s) { if (!ok) bad++; Console.WriteLine((ok ? "  OK    " : "  ERROR ") + s); }
    static void Tell(bool same, string s) => Console.WriteLine((same ? "  OK    " : "  NOTE  ") + s);

    public static int Run(string a, string b, double ms)
    {
        Console.WriteLine($"stock:    {a}\nmodified: {b}\n");
        var c = new Ctx[2]; Parallel.For(0, 2, i => c[i] = new Ctx(i == 0 ? a : b, ms)); var (o, m) = (c[0], c[1]);
        var d = Enumerable.Range(0, 0x100000).Where(i => o.M.Bus.Rom[i] != m.M.Bus.Rom[i]).ToList(); Console.WriteLine($"Different bytes: {d.Count}");
        var code = d.Where(i => i < 0x8B000 || i >= 0xBC800 && i < 0xC0000).ToList();
        Say(code.Count == 0, $"changes in the program code area: {(code.Count == 0 ? "none" : string.Join(" ", code.Take(20).Select(i => $"0x{i:X5}")))}");
        Boot(o, m, ms); Sums(o, m); m.ShareState(o); Pedal(o, m); Modes(o, m); Kickdown(o, m); Fuel(o, m); Lift(o, m); Fan(o, m); Dtc(o, m);
        Console.WriteLine(bad == 0 ? "\nRESULT: no errors" : $"\nRESULT: {bad} error(s)"); return bad == 0 ? 0 : 1;
    }

    static void Boot(Ctx o, Ctx m, double ms)
    {
        Console.WriteLine($"\n1. ECU start-up, {ms:F0} ms of ECU time");
        foreach (var (x, n) in new[] { (o, "stock"), (m, "modified") })
        {
            Say(x.Faults.Count == 0 && x.M.Resets == 0 && x.M.Io.WdtOverflows == 0 && x.M.Bus.Bad.Count == 0, $"{n}: exceptions {x.Faults.Count}, resets {x.M.Resets}, watchdog {x.M.Io.WdtOverflows}, accesses outside the map {x.M.Bus.Bad.Count}, instructions {x.M.Cpu.Instrs / 1e6:F1} M");
            foreach (var f in x.Faults.Take(3)) Console.WriteLine("         " + f);
        }
        Tell(o.M.Io.IrqCount.SequenceEqual(m.M.Io.IrqCount), "same interrupt counts in both ROMs");
    }

    static void Sums(Ctx o, Ctx m)
    {
        Console.WriteLine("\n2. Checksums computed by the ROM code itself (0x79A80 while running, 0x115DE at start-up)");
        foreach (var (x, n) in new[] { (o, "stock"), (m, "modified") })
        {
            var badA = new List<uint>(); var badB = new List<uint>();
            for (uint k = 0; k < 14; k++) { x.Restore(); if ((x.Call(0x79A80, k) & 0xFF) != 0) badA.Add(k); x.Restore(); x.B(0xFFFF6232, 0xEE); x.Call(0x115DE, k); if (x.B(0xFFFF6232) != 0) badB.Add(k); }
            Say(badA.Count == 0 && badB.Count == 0, $"{n}: blocks with a wrong sum: running [{string.Join(",", badA)}], start-up [{string.Join(",", badB)}]");
        }
        m.Restore(); m.M.Bus.Rom[0xDC700] ^= 1; var hit = Enumerable.Range(0, 14).Where(k => { m.Restore(); return (m.Call(0x79A80, (uint)k) & 0xFF) != 0; }).ToList(); m.M.Bus.Rom[0xDC700] ^= 1;
        Say(hit.SequenceEqual(new[] { 0, 7 }), $"cross-check: a flipped bit at 0xDC700 is detected in blocks [{string.Join(",", hit)}]");
    }

    static void Pedal(Ctx o, Ctx m)
    {
        Console.WriteLine("\n3. Accelerator pedal -> requested torque (Requested Torque A, B, C)");
        uint[] desc = { 0x90BE8, 0x90C04, 0x90C20 };
        // reference: plain bilinear interpolation in double precision, independent of the ROM code
        double Ref(Ctx x, uint ds, double p, double n)
        {
            var bus = x.M.Bus; uint X = bus.R32(ds + 4), Y = bus.R32(ds + 8), Z = bus.R32(ds + 12); double k = x.RomF(ds + 20), off = x.RomF(ds + 24);
            (int, double) Pos(uint ax, double v) { if (v <= x.RomF(ax)) return (0, 0); for (int i = 0; i < 19; i++) { double l = x.RomF(ax + 4 * (uint)i), h = x.RomF(ax + 4 * (uint)i + 4); if (v < h) return (i, (v - l) / (h - l)); } return (18, 1); }
            var (i, u) = Pos(X, p); var (j, w) = Pos(Y, n); double T(int r, int c) => bus.R16(Z + 2 * (uint)(r * 20 + c)) * k + off;
            return (T(j, i) * (1 - u) + T(j, i + 1) * u) * (1 - w) + (T(j + 1, i) * (1 - u) + T(j + 1, i + 1) * u) * w;
        }
        double err = 0; int pts = 0;
        for (int t = 0; t < 3; t++)
        {
            double lo = 0, hi = 0; string where = "-"; int falling = 0, fallingStock = 0;
            for (float n = 500; n <= 7000; n += 130)
            {
                float pa = -1, pb = -1;
                for (float p = 0; p <= 100; p += 0.5f)
                {
                    o.Restore(); o.Call(0x2160, desc[t], p, n); float a = o.Fr0; m.Restore(); m.Call(0x2160, desc[t], p, n); float b = m.Fr0; pts += 2;
                    err = Math.Max(err, Math.Max(Math.Abs(a - Ref(o, desc[t], p, n)), Math.Abs(b - Ref(m, desc[t], p, n))));
                    if (a > 1) { double g = b / a - 1; lo = Math.Min(lo, g); if (g > hi) { hi = g; where = $"{p:F1} % pedal, {n:F0} rpm"; } }
                    if (a < pa - 1e-3) fallingStock++; if (b < pb - 1e-3) falling++; pa = a; pb = b;
                }
            }
            Tell(lo == 0 && hi == 0, $"map {"ABC"[t]}: change from {lo * 100:F2} % to {hi * 100:+0.00;-0.00;0.00} % (largest at {where})");
            Tell(falling <= fallingStock, $"map {"ABC"[t]}: points where more pedal gives less torque: stock {fallingStock}, modified {falling}");
        }
        Say(err < 0.01, $"interpolation in the ROM agrees with an independent reference, largest difference {err:E1} units ({pts} points)");
        // the mode I limit (FFFF8240) is computed by 0xBE76C from the transmission state FFFF6488 and the counter FFFF6482; a steady state 4 is used here
        // whole function 0xBE100, result after mode selection (FFFF81D4), for each mode: 1 = S (map A), 2 = S# (map C), 3 = I (map B)
        foreach (var (mode, name) in new[] { (1, "S"), (2, "S#"), (3, "I") })
        {
            int diff = 0, tot = 0, mapErr = 0; double lo = 0, hi = 0; uint ds = desc[mode == 1 ? 0 : mode == 2 ? 2 : 1];
            foreach (float n in new[] { 700f, 1000, 1500, 2200, 3000, 3600, 4500, 6500 }) foreach (float v in new[] { 0f, 30, 90, 140 }) for (float p = 0; p <= 100; p += 2.5f)
            {
                var q = new float[2]; int k = 0;
                foreach (var x in new[] { o, m }) { x.Restore(); x.B(0xFFFF659B, mode); x.F(0xFFFF6B04, p); x.F(0xFFFF6C24, n); x.F(0xFFFF6BDC, v); Cap(x); for (int i = 0; i < 5; i++) x.Call(0xBE100); q[k++] = x.F(0xFFFF81D4); }
                tot++; if (p > 30 && Math.Abs(q[0] - (mode == 3 ? Math.Min(Ref(o, ds, p, n), 250) : Ref(o, ds, p, n))) > 0.01) mapErr++;
                if (q[0] == q[1]) continue; diff++; double g = q[0] > 1 ? q[1] / q[0] - 1 : 0; lo = Math.Min(lo, g); hi = Math.Max(hi, g);
            }
            Tell(diff == 0, $"whole function 0xBE100, mode {name}: different result in {diff} of {tot} points, from {lo * 100:F1} % to {hi * 100:F1} %");
            if (mapErr > 0) Tell(false, $"mode {name}: {mapErr} stock points do not follow the expected map (is the first file a stock ROM?)");
        }
    }

    static void Cap(Ctx x) { x.B(0xFFFF6488, 4); x.B(0xFFFF6482, 4); x.B(0xFFFF6BC2, x.B(0xFFFF6BC2) & 0xFE); for (int i = 0; i < 60; i++) x.Call(0xBE76C); }

    /// SI-DRIVE mode (FFFF659B: 1 = S, 2 = S#, 3 = I) -> torque -> throttle angle with the pedal to the floor, and the enrichment caused by the pedal.
    static void Modes(Ctx o, Ctx m)
    {
        Console.WriteLine("\n4. Pedal to the floor in each SI-DRIVE mode: rpm:torque/throttle %/lambda requested by the pedal");
        foreach (var (mode, name) in new[] { (1, "S "), (2, "S#"), (3, "I ") })
        {
            var line = new[] { "", "" }; bool less = false;
            foreach (float n in new[] { 2000f, 2400, 2800, 3200, 3600, 4000, 4800, 5600, 6400 })
            {
                var th = new float[2]; int k = 0;
                foreach (var x in new[] { o, m })
                {
                    x.Restore(); x.B(0xFFFF659B, mode); x.F(0xFFFF6B04, 100); x.F(0xFFFF6C24, n); x.F(0xFFFF6BF0, n); x.F(0xFFFF6BDC, 80); Cap(x);
                    for (int i = 0; i < 40; i++) { x.Call(0xBE100); x.F(0xFFFF81B8, x.F(0xFFFF81D4)); x.Call(0xBE988); }
                    float tq = x.F(0xFFFF81D4); x.B(0xFFFF68AB, x.B(0xFFFF68AB) | 0x10); x.Call(0x34D44); float lam = 1 / (1 + x.F(0xFFFF786C));
                    x.Call(0x2160, 0x90BB0, tq, n); th[k] = x.Fr0 / 0.84f; line[k++] += $"  {n:F0}:{tq:F0}/{x.Fr0 / 0.84f:F0}/{lam:F2}";
                }
                if (th[1] < th[0] - 0.01f) less = true;
            }
            Console.WriteLine($"  {name} stock   {line[0]}\n     modified{line[1]}"); Tell(!less, $"mode {name.Trim()}: " + (less ? "the throttle opens less than stock in at least one point" : "the throttle never opens less than stock"));
        }
    }

    /// Mode I, pedal to the floor, 3650 rpm: the transmission leaves state 4 for 0.4 s and returns (kickdown). 125 cycles = 1 s.
    static void Kickdown(Ctx o, Ctx m)
    {
        Console.WriteLine("\n5. Mode I, pedal to the floor, 3650 rpm, short change of the transmission state: throttle % by cycle");
        foreach (var (x, name) in new[] { (o, "stock   "), (m, "modified") })
        {
            x.Restore(); x.B(0xFFFF659B, 3); x.F(0xFFFF6B04, 100); x.F(0xFFFF6C24, 3650); x.F(0xFFFF6BDC, 85); Cap(x);
            var line = ""; float min = 999, max = 0; int cnt = 1000;
            for (int i = 0; i <= 350; i++)
            {
                bool four = i < 50 || i >= 100; if (i == 50 || i == 100) cnt = 0; else cnt++;
                x.B(0xFFFF6488, four ? 4 : 0); x.B(0xFFFF6482, cnt >> 8); x.B(0xFFFF6483, cnt); x.Call(0xBE76C); x.Call(0xBE100); float tq = x.F(0xFFFF81D4);
                x.Call(0x2160, 0x90BB0, tq, 3650); float th = x.Fr0 / 0.84f; min = Math.Min(min, th); max = Math.Max(max, th); if (i % 25 == 0) line += $" {i}:{th:F0}";
            }
            Console.WriteLine($"  {name}{line}"); Console.WriteLine($"           throttle varies by {max - min:F1} %");
        }
    }

    static void Fuel(Ctx o, Ctx m)
    {
        Console.WriteLine("\n6. Open loop enrichment (Primary Open Loop Fueling A and B, code 0x2160 / 0x20AC)");
        int leaner = 0, richer = 0, ba = 0; float max = 0;
        for (float n = 1000; n <= 7000; n += 100) for (float l = 0.2f; l <= 2; l += 0.05f)
        {
            float V(Ctx x, uint d) { x.Restore(); x.Call(0x2160, d, l, n); return x.Fr0; }
            float ao = V(o, 0x8FA90), bo = V(o, 0x8FAAC), am = V(m, 0x8FA90), bm = V(m, 0x8FAAC); max = Math.Max(max, Math.Max(am, bm));
            if (am < ao - 1e-4 || bm < bo - 1e-4) leaner++; if (am > ao + 1e-4 || bm > bo + 1e-4) richer++; if (am < bm - 1e-4) ba++;
        }
        int hot = 0; for (float n = 1000; n <= 7000; n += 100) { o.Restore(); o.Call(0x20AC, 0x8FA38, n); float a = o.Fr0; m.Restore(); m.Call(0x20AC, 0x8FA38, n); if (m.Fr0 < a - 1e-5) hot++; }
        Tell(leaner == 0, $"points leaner than stock: {leaner}; richer: {richer}; richest target lambda {1 / (1 + max):F3}"); Tell(hot == 0, $"points leaner than stock in the high coolant temperature table: {hot}");
        Tell(ba == 0, $"points where map A (used after knock) is leaner than map B: {ba}");
    }

    /// Valve lift: throttle at 79 deg (full), 20 and 12 deg, engine speed rising; FFFF8A93 = requested lift (1 low, 3 high). Code 0x57378 + 0x5767A.
    static void Lift(Ctx o, Ctx m)
    {
        Console.WriteLine("\n7. Switch to high valve lift as engine speed rises");
        foreach (float oil in new[] { 30f, 80, 110, 120 })
        {
            var s = new[] { "", "" }; int k = 0;
            foreach (var x in new[] { o, m })
            {
                foreach (float th in new[] { 79f, 20, 12 })
                {
                    x.Restore(); x.B(0xFFFF7154, x.B(0xFFFF7154) & 0x7F); x.B(0xFFFF8F11, x.B(0xFFFF8F11) & 0xFD); x.B(0xFFFF8F14, x.B(0xFFFF8F14) & 0x7F); x.B(0xFFFF6E0C, 0xFF); x.B(0xFFFF6E0D, 0xFF); x.B(0xFFFF8A92, 1); x.B(0xFFFF8A93, 1); x.B(0xFFFF6B36, 0); x.B(0xFFFF828C, 0); x.B(0xFFFF8A9B, 0); x.B(0xFFFF3308, 1); x.B(0xFFFF8A90, 0); x.B(0xFFFF8A91, 0); x.B(0xFFFF8AB2, 0); x.F(0xFFFF6BDC, 80); x.F(0xFFFF6970, th); float hit = 0;
                    for (float n = 1000; n <= 4500 && hit == 0; n += 10) { x.F(0xFFFF6BB0, oil); x.F(0xFFFF6BF0, n); x.Call(0x57378); x.Call(0x5767A); x.B(0xFFFF8A92, x.B(0xFFFF8A93)); if (x.B(0xFFFF8A93) == 3) hit = n; }
                    s[k] += $"  throttle {th:F0} deg: {(hit == 0 ? "never" : $"{hit:F0} rpm")} (state {x.B(0xFFFF8AB0)})";
                }
                k++;
            }
            Console.WriteLine($"  oil {oil:F0} C:{s[0]}"); Tell(s[0] == s[1], s[0] == s[1] ? "modified ROM behaves the same" : "modified:" + s[1]);
        }
    }

    static void Fan(Ctx o, Ctx m)
    {
        Console.WriteLine("\n8. Radiator fans: coolant temperature sweep 85 -> 108 -> 85 C, code 0x50AAA + 0x507F0");
        foreach (var (x, n) in new[] { (o, "stock   "), (m, "modified") }) foreach (int set in new[] { 0, 1, 2, 3 })
        {
            x.Restore(); x.B(0xFFFF6E5C, set == 0 ? x.B(0xFFFF6E5C) | 0x80 : x.B(0xFFFF6E5C) & 0x7F); x.B(0xFFFF65DA, set >= 2 ? 1 : 0); x.B(0xFFFF633A, set == 3 ? 1 : 0); x.F(0xFFFF6BDC, 0); x.B(0xFFFF8837, 0);
            x.B(0xFFFF8F10, x.B(0xFFFF8F10) & 0x3F); x.B(0xFFFF6BC3, x.B(0xFFFF6BC3) & 0x7F);   // no sensor faults, no air conditioning
            int last = 0, lastMode = -1; var duty = new float[461]; var s = new List<string>(); var modes = new List<string>();
            for (int k = 0; k <= 460; k++)
            {
                float t = k <= 230 ? 85 + k * 0.1f : 108 - (k - 230) * 0.1f; x.F(0xFFFF69FC, t); x.Call(0x50AAA); int l = x.B(0xFFFF8837);
                x.Call(0x507F0); int mode = x.B(0xFFFF8822); x.Call(0x50E54); duty[k] = x.F(0xFFFF8800);
                if (l != last) { s.Add($"{last}->{l} at {t:F1}"); last = l; }
                if (mode != lastMode) { modes.Add($"{mode}@{t:F1}"); lastMode = mode; }
            }
            Console.WriteLine($"  {n} set {"ABCD"[set]}: stage {string.Join(", ", s)} | mode {string.Join(" ", modes)}");
            if (set == 0) Console.WriteLine($"              duty while heating: {string.Join(", ", new[] { 90, 92, 93, 94, 95, 97, 98, 100, 101, 102, 103 }.Select(t => $"{t} C = {duty[(t - 85) * 10 + 1]:F0} %"))}");
        }
    }

    static void Dtc(Ctx o, Ctx m)
    {
        Console.WriteLine("\n9. Trouble codes: each of the 213 faults is reported through function 0x81BEA");
        const uint flags = 0x8BDF8, rec = 0x8BED0; int same = 0; var blocked = new List<string>(); int on = Enumerable.Range(0, 0xD5).Count(i => o.M.Bus.Rom[flags + i] == 1); var odd = new List<string>();
        int Delta(Ctx x, uint i, out string sig)
        {
            x.Restore(); x.B(0xFFFFA740, 0); var before = (byte[])x.Ram.Clone(); int lo = (int)((x.M.Cpu.R[15] - 0x400) & 0xFFFF); x.Call(0x81BEA, i);
            var l = new List<int>(); for (int k = 0; k < 0xC000; k++) if (before[k] != x.Ram[k] && !(k >= lo && k < lo + 0x400)) l.Add(k);
            sig = string.Join(" ", l.Select(k => $"{k:X4}={x.Ram[k]:X2}")); return l.Count;
        }
        int act = 0;
        for (uint i = 0; i < 0xD5; i++)
        {
            int a = Delta(o, i, out var sa), b = Delta(m, i, out var sb); string code = $"P{o.M.Bus.R16(rec + 20 * i + 4):X4}"; if (a > 0) act++;
            if (sa == sb) same++; else if (b == 0 && m.M.Bus.Rom[flags + i] == 0 && o.M.Bus.Rom[flags + i] == 1) blocked.Add(code); else { odd.Add(code); if (odd.Count <= 3) Console.WriteLine($"       {code}: {sa} | {sb}"); }
        }
        Console.WriteLine($"       enabled in the stock ROM: {on}, of which {act} react"); Say(odd.Count == 0, $"same reaction: {same}; disabled in the modified ROM: {(blocked.Count == 0 ? "none" : string.Join(" ", blocked))}; other differences: {(odd.Count == 0 ? "none" : string.Join(" ", odd))}");
    }
}
