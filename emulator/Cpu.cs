using System;
using System.Runtime.CompilerServices;
namespace Sh7058;

public class CpuFault : Exception { public int Vector; public CpuFault(int v, string m) : base(m) { Vector = v; } }

/// SH-2E core (SH-2 instructions + single precision FPU).
public sealed class Cpu
{
    public readonly uint[] R = new uint[16];
    public readonly uint[] FR = new uint[16];
    public uint PC, PR, GBR, VBR, MACH, MACL, FPUL, FPSCR = 0x00040001;
    public bool T, S, Q, M; public int IMask = 15;
    public long Cycles, Instrs;
    public readonly Bus Mem;
    public bool Sleeping, IntInhibit;
    public byte[] Coverage;                       // 1 byte per ROM halfword
    public Action<int, uint, string> OnFault;     // (vector, pc, text); called before the handler is entered
    public Action<uint, uint> OnCall;             // (from, to)
    uint next, slotPc; bool inSlot;

    public Cpu(Bus b) { Mem = b; }

    public uint SR
    {
        get => (T ? 1u : 0) | (S ? 2u : 0) | (uint)IMask << 4 | (Q ? 0x100u : 0) | (M ? 0x200u : 0);
        set { T = (value & 1) != 0; S = (value & 2) != 0; IMask = (int)(value >> 4 & 15); Q = (value & 0x100) != 0; M = (value & 0x200) != 0; }
    }
    public void Reset()
    {
        VBR = 0; SR = 0xF0; FPSCR = 0x00040001; Sleeping = false; GBR = 0;
        PC = Mem.R32(0); R[15] = Mem.R32(4);
    }
    public void Push(uint v) { R[15] -= 4; Mem.W32(R[15], v); }
    public void Exception(int vector, uint retPc)
    {
        Push(SR); Push(retPc);
        PC = Mem.R32(VBR + (uint)vector * 4);
        Cycles += 6;
    }
    public void Interrupt(int vector, int level)
    {
        Sleeping = false;
        Exception(vector, PC);
        IMask = Math.Min(level, 15);
    }

    uint cur;
    public void Step() { long lim = Cycles + 1; Run(lim, false); }

    /// Runs instructions until the given cycle; with irq=true it stops when an interrupt has to be handled.
    public void Run(long limit, bool irq)
    {
        var mem = Mem; var io = mem.Io; var rom = mem.Rom; var cov = Coverage;
        try
        {
            do
            {
                uint pc = PC, op; cur = pc;
                IntInhibit = false;
                if (pc < 0x100000 && (pc & 1) == 0) { op = (uint)(rom[pc] << 8 | rom[pc + 1]); if (cov != null) cov[pc >> 1] = 1; }
                else op = mem.Fetch(pc);
                next = pc + 2;
                Exec(op, pc, pc + 4);
                PC = next;
                Instrs++; Cycles++;
                if (irq && (io.IrqDirty || io.IrqLevel > IMask || Sleeping)) return;
            } while (Cycles < limit);
        }
        catch (CpuFault f)
        {
            uint pc = cur; bool slot = inSlot; inSlot = false;
            OnFault?.Invoke(f.Vector, slot ? slotPc : pc, f.Message);
            Exception(f.Vector, f.Vector == 9 ? pc + 2 : pc);
        }
    }

    void Slot(uint pc, uint target)
    {
        uint a = pc + 2, op = Mem.Fetch(a);
        if (Coverage != null && a < 0x100000) Coverage[a >> 1] = 1;
        slotPc = a; inSlot = true;
        Exec(op, a, target + 2);
        inSlot = false;
        next = target; Instrs++;  Cycles++;
    }
    void NoSlot() { if (inSlot) throw new CpuFault(6, "instruction that changes PC in a delay slot"); }

    static uint Sx8(uint v) => (uint)(sbyte)v;
    static uint Sx16(uint v) => (uint)(short)v;

    void FpEnd(int c)
    {
        FPSCR = FPSCR & ~0x3F000u | (uint)c << 12 | (uint)(c & 31) << 2;
        if (((uint)c << 7 & FPSCR & 0xF80) != 0) throw new CpuFault(13, "FPU exception");
    }
    public void SetFPSCR(uint v) => FPSCR = v & 0x0003FFFC | 0x00040001;

    void Illegal(uint op) => throw new CpuFault(inSlot ? 6 : 4, $"illegal instruction {op:X4}");

    void Exec(uint op, uint pc, uint pcrel)
    {
        uint n = op >> 8 & 15, m = op >> 4 & 15; var R = this.R;
        switch (op >> 12)
        {
            case 0: Op0(op, pc, n, m); return;
            case 1: Mem.W32(R[n] + (op & 15) * 4, R[m]); return;
            case 2:
                switch (op & 15)
                {
                    case 0: Mem.W8(R[n], R[m]); return;
                    case 1: Mem.W16(R[n], R[m]); return;
                    case 2: Mem.W32(R[n], R[m]); return;
                    case 4: { uint v = R[m]; R[n] -= 1; Mem.W8(R[n], v); return; }
                    case 5: { uint v = R[m]; Mem.W16(R[n] - 2, v); R[n] -= 2; return; }
                    case 6: { uint v = R[m]; Mem.W32(R[n] - 4, v); R[n] -= 4; return; }
                    case 7: Q = R[n] >> 31 != 0; M = R[m] >> 31 != 0; T = Q != M; return;
                    case 8: T = (R[n] & R[m]) == 0; return;
                    case 9: R[n] &= R[m]; return;
                    case 10: R[n] ^= R[m]; return;
                    case 11: R[n] |= R[m]; return;
                    case 12: { uint x = R[n] ^ R[m]; T = (x & 0xFF) == 0 || (x & 0xFF00) == 0 || (x & 0xFF0000) == 0 || (x & 0xFF000000) == 0; return; }
                    case 13: R[n] = R[m] << 16 | R[n] >> 16; return;
                    case 14: MACL = (R[n] & 0xFFFF) * (R[m] & 0xFFFF); return;
                    case 15: MACL = (uint)((short)R[n] * (short)R[m]); return;
                }
                break;
            case 3:
                switch (op & 15)
                {
                    case 0: T = R[n] == R[m]; return;
                    case 2: T = R[n] >= R[m]; return;
                    case 3: T = (int)R[n] >= (int)R[m]; return;
                    case 4: Div1(n, m); return;
                    case 5: { ulong p = (ulong)R[n] * R[m]; MACH = (uint)(p >> 32); MACL = (uint)p; Cycles++; return; }
                    case 6: T = R[n] > R[m]; return;
                    case 7: T = (int)R[n] > (int)R[m]; return;
                    case 8: R[n] -= R[m]; return;
                    case 10: { uint a = R[n], t = a - R[m], r = t - (T ? 1u : 0); T = a < t || t < r; R[n] = r; return; }
                    case 11: { int a = (int)R[n], b = (int)R[m], r = unchecked(a - b); T = ((a ^ b) & (a ^ r)) < 0; R[n] = (uint)r; return; }
                    case 12: R[n] += R[m]; return;
                    case 13: { long p = (long)(int)R[n] * (int)R[m]; MACH = (uint)(p >> 32); MACL = (uint)p; Cycles++; return; }
                    case 14: { uint a = R[n], t = a + R[m], r = t + (T ? 1u : 0); T = a > t || t > r; R[n] = r; return; }
                    case 15: { int a = (int)R[n], b = (int)R[m], r = unchecked(a + b); T = (~(a ^ b) & (a ^ r)) < 0; R[n] = (uint)r; return; }
                }
                break;
            case 4: Op4(op, pc, n, m); return;
            case 5: R[n] = Mem.R32(R[m] + (op & 15) * 4); return;
            case 6:
                switch (op & 15)
                {
                    case 0: R[n] = Sx8(Mem.R8(R[m])); return;
                    case 1: R[n] = Sx16(Mem.R16(R[m])); return;
                    case 2: R[n] = Mem.R32(R[m]); return;
                    case 3: R[n] = R[m]; return;
                    case 4: { uint v = Sx8(Mem.R8(R[m])); R[m] += 1; R[n] = v; return; }
                    case 5: { uint v = Sx16(Mem.R16(R[m])); R[m] += 2; R[n] = v; return; }
                    case 6: { uint v = Mem.R32(R[m]); R[m] += 4; R[n] = v; return; }
                    case 7: R[n] = ~R[m]; return;
                    case 8: { uint v = R[m]; R[n] = v & 0xFFFF0000 | (v & 0xFF) << 8 | v >> 8 & 0xFF; return; }
                    case 9: { uint v = R[m]; R[n] = v << 16 | v >> 16; return; }
                    case 10: { uint t = 0 - R[m], r = t - (T ? 1u : 0); T = 0 < t || t < r; R[n] = r; return; }
                    case 11: R[n] = 0 - R[m]; return;
                    case 12: R[n] = R[m] & 0xFF; return;
                    case 13: R[n] = R[m] & 0xFFFF; return;
                    case 14: R[n] = Sx8(R[m]); return;
                    case 15: R[n] = Sx16(R[m]); return;
                }
                break;
            case 7: R[n] += Sx8(op); return;
            case 8:
                switch (n)
                {
                    case 0: Mem.W8(R[m] + (op & 15), R[0]); return;
                    case 1: Mem.W16(R[m] + (op & 15) * 2, R[0]); return;
                    case 4: R[0] = Sx8(Mem.R8(R[m] + (op & 15))); return;
                    case 5: R[0] = Sx16(Mem.R16(R[m] + (op & 15) * 2)); return;
                    case 8: T = R[0] == Sx8(op); return;
                    case 9: NoSlot(); if (T) { next = pc + 4 + Sx8(op) * 2; Cycles += 2; } return;
                    case 11: NoSlot(); if (!T) { next = pc + 4 + Sx8(op) * 2; Cycles += 2; } return;
                    case 13: NoSlot(); if (T) { Cycles++; Slot(pc, pc + 4 + Sx8(op) * 2); } return;
                    case 15: NoSlot(); if (!T) { Cycles++; Slot(pc, pc + 4 + Sx8(op) * 2); } return;
                }
                break;
            case 9: R[n] = Sx16(Mem.R16(pcrel + (op & 255) * 2)); return;
            case 10: NoSlot(); Cycles++; Slot(pc, pc + 4 + (uint)((int)(op << 20) >> 19)); return;
            case 11: { NoSlot(); Cycles++; PR = pc + 4; uint t = pc + 4 + (uint)((int)(op << 20) >> 19); OnCall?.Invoke(pc, t); Slot(pc, t); return; }
            case 12:
                {
                    uint i = op & 255;
                    switch (n)
                    {
                        case 0: Mem.W8(GBR + i, R[0]); return;
                        case 1: Mem.W16(GBR + i * 2, R[0]); return;
                        case 2: Mem.W32(GBR + i * 4, R[0]); return;
                        case 3: NoSlot(); Cycles += 7; Exception((int)i, pc + 2); next = PC; return;
                        case 4: R[0] = Sx8(Mem.R8(GBR + i)); return;
                        case 5: R[0] = Sx16(Mem.R16(GBR + i * 2)); return;
                        case 6: R[0] = Mem.R32(GBR + i * 4); return;
                        case 7: R[0] = (pcrel & ~3u) + i * 4; return;
                        case 8: T = (R[0] & i) == 0; return;
                        case 9: R[0] &= i; return;
                        case 10: R[0] ^= i; return;
                        case 11: R[0] |= i; return;
                        case 12: T = (Mem.R8(GBR + R[0]) & i) == 0; Cycles += 2; return;
                        case 13: { uint a = GBR + R[0]; Mem.W8(a, Mem.R8(a) & i); Cycles += 2; return; }
                        case 14: { uint a = GBR + R[0]; Mem.W8(a, Mem.R8(a) ^ i); Cycles += 2; return; }
                        case 15: { uint a = GBR + R[0]; Mem.W8(a, Mem.R8(a) | i); Cycles += 2; return; }
                    }
                    break;
                }
            case 13: R[n] = Mem.R32((pcrel & ~3u) + (op & 255) * 4); return;
            case 14: R[n] = Sx8(op); return;
            case 15: OpF(op, n, m); return;
        }
        Illegal(op);
    }

    void Op0(uint op, uint pc, uint n, uint m)
    {
        switch (op & 15)
        {
            case 2:
                if (m == 0) { R[n] = SR; IntInhibit = true; return; }
                if (m == 1) { R[n] = GBR; IntInhibit = true; return; }
                if (m == 2) { R[n] = VBR; IntInhibit = true; return; }
                break;
            case 3:
                if (m == 0) { NoSlot(); Cycles++; uint t = pc + 4 + R[n]; PR = pc + 4; OnCall?.Invoke(pc, t); Slot(pc, t); return; }
                if (m == 2) { NoSlot(); Cycles++; Slot(pc, pc + 4 + R[n]); return; }
                break;
            case 4: Mem.W8(R[0] + R[n], R[m]); return;
            case 5: Mem.W16(R[0] + R[n], R[m]); return;
            case 6: Mem.W32(R[0] + R[n], R[m]); return;
            case 7: MACL = R[n] * R[m]; Cycles++; return;
            case 8:
                if (op == 0x0008) { T = false; return; }
                if (op == 0x0018) { T = true; return; }
                if (op == 0x0028) { MACH = MACL = 0; return; }
                break;
            case 9:
                if (op == 0x0009) return;
                if (op == 0x0019) { T = Q = M = false; return; }
                if (m == 2) { R[n] = T ? 1u : 0; return; }
                break;
            case 10:
                if (m == 0) { R[n] = MACH; IntInhibit = true; return; }
                if (m == 1) { R[n] = MACL; IntInhibit = true; return; }
                if (m == 2) { R[n] = PR; IntInhibit = true; return; }
                if (m == 5) { R[n] = FPUL; IntInhibit = true; return; }
                if (m == 6) { R[n] = FPSCR; IntInhibit = true; return; }
                break;
            case 11:
                if (op == 0x000B) { NoSlot(); Cycles++; Slot(pc, PR); return; }
                if (op == 0x001B) { Sleeping = true; Cycles += 2; return; }
                if (op == 0x002B)
                {
                    NoSlot(); Cycles += 3;
                    uint t = Mem.R32(R[15]); uint sr = Mem.R32(R[15] + 4); R[15] += 8;
                    SR = sr; Slot(pc, t); return;
                }
                break;
            case 12: R[n] = Sx8(Mem.R8(R[0] + R[m])); return;
            case 13: R[n] = Sx16(Mem.R16(R[0] + R[m])); return;
            case 14: R[n] = Mem.R32(R[0] + R[m]); return;
            case 15:
                {
                    uint a = Mem.R32(R[n]); R[n] += 4; uint b = Mem.R32(R[m]); R[m] += 4;
                    long p = (long)(int)a * (int)b; long acc = (long)((ulong)MACH << 32 | MACL);
                    if (S)
                    {
                        acc = acc << 16 >> 16;      // 48-bit accumulator
                        long r = acc + p; const long hi = 0x7FFFFFFFFFFF, lo = -0x800000000000;
                        // 64-bit overflow is detected separately
                        if (((acc ^ r) & (p ^ r)) < 0) r = p < 0 ? lo : hi;
                        r = r > hi ? hi : r < lo ? lo : r;
                        MACH = (uint)(r >> 32); MACL = (uint)r;
                    }
                    else { acc += p; MACH = (uint)(acc >> 32); MACL = (uint)acc; }
                    Cycles += 2; return;
                }
        }
        Illegal(op);
    }

    void Op4(uint op, uint pc, uint n, uint m)
    {
        if ((op & 15) == 15)
        {
            int a = (short)Mem.R16(R[n]); R[n] += 2; int b = (short)Mem.R16(R[m]); R[m] += 2; long p = a * b;
            if (S)
            {
                long r = (int)MACL + p;
                if (r > int.MaxValue) { r = int.MaxValue; MACH |= 1; } else if (r < int.MinValue) { r = int.MinValue; MACH |= 1; }
                MACL = (uint)r;
            }
            else { long acc = (long)((ulong)MACH << 32 | MACL) + p; MACH = (uint)(acc >> 32); MACL = (uint)acc; }
            Cycles += 2; return;
        }
        switch (op & 255)
        {
            case 0x00: case 0x20: T = R[n] >> 31 != 0; R[n] <<= 1; return;           // SHLL, SHAL
            case 0x01: T = (R[n] & 1) != 0; R[n] >>= 1; return;                       // SHLR
            case 0x21: T = (R[n] & 1) != 0; R[n] = (uint)((int)R[n] >> 1); return;    // SHAR
            case 0x04: T = R[n] >> 31 != 0; R[n] = R[n] << 1 | R[n] >> 31; return;    // ROTL
            case 0x05: T = (R[n] & 1) != 0; R[n] = R[n] >> 1 | R[n] << 31; return;    // ROTR
            case 0x24: { uint c = T ? 1u : 0; T = R[n] >> 31 != 0; R[n] = R[n] << 1 | c; return; }
            case 0x25: { uint c = T ? 0x80000000u : 0; T = (R[n] & 1) != 0; R[n] = R[n] >> 1 | c; return; }
            case 0x08: R[n] <<= 2; return;
            case 0x18: R[n] <<= 8; return;
            case 0x28: R[n] <<= 16; return;
            case 0x09: R[n] >>= 2; return;
            case 0x19: R[n] >>= 8; return;
            case 0x29: R[n] >>= 16; return;
            case 0x10: R[n]--; T = R[n] == 0; return;                                 // DT
            case 0x11: T = (int)R[n] >= 0; return;
            case 0x15: T = (int)R[n] > 0; return;
            case 0x0B: { NoSlot(); Cycles++; uint t = R[n]; PR = pc + 4; OnCall?.Invoke(pc, t); Slot(pc, t); return; }
            case 0x2B: { NoSlot(); Cycles++; uint t = R[n]; OnCall?.Invoke(pc, t); Slot(pc, t); return; }
            case 0x1B: { uint v = Mem.R8(R[n]); T = v == 0; Mem.W8(R[n], v | 0x80); Cycles += 3; return; }
            case 0x02: StL(n, MACH); return;
            case 0x12: StL(n, MACL); return;
            case 0x22: StL(n, PR); return;
            case 0x52: StL(n, FPUL); return;
            case 0x62: StL(n, FPSCR); return;
            case 0x03: StL(n, SR); Cycles++; return;
            case 0x13: StL(n, GBR); Cycles++; return;
            case 0x23: StL(n, VBR); Cycles++; return;
            case 0x06: MACH = LdL(n); return;
            case 0x16: MACL = LdL(n); return;
            case 0x26: PR = LdL(n); return;
            case 0x56: FPUL = LdL(n); return;
            case 0x66: SetFPSCR(LdL(n)); return;
            case 0x07: SR = LdL(n); Cycles += 2; return;
            case 0x17: GBR = LdL(n); Cycles += 2; return;
            case 0x27: VBR = LdL(n); Cycles += 2; return;
            case 0x0A: MACH = R[n]; IntInhibit = true; return;
            case 0x1A: MACL = R[n]; IntInhibit = true; return;
            case 0x2A: PR = R[n]; IntInhibit = true; return;
            case 0x5A: FPUL = R[n]; IntInhibit = true; return;
            case 0x6A: SetFPSCR(R[n]); IntInhibit = true; return;
            case 0x0E: SR = R[n]; IntInhibit = true; return;
            case 0x1E: GBR = R[n]; IntInhibit = true; return;
            case 0x2E: VBR = R[n]; IntInhibit = true; return;
        }
        Illegal(op);
    }
    void StL(uint n, uint v) { Mem.W32(R[n] - 4, v); R[n] -= 4; IntInhibit = true; }
    uint LdL(uint n) { uint v = Mem.R32(R[n]); R[n] += 4; IntInhibit = true; return v; }

    void Div1(uint n, uint m)
    {
        bool oldQ = Q; uint d = R[m];
        Q = R[n] >> 31 != 0;
        uint r = R[n] << 1 | (T ? 1u : 0), t0 = r; bool c;
        if (oldQ == M) { r -= d; c = r > t0; } else { r += d; c = r < t0; }
        Q = Q ^ M ^ c;          // compact form of the table in the manual
        R[n] = r; T = Q == M;
    }

    void OpF(uint op, uint n, uint m)
    {
        var FR = this.FR; int c = 0;
        switch (op & 15)
        {
            case 0: FR[n] = Fpu.Add(FR[m], FR[n], ref c); FpSet(n, c); return;
            case 1: FR[n] = Fpu.Sub(FR[m], FR[n], ref c); FpSet(n, c); return;
            case 2: FR[n] = Fpu.Mul(FR[m], FR[n], ref c); FpSet(n, c); return;
            case 3: FR[n] = Fpu.Div(FR[m], FR[n], ref c); Cycles += 12; FpSet(n, c); return;
            case 4: T = Fpu.Eq(FR[m], FR[n], ref c); FpEnd(c); return;
            case 5: T = Fpu.Gt(FR[m], FR[n], ref c); FpEnd(c); return;
            case 6: FR[n] = Mem.R32(R[0] + R[m]); return;
            case 7: Mem.W32(R[0] + R[n], FR[m]); return;
            case 8: FR[n] = Mem.R32(R[m]); return;
            case 9: FR[n] = Mem.R32(R[m]); R[m] += 4; return;
            case 10: Mem.W32(R[n], FR[m]); return;
            case 11: Mem.W32(R[n] - 4, FR[m]); R[n] -= 4; return;
            case 12: FR[n] = FR[m]; return;
            case 13:
                switch (m)
                {
                    case 0: FR[n] = FPUL; return;
                    case 1: FPUL = FR[n]; return;
                    case 2: FR[n] = Fpu.FromInt((int)FPUL); FpEnd(0); return;
                    case 3: FPUL = Fpu.ToInt(FR[n], ref c); FpEnd(c); return;
                    case 4: FR[n] ^= 0x80000000; return;
                    case 5: FR[n] &= 0x7FFFFFFF; return;
                    case 8: FR[n] = 0; return;
                    case 9: FR[n] = 0x3F800000; return;
                }
                break;
            case 14: FR[n] = Fpu.Mac(FR[0], FR[m], FR[n], ref c); FpSet(n, c); return;
        }
        Illegal(op);
    }
    void FpSet(uint n, int c) => FpEnd(c);
}
