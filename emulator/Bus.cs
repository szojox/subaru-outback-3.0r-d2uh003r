using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
namespace Sh7058;

/// SH7058 memory map: ROM 000000-0FFFFF, RAM FFFF0000-FFFFBFFF, peripherals FFFFC000-FFFFFFFF. Big endian.
public sealed class Bus
{
    public readonly byte[] Rom = new byte[0x100000];
    public readonly byte[] Ram = new byte[0xC000];
    public readonly Io Io; public Cpu Cpu;
    public readonly Dictionary<(uint addr, uint pc, char kind), int> Bad = new();   // accesses outside the map, writes to ROM
    public readonly bool[] Pinned = new bool[0xC000];   // RAM cells held by the simulation: writes from the program are ignored
    public Action<uint, int, uint> OnWrite;      // (address, size, value) - RAM/IO only
    public Action<uint, int> OnRomRead;          // data reads from ROM

    public Bus() { Io = new Io(this); }
    void Note(uint a, char k) { var key = (a, Cpu.PC, k); Bad[key] = Bad.GetValueOrDefault(key) + 1; }
    static void Align(uint a, uint mask, string what) { if ((a & mask) != 0) throw new CpuFault(9, $"misaligned {what} {a:X8}"); }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public uint Fetch(uint a)
    {
        if (a < 0x100000 && (a & 1) == 0) return (uint)(Rom[a] << 8 | Rom[a + 1]);
        return FetchSlow(a);
    }
    uint FetchSlow(uint a)
    {
        if ((a & 1) != 0) throw new CpuFault(9, $"misaligned PC {a:X8}");
        uint r = a - 0xFFFF0000;
        if (r < 0xC000) return (uint)(Ram[r] << 8 | Ram[r + 1]);
        throw new CpuFault(9, $"execution outside ROM/RAM {a:X8}");
    }
    public uint R8(uint a)
    {
        if (a < 0x100000) { OnRomRead?.Invoke(a, 1); return Rom[a]; }
        uint r = a - 0xFFFF0000;
        if (r < 0xC000) return Ram[r];
        if (r < 0x10000) return Io.Read8(r);
        Note(a, 'r'); return 0xFF;
    }
    public uint R16(uint a)
    {
        Align(a, 1, "read16");
        if (a < 0x100000) { OnRomRead?.Invoke(a, 2); return (uint)(Rom[a] << 8 | Rom[a + 1]); }
        uint r = a - 0xFFFF0000;
        if (r < 0xC000) return (uint)(Ram[r] << 8 | Ram[r + 1]);
        if (r < 0x10000) return Io.Read16(r);
        Note(a, 'r'); return 0xFFFF;
    }
    public uint R32(uint a)
    {
        Align(a, 3, "read32");
        if (a < 0x100000) { OnRomRead?.Invoke(a, 4); return (uint)(Rom[a] << 24 | Rom[a + 1] << 16 | Rom[a + 2] << 8 | Rom[a + 3]); }
        uint r = a - 0xFFFF0000;
        if (r < 0xC000) return (uint)(Ram[r] << 24 | Ram[r + 1] << 16 | Ram[r + 2] << 8 | Ram[r + 3]);
        if (r < 0x10000) return Io.Read32(r);
        Note(a, 'r'); return 0xFFFFFFFF;
    }
    /// Writes a word in which some bytes are pinned: only the other bytes change.
    void Czesc(uint r, uint v, int n) { for (int i = 0; i < n; i++) if (!Pinned[r + i]) Ram[r + i] = (byte)(v >> 8 * (n - 1 - i)); }
    public void W8(uint a, uint v)
    {
        uint r = a - 0xFFFF0000;
        if (r < 0xC000) { if (Pinned[r]) return; Ram[r] = (byte)v; OnWrite?.Invoke(a, 1, v & 0xFF); return; }
        if (r < 0x10000) { OnWrite?.Invoke(a, 1, v & 0xFF); Io.Write8(r, v & 0xFF); return; }
        Note(a, 'w');
    }
    public void W16(uint a, uint v)
    {
        Align(a, 1, "write16");
        uint r = a - 0xFFFF0000;
        if (r < 0xC000) { if (Pinned[r] | Pinned[r + 1]) { Czesc(r, v, 2); return; } Ram[r] = (byte)(v >> 8); Ram[r + 1] = (byte)v; OnWrite?.Invoke(a, 2, v & 0xFFFF); return; }
        if (r < 0x10000) { OnWrite?.Invoke(a, 2, v & 0xFFFF); Io.Write16(r, v & 0xFFFF); return; }
        Note(a, 'w');
    }
    public void W32(uint a, uint v)
    {
        Align(a, 3, "write32");
        uint r = a - 0xFFFF0000;
        if (r < 0xC000) { if (Pinned[r] | Pinned[r + 1] | Pinned[r + 2] | Pinned[r + 3]) { Czesc(r, v, 4); return; } Ram[r] = (byte)(v >> 24); Ram[r + 1] = (byte)(v >> 16); Ram[r + 2] = (byte)(v >> 8); Ram[r + 3] = (byte)v; OnWrite?.Invoke(a, 4, v); return; }
        if (r < 0x10000) { OnWrite?.Invoke(a, 4, v); Io.Write32(r, v); return; }
        Note(a, 'w');
    }
}
