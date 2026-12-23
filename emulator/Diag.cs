using System; using System.Collections.Generic; using System.Linq;
namespace Sh7058;

/// OBD port of the emulated car: ISO-TP (ISO 15765-2) on the tester side, requests 7E0, replies 7E8.
/// diag <rom> <request hex> [...]   for example: diag rom.bin 0100 "A800 00000E 00000F"
sealed class Diag
{
    public readonly Machine M; public int Faults, Ch = -1; public int Id = 0x7E0;
    readonly Queue<byte[]> rx = new(); readonly HashSet<int> other = new();
    double tooth; int k; public double Rpm = 0;
    const string Wheel = "111111111111100100111111111111111100";
    public Diag(string rom)
    {
        M = new Machine(rom); M.Cpu.OnFault = (v, pc, d) => { if (Faults++ < 5) Console.WriteLine($"  exception v{v} pc={pc:X} {d}"); };
        for (int i = 0; i < 32; i++) M.Io.Adc[i] = 512;
        M.Io.CanTx = f => { if (f.Id == 0x7E8 && !f.Ext) { Ch = f.Ch; rx.Enqueue(f.Data.Take(f.Dlc).ToArray()); } else other.Add(f.Id); };
    }
    /// Runs the program for the given time; turns the crankshaft when Rpm > 0.
    public void Run(double ms)
    {
        double end = M.Ms + ms;
        if (Rpm > 0) { if (tooth < M.Ms) tooth = M.Ms; while (tooth < end) { M.RunUntil((long)(tooth * Machine.Hz / 1000)); if (Wheel[k % 36] == '1') M.Io.CrankEdge(); if (k % 12 == 5) for (int i = 0; i < 3; i++) M.Io.Capture0(i); k++; tooth += 60000 / Rpm / 36; } }
        M.RunUntil((long)(end * Machine.Hz / 1000));
    }
    bool Send(byte[] f) { var d = new byte[8]; f.CopyTo(d, 0); bool ok = false; for (int c = 0; c < 2; c++) if (Ch < 0 || Ch == c) ok |= M.Io.CanRx(c, Id, d); return ok; }
    byte[] Frame(double ms) { double end = M.Ms + ms; while (rx.Count == 0 && M.Ms < end) Run(0.5); return rx.Count > 0 ? rx.Dequeue() : null; }
    /// One request; null = no reply.
    public byte[] Ask(byte[] q, double ms = 200)
    {
        rx.Clear();
        if (q.Length < 8) Send(new[] { (byte)q.Length }.Concat(q).ToArray());
        else
        {
            Send(new[] { (byte)(0x10 | q.Length >> 8), (byte)q.Length }.Concat(q.Take(6)).ToArray());
            var fc = Frame(ms); if (fc == null || fc[0] >> 4 != 3) return null;
            for (int p = 6, n = 1; p < q.Length; p += 7, n++) { Send(new[] { (byte)(0x20 | n & 15) }.Concat(q.Skip(p).Take(7)).ToArray()); Run(Math.Max(1, (int)fc[2])); }
        }
        for (; ; )
        {
            var f = Frame(ms); if (f == null) return null; int t = f[0] >> 4;
            if (t == 0) { var r = f.Skip(1).Take(f[0] & 15).ToArray(); if (r.Length == 3 && r[0] == 0x7F && r[2] == 0x78) continue; return r; }
            if (t != 1) continue;
            int len = (f[0] & 15) << 8 | f[1]; var o = new List<byte>(f.Skip(2)); Send(new byte[] { 0x30, 0, 0 });
            while (o.Count < len) { f = Frame(ms); if (f == null) return null; o.AddRange(f.Skip(1)); }
            return o.Take(len).ToArray();
        }
    }
    /// Finds the addresses accepted by A8: diagscan <rom> <from hex> <to hex> <step hex>
    public static int Scan(string rom, uint lo, uint hi, uint step)
    {
        var d = new Diag(rom); d.Run(1500); long ok = 0, n = 0, silent = 0; uint start = 0, last = 0; bool on = false;
        void Flush() { if (on) Console.WriteLine($"accepts {start:X6}-{last:X6}"); on = false; }
        for (uint a = lo; a <= hi; a += step)
        {
            var r = d.Ask(new byte[] { 0xA8, 0, (byte)(a >> 16), (byte)(a >> 8), (byte)a }, 30); n++; if (r == null) silent++;
            if (r != null && r[0] == 0xE8) { ok++; if (!on) { start = a; on = true; } last = a; } else Flush();
        }
        Flush(); Console.WriteLine($"{lo:X6}-{hi:X6} step {step:X}: requests {n}, accepted {ok}, no reply {silent}"); return 0;
    }
    /// Emulated car on a TCP port, for testing loggers: diagserver <rom> <port> [FFFFxxxx=value | FFFFxxxxb=byte ...]
    /// Frame in both directions: 2 length bytes + data; length 0 = no reply. The given variables are pinned.
    public static int Server(string rom, int port, string[] pins)
    {
        var d = new Diag(rom) { Rpm = 3000 };
        foreach (var x in pins) { var p = x.Split('='); uint a = Convert.ToUInt32(p[0][..8], 16) & 0xFFFF; var b = p[0].Length > 8 ? new[] { (byte)double.Parse(p[1]) } : BitConverter.GetBytes((float)double.Parse(p[1])).Reverse().ToArray(); for (int i = 0; i < b.Length; i++) { d.M.Bus.Ram[a + i] = b[i]; d.M.Bus.Pinned[a + i] = true; } }
        d.Run(1000); var l = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, port); l.Start(); Console.WriteLine("ready " + port);
        for (; ; )
        {
            using var c = l.AcceptTcpClient(); c.NoDelay = true; var s = c.GetStream(); var h = new byte[2];
            try { for (; ; ) { s.ReadExactly(h); int n = h[0] << 8 | h[1]; if (n == 0) return d.Faults + d.M.Resets; var q = new byte[n]; s.ReadExactly(q); var r = d.Ask(q) ?? Array.Empty<byte>(); if (r.Length == 0) Console.WriteLine($"no reply to {Convert.ToHexString(q)} t={d.M.Ms:F0} exceptions={d.Faults} resets={d.M.Resets}"); s.Write(new[] { (byte)(r.Length >> 8), (byte)r.Length }.Concat(r).ToArray()); } }
            catch (System.IO.IOException) { }
        }
    }
    public static int RunCli(string rom, string[] ask)
    {
        var d = new Diag(rom); d.Run(1500); Console.WriteLine("other frames from the ECU: " + string.Join(" ", d.other.OrderBy(x => x).Select(x => x.ToString("X3"))));
        foreach (var s in ask)
        {
            var q = Convert.FromHexString(s.Replace(" ", "")); double t = d.M.Ms; var r = d.Ask(q);
            Console.WriteLine($"{s,-34} -> {(r == null ? "(no reply)" : Convert.ToHexString(r))}   [{d.M.Ms - t:F1} ms, channel {d.Ch}]");
        }
        Console.WriteLine($"exceptions={d.Faults} resets={d.M.Resets}"); return d.Faults + d.M.Resets;
    }
}
