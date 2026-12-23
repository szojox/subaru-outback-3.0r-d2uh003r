using System; using System.Collections.Generic; using System.IO; using System.Text;
namespace Sh7058;

/// Generates random single-instruction tests to compare with an external reference.
static class SelfTest
{
    public const uint Code = 0xFFFF1000, Data = 0xFFFF2000;
    static byte Pat(int i) => (byte)((uint)(i * 2654435761L >> 13) ^ (uint)i * 37);

    public static void Vectors(string path, int per, int seed)
    {
        var rnd = new Random(seed); var rom = new byte[0x100000]; var m = new Machine(rom); var c = m.Cpu; var w = new StringBuilder(); int n = 0;
        uint[] special = { 0, 1, 2, 0x7FFFFFFF, 0x80000000, 0xFFFFFFFF, 0x7FFF, 0x8000, 0xFFFF8000, 0x80, 0xFF, 0x10000 };
        uint Val() => rnd.Next(3) == 0 ? special[rnd.Next(special.Length)] : (uint)rnd.NextInt64(0x100000000);
        foreach (var (mask, val, kind) in Forms())
            for (int k = 0; k < per; k++)
            {
                uint op = val | (uint)rnd.Next(0x10000) & ~mask & 0xFFFF;
                uint rn = op >> 8 & 15, rm = op >> 4 & 15;
                for (int i = 0; i < 16; i++) c.R[i] = Val();
                bool mem = kind != 'r';
                if (mem)
                {
                    uint sz = kind == 'b' ? 1u : kind == 'w' ? 2u : 4u;
                    for (int i = 1; i < 16; i++) c.R[i] = Data + 0x200 + (uint)rnd.Next(64) * 4;
                    c.R[0] = kind == 'z' ? Data + 0x200 : (uint)rnd.Next(-16, 16) * 4;         // R0 as the index
                    if (sz == 4 && (op & 0xF000) is 0x1000 or 0x5000) { }
                    // random data to store when the source register is not an address
                    if (kind == 's') { }
                }
                c.GBR = Data + 0x100; c.PR = Val(); c.MACH = Val(); c.MACL = Val(); c.FPUL = Val(); c.VBR = 0;
                bool T = rnd.Next(2) == 0, S = rnd.Next(2) == 0, Q = rnd.Next(2) == 0, M = rnd.Next(2) == 0;
                c.T = T; c.S = S; c.Q = Q; c.M = M; c.IMask = 15;
                for (int i = 0; i < 0x800; i++) m.Bus.Ram[0x2000 + i] = Pat(i);
                for (int i = 0; i < 0x400; i++) m.Bus.Ram[0x1000 + i] = Pat(i + 9999);
                void P16(uint a, uint v) { m.Bus.Ram[a & 0xFFFF] = (byte)(v >> 8); m.Bus.Ram[(a & 0xFFFF) + 1] = (byte)v; }
                P16(Code, op); P16(Code + 2, 0x7E01);                                                   // slot: add #1,r14
                var ins = State(c);
                bool fault = false; c.OnFault = (v, pc, d) => fault = true;
                c.PC = Code; c.Step(); if (fault) continue;
                var sb = new StringBuilder();
                for (int i = 0; i < 0x800; i++) if (m.Bus.Ram[0x2000 + i] != Pat(i)) sb.Append($"{i:x}={m.Bus.Ram[0x2000 + i]:x2},");
                w.Append($"{op:x4}|{ins}|{State(c)}|{c.PC:x8}|{sb}\n"); n++;
            }
        File.WriteAllText(path, w.ToString().Replace("\r", "")); Console.WriteLine($"{n} vectors -> {path}");
    }
    static string State(Cpu c)
    {
        var s = new StringBuilder(); foreach (var r in c.R) s.Append($"{r:x8} ");
        s.Append($"{c.PR:x8} {c.GBR:x8} {c.MACH:x8} {c.MACL:x8} {c.FPUL:x8} {(c.T ? 1 : 0)} {(c.S ? 1 : 0)} {(c.Q ? 1 : 0)} {(c.M ? 1 : 0)}"); return s.ToString();
    }
    // (mask, value, kind): r = register, b/w/l = memory by size
    static IEnumerable<(uint, uint, char)> Forms()
    {
        foreach (uint v in new uint[] { 0x2007, 0x2008, 0x2009, 0x200A, 0x200B, 0x200C, 0x200D, 0x200E, 0x200F, 0x3000, 0x3002, 0x3003, 0x3004, 0x3005, 0x3006, 0x3007, 0x3008, 0x300A, 0x300B, 0x300C, 0x300D, 0x300E, 0x300F, 0x6003, 0x6007, 0x6008, 0x6009, 0x600A, 0x600B, 0x600C, 0x600D, 0x600E, 0x600F, 0x0007 }) yield return (0xF00F, v, 'r');
        foreach (uint v in new uint[] { 0x4000, 0x4020, 0x4001, 0x4021, 0x4004, 0x4005, 0x4024, 0x4025, 0x4008, 0x4018, 0x4028, 0x4009, 0x4019, 0x4029, 0x4010, 0x4011, 0x4015, 0x0029, 0x000A, 0x001A, 0x002A, 0x005A, 0x400A, 0x401A, 0x402A, 0x405A, 0x0012, 0x401E }) yield return (0xF0FF, v, 'r');
        foreach (uint v in new uint[] { 0x0008, 0x0018, 0x0028, 0x0019, 0x0009, 0x000B }) yield return (0xFFFF, v, 'r');
        yield return (0xF000, 0x7000, 'r'); yield return (0xF000, 0xE000, 'r');
        foreach (uint v in new uint[] { 0x8800, 0xC800, 0xC900, 0xCA00, 0xCB00, 0x8900, 0x8B00, 0x8D00, 0x8F00, 0xC700 }) yield return (0xFF00, v, 'r');
        yield return (0xF000, 0xA000, 'r'); yield return (0xF000, 0xB000, 'r'); yield return (0xF000, 0x9000, 'r'); yield return (0xF000, 0xD000, 'r');
        foreach (uint v in new uint[] { 0x2000, 0x2004, 0x6000, 0x6004, 0x0004, 0x000C }) yield return (0xF00F, v, 'b');
        foreach (uint v in new uint[] { 0x2001, 0x2005, 0x6001, 0x6005, 0x0005, 0x000D, 0x400F }) yield return (0xF00F, v, 'w');
        foreach (uint v in new uint[] { 0x2002, 0x2006, 0x6002, 0x6006, 0x0006, 0x000E, 0x000F }) yield return (0xF00F, v, 'l');
        foreach (uint v in new uint[] { 0x4002, 0x4012, 0x4022, 0x4052, 0x4006, 0x4016, 0x4026, 0x4056, 0x4013, 0x400B, 0x402B }) yield return (0xF0FF, v, 'l');
        yield return (0xF000, 0x1000, 'l'); yield return (0xF000, 0x5000, 'l');
        foreach (uint v in new uint[] { 0x8000, 0x8400, 0xC000, 0xC400 }) yield return (0xFF00, v, 'b');
        foreach (uint v in new uint[] { 0x8100, 0x8500, 0xC100, 0xC500, 0xC200, 0xC600 }) yield return (0xFF00, v, 'l');
        foreach (uint v in new uint[] { 0xCC00, 0xCD00, 0xCE00, 0xCF00 }) yield return (0xFF00, v, 'b');
        yield return (0xF0FF, 0x401B, 'b');
    }

    /// Random FPU operations: op a b c result flags - to check with exact arithmetic (tools/check_fpu.py).
    public static void FpVectors(string path, int count, int seed)
    {
        var r = new Random(seed); var w = new StringBuilder();
        uint F()
        {
            switch (r.Next(12))
            {
                case 0: return new uint[] { 0, 0x80000000, 0x7F800000, 0xFF800000, 0x7FBFFFFF, 0x7FC00000, 0x7F7FFFFF, 0xFF7FFFFF, 0x00800000, 0x807FFFFF, 1, 0x3F800000 }[r.Next(12)];
                case 1: return (uint)r.NextInt64(0x100000000);
                case 2: return (uint)r.Next(2) << 31 | (uint)r.Next(1, 40) << 23 | (uint)r.Next(1 << 23);
                default: return (uint)r.Next(2) << 31 | (uint)r.Next(100, 155) << 23 | (r.Next(3) == 0 ? (uint)r.Next(8) << 20 : (uint)r.Next(1 << 23));
            }
        }
        string[] ops = { "add", "sub", "mul", "div", "mac", "flt", "ftrc", "eq", "gt" };
        for (int i = 0; i < count; i++)
        {
            string op = ops[i % ops.Length]; uint a = F(), b = F(), d = F(), res; int c = 0; if (op == "flt") a = r.Next(2) == 0 ? (uint)r.NextInt64(0x100000000) : (uint)r.Next(-100000, 100000);
            if (r.Next(6) == 0) b = a ^ (uint)r.Next(2) << 31 ^ (uint)r.Next(4);
            switch (op)
            {
                case "add": res = Fpu.Add(a, b, ref c); break; case "sub": res = Fpu.Sub(a, b, ref c); break; case "mul": res = Fpu.Mul(a, b, ref c); break; case "div": res = Fpu.Div(a, b, ref c); break;
                case "mac": res = Fpu.Mac(a, b, d, ref c); break; case "flt": res = Fpu.FromInt((int)a); break; case "ftrc": res = Fpu.ToInt(a, ref c); break;
                case "eq": res = Fpu.Eq(a, b, ref c) ? 1u : 0; break; default: res = Fpu.Gt(a, b, ref c) ? 1u : 0; break;
            }
            w.Append($"{op} {a:x8} {b:x8} {d:x8} {res:x8} {c}\n");
        }
        File.WriteAllText(path, w.ToString()); Console.WriteLine($"{count} FPU vectors -> {path}");
    }
}
