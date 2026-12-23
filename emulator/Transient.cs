using System; using System.Collections.Generic; using System.IO; using System.Linq;
namespace Sh7058;

/// A run over time: the whole program with its own task schedule and a turning crankshaft, while the sensors follow a file.
/// cams=LIMIT,RATE: the actual cam angle (8B6C, 8B70) follows the target (8C28, 8C2C), up to the limit [deg], at the given rate [deg/s].
/// valve=LIMIT,K[,HOLD]: the cam angle results from the valve duty computed by the ROM (8BC8, bank 2): rate = K * (duty - HOLD) [deg/s], stops at 0 and LIMIT.
/// File: line 1 = RAM variables (hex address, suffix b = byte) after the time [ms] and rpm columns; then values, interpolated in between.
static class Transient
{
    const string Wheel = "111111111111100100111111111111111100";
    public static int Run(string rom, string input, string output, string[] watch)
    {
        double cap = 0, rate = 0; var w0 = watch.FirstOrDefault(x => x.StartsWith("cams=")); if (w0 != null) { var q = w0[5..].Split(','); cap = double.Parse(q[0]); rate = double.Parse(q[1]) / 1000; watch = watch.Where(x => x != w0).ToArray(); }
        var z0 = watch.FirstOrDefault(x => x.StartsWith("valve=")); double[] valve = null; if (z0 != null) { valve = z0[6..].Split(',').Select(double.Parse).ToArray(); watch = watch.Where(x => x != z0).ToArray(); }
        var cam = new double[2];
        var L = File.ReadAllLines(input).Where(l => l.Length > 0).Select(l => l.Split(' ', StringSplitOptions.RemoveEmptyEntries)).ToArray();
        var names = L[0].Skip(2).ToArray(); var D = L.Skip(1).Select(l => l.Select(double.Parse).ToArray()).ToArray();
        var m = new Machine(rom); int faults = 0; m.Cpu.OnFault = (v, pc, d) => { if (faults++ < 5) Console.WriteLine($"  exception v{v} pc={pc:X} {d}"); };
        for (int i = 0; i < 32; i++) m.Io.Adc[i] = 512;

        void Put(uint a, double v, bool b)
        {
            uint r = a & 0xFFFF; if (b) { m.Bus.Ram[r] = (byte)Math.Round(v); m.Bus.Pinned[r] = true; return; }
            uint x = BitConverter.SingleToUInt32Bits((float)v); for (int i = 0; i < 4; i++) { m.Bus.Ram[r + i] = (byte)(x >> 24 - 8 * i); m.Bus.Pinned[r + i] = true; }
        }
        int row = 0; double[] At(double t) { while (row < D.Length - 2 && D[row + 1][0] <= t) row++; var (a, b) = (D[row], D[Math.Min(row + 1, D.Length - 1)]); double f = b[0] > a[0] ? Math.Clamp((t - a[0]) / (b[0] - a[0]), 0, 1) : 0; return a.Select((x, i) => x + (b[i] - x) * f).ToArray(); }
        var w = new List<string> { "ms rpm " + string.Join(" ", watch) }; double tooth = 0, next = 0; int k = 0;
        for (double t = 0; t <= D[^1][0]; t += 1)
        {
            var v = At(t); for (int i = 0; i < names.Length; i++) { bool b = names[i].EndsWith('b') && names[i].Length == 9; Put(Convert.ToUInt32(names[i][..8], 16), v[i + 2], b); }
            if (rate > 0) for (uint i = 0; i < 2; i++) { double z = Math.Clamp(BitConverter.UInt32BitsToSingle(m.Bus.R32(0xFFFF8C28 + 4 * i)), 0, cap); cam[i] += Math.Clamp(z - cam[i], -rate, rate); Put(0xFFFF8B6C + 4 * i, cam[i], false); }
            if (valve != null) { double q = BitConverter.UInt32BitsToSingle(m.Bus.R32(0xFFFF8BC8)), hold = valve.Length > 2 ? valve[2] : 40; cam[0] = cam[1] = Math.Clamp(cam[1] + valve[1] * (q - hold) / 1000, 0, valve[0]); Put(0xFFFF8B6C, cam[0], false); Put(0xFFFF8B70, cam[1], false); }
            double end = t + 1;
            while (tooth < end) { m.RunUntil((long)(tooth * Machine.Hz / 1000)); if (Wheel[k % 36] == '1') m.Io.CrankEdge(); if (k % 12 == 5) for (int i = 0; i < 3; i++) m.Io.Capture0(i); k++; tooth += 60000 / Math.Max(v[1], 100) / 36; }
            m.RunUntil((long)(end * Machine.Hz / 1000));
            if (end < next) continue; next = end + 9;
            w.Add($"{end:F0} {v[1]:F0} " + string.Join(" ", watch.Select(x => { uint a = Convert.ToUInt32(x[..8], 16); return x.Length == 8 ? BitConverter.UInt32BitsToSingle(m.Bus.R32(a)).ToString("G6") : x[8] == 'b' ? m.Bus.R8(a).ToString() : m.Bus.R16(a).ToString(); })));
        }
        File.WriteAllLines(output, w);
        Console.WriteLine($"{Path.GetFileNameWithoutExtension(rom)}: exceptions={faults} resets={m.Resets} watchdog={m.Io.WdtOverflows} outside map={m.Bus.Bad.Count}"); return faults + m.Resets;
    }
}
