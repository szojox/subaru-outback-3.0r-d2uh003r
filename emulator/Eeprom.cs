using System; using System.Collections.Generic; using System.Linq; using System.Text;
namespace Sh7058;

/// Virtual 93C66 (256 words of 16 bits) on SCI3 with chip select F76C bit 3, and a test of the whole way to it over CAN.
/// EMULATOR ONLY. Nothing here talks to a real ECU.
sealed class Eeprom
{
    public readonly ushort[] Words = new ushort[256]; public readonly SortedSet<int> Read = new(); public int Writes, Refused;
    readonly Machine m; readonly List<byte> frame = new(); bool writeEnabled; double last;
    public Eeprom(Machine machine) { m = machine; m.Io.SciTx = Transfer; }
    int Transfer(int ch, int b)
    {
        if (ch != 3) return -1;
        if ((m.Io.Read16(0xF76C) & 8) == 0) { frame.Clear(); return 0xFF; }
        if (m.Ms - last > 0.05) frame.Clear(); last = m.Ms; frame.Add((byte)b);
        if (frame.Count < 2) return 0xFF;
        int op = frame[0] & 7, addr = frame[1], n = frame.Count;                   // start bit and two bits of command, then the address
        if (op == 6) { if (n == 3) { Read.Add(addr); return Words[addr] >> 8; } if (n == 4) { frame.Clear(); return Words[addr] & 0xFF; } return 0xFF; }
        if (op == 5) { if (n == 4) { if (writeEnabled) { Words[addr] = (ushort)(frame[2] << 8 | frame[3]); Writes++; } else Refused++; frame.Clear(); } return 0xFF; }
        if (op == 4) { if (addr >> 6 == 3) writeEnabled = true; else if (addr >> 6 == 0) writeEnabled = false; }
        frame.Clear(); return 0xFF;
    }

    // The factory loader wants a seed/key exchange and a scrambled program. The method and the numbers are public, from FastECU (GPL-3.0).
    static readonly byte[] Table = { 5, 6, 7, 1, 9, 0xC, 0xD, 8, 0xA, 0xD, 2, 0xB, 0xF, 4, 0, 3, 0xB, 4, 6, 0, 0xF, 2, 0xD, 9, 5, 0xC, 1, 0xA, 3, 0xD, 0xE, 8 };
    static readonly int[] SeedKey = { 0x78B1, 0x4625, 0x201C, 0x9EA5, 0xAD6B, 0x35F4, 0xFD21, 0x5E71, 0xB046, 0x7F4A, 0x4B75, 0x93F9, 0x1895, 0x8961, 0x3ECC, 0x862B }, ProgramKey = { 0xC85B, 0x32C0, 0xE282, 0x92A0 };
    static uint Scramble(uint s, IEnumerable<int> keys)
    {
        foreach (var k in keys)
        {
            uint lo = s & 0xFFFF, hi = s >> 16, x = lo ^ (uint)k, e = 0; x += x << 16;
            for (int n = 0; n < 4; n++) e += (uint)Table[(x >> (n * 4)) & 0x1F] << (n * 4);
            e = ((e >> 3) + (e << 13)) & 0xFFFF; s = ((e ^ hi) & 0xFFFF) + (lo << 16);
        }
        return (s >> 16) + (s << 16);
    }
    static uint Get(byte[] b, int i) => (uint)(b[i] << 24 | b[i + 1] << 16 | b[i + 2] << 8 | b[i + 3]);
    static byte[] Bytes(uint v) => new[] { (byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v };

    /// Test program for RAM at FFFF3000: reads all words to FFFF5000, writes 0x1234 to word FE, reads all words again, then leaves a mark at FFFF5400.
    /// It uses the EEPROM functions that are already in the ROM.
    static byte[] TestProgram()
    {
        var c = new List<ushort>(); var lits = new List<(int at, int reg, uint v)>();
        void Lit(int reg, uint v) { lits.Add((c.Count, reg, v)); c.Add(0); }
        void Op(params int[] x) { foreach (var y in x) c.Add((ushort)y); }
        Lit(0, 0xF0); Op(0x400E); Lit(8, 0x10ED8); Lit(9, 0x10A94); Lit(10, 0xFFFF5000); Op(0xEB00); Lit(12, 0x100);           // interrupts off, r8 = build command, r9 = read word
        void ReadAll() { int top = c.Count; Op(0xE400, 0x65B3, 0x480B, 0x0009, 0x490B, 0x6403, 0x2A01, 0x7A02, 0x7B01, 0x3BC3); Op(0x8B00 | (top - (c.Count + 2) & 0xFF)); }
        void Command(int op, uint addr, uint data, uint fn) { Op(0xE400 | op); Lit(5, addr); Lit(6, data); Op(0x480B, 0x0009); Lit(1, fn); Op(0x410B, 0x6403); }
        ReadAll();
        Command(1, 0, 0, 0x10ADA); Command(2, 0xFE, 0x1234, 0x10B18); Lit(0, 60000); Op(0x4010, 0x8BFD); Command(4, 0, 0, 0x10ADA);      // write enable, write, wait, write disable
        Op(0xEB00); ReadAll(); Lit(1, 0xFFFF5400); Lit(0, 0xC0DEC0DE); Op(0x2102, 0xAFFE, 0x0009);
        if ((c.Count & 1) != 0) c.Add(9); int pool = c.Count, k = 0;
        foreach (var l in lits) { c[l.at] = (ushort)(0xD000 | l.reg << 8 | ((pool + k * 2) * 2 - (l.at * 2 + 4 & ~3)) / 4); c.Add((ushort)(l.v >> 16)); c.Add((ushort)l.v); k++; }
        return c.SelectMany(w => new[] { (byte)(w >> 8), (byte)w }).ToArray();
    }

    public static int Test(string rom)
    {
        int errors = 0; void Check(string what, bool ok) { if (!ok) errors++; Console.WriteLine((ok ? "ok     " : "ERROR  ") + what); }
        Console.WriteLine("Emulator only. This is a test of the program in the ROM with a virtual EEPROM, not a tool for a car.");
        var d = new Diag(rom); var e = new Eeprom(d.M); var random = new Random(7); for (int i = 0; i < 256; i++) e.Words[i] = (ushort)random.Next(65536);
        const string vin = "TESTVIN0123456789\0"; for (int k = 0; k < 3; k++) for (int i = 0; i < 9; i++) e.Words[0x18 + k * 9 + i] = (ushort)(vin[2 * i] << 8 | vin[2 * i + 1]);
        d.Run(1500); Console.WriteLine($"start-up reads {e.Read.Count} different words: {string.Join(" ", e.Read.Select(x => x.ToString("X2")))}");
        var r = d.Ask(new byte[] { 9, 2 }); Check("the VIN from the EEPROM comes back over OBD 09 02", r != null && Encoding.ASCII.GetString(r).Contains(vin.TrimEnd('\0')));
        var scan = d.Ask(new byte[] { 0xA8, 0, 0, 0x03, 0x50 }); Check("SSM A8 refuses addresses above 34F", scan == null || scan[0] == 0x7F);

        d = new Diag(rom); e = new Eeprom(d.M); for (int i = 0; i < 256; i++) e.Words[i] = (ushort)random.Next(65536); d.Run(1500); e.Read.Clear(); e.Writes = 0; var before = e.Words.ToArray();
        byte[] Ask(string h, double ms = 300) => d.Ask(Convert.FromHexString(h), ms);
        bool Starts(byte[] x, string h) => x != null && Convert.ToHexString(x).StartsWith(h);
        Check("10 43 programming session", Starts(Ask("1043"), "5043"));
        r = Ask("2701"); Check("27 01 seed", Starts(r, "6701") && r.Length >= 6); if (errors > 0) return errors;
        Check("27 02 key accepted", Starts(Ask("2702" + Convert.ToHexString(Bytes(Scramble(Get(r, 2), SeedKey.Reverse())))), "6702"));
        Ask("1042"); var code = TestProgram().ToList(); while (code.Count % 128 != 124) code.Add(0);
        uint sum = 0; for (int i = 0; i < code.Count; i += 4) sum += Get(code.ToArray(), i); code.AddRange(Bytes(0x5AA5A55A - sum));      // the loader starts only a program whose words add up to 5AA5A55A
        var sent = new List<byte>(); var plain = code.ToArray(); for (int i = 0; i < plain.Length; i += 4) sent.AddRange(Bytes(Scramble(Get(plain, i), ProgramKey)));
        Check("34 download to RAM FFFF3000 accepted", Starts(Ask($"340433FF3000{plain.Length:X6}", 1000), "74"));
        bool all = true; for (int i = 0; i < sent.Count; i += 128) { var x = d.Ask(new byte[] { 0xB6, 0xFF, (byte)(0x3000 + i >> 8), (byte)i }.Concat(sent.Skip(i).Take(128)).ToArray(), 1000); all &= x != null && x[0] == 0xF6; }
        Check($"B6 data blocks ({sent.Count / 128})", all); Check("RAM holds the plain program", d.M.Bus.Ram.Skip(0x3000).Take(plain.Length).SequenceEqual(plain));
        Check("37 end of download", Starts(Ask("37", 1000), "77")); Check("31 01 02 02 02 start the program", Starts(Ask("3101020202", 1000), "7101")); d.Run(2500);
        var ram = d.M.Bus.Ram; ushort At(int i) => (ushort)(ram[i] << 8 | ram[i + 1]);
        Check("the program in RAM ran to its end", Get(ram, 0x5400) == 0xC0DEC0DE);
        Check("256 of 256 words read without a difference", e.Read.Count == 256 && Enumerable.Range(0, 256).All(i => At(0x5000 + 2 * i) == before[i]));
        Check("one word written, all others unchanged", e.Writes == 1 && e.Refused == 0 && e.Words[0xFE] == 0x1234 && Enumerable.Range(0, 256).All(i => i == 0xFE || e.Words[i] == before[i]));
        Check("the second read shows the new word", Enumerable.Range(0, 256).All(i => At(0x5200 + 2 * i) == e.Words[i])); Check("no exceptions and no resets", d.Faults == 0 && d.M.Resets == 0);
        Console.WriteLine(errors == 0 ? "all checks passed" : errors + " errors"); return errors;
    }
}
