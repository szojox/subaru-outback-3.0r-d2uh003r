using System;
using System.IO;
namespace Sh7058;

/// CPU + bus + peripherals + interrupt arbitration.
public sealed class Machine
{
    public readonly Bus Bus = new(); public readonly Cpu Cpu; public readonly Io Io;
    public const double Hz = 80e6;                // 10 MHz crystal x8; Pphi = 20 MHz
    public const int Quantum = 64;                // timers are updated every this many CPU cycles (0.8 us)
    long nextSync; public bool Stop; public int Resets;
    public Action<int, int> OnInterrupt;          // (vector, level)
    public Action OnQuantum;
    public double Ms => Cpu.Cycles / (Hz / 1000);

    public Machine(string romPath) : this(File.ReadAllBytes(romPath)) { }
    public Machine(byte[] rom)
    {
        if (rom.Length != 0x100000) throw new ArgumentException($"the ROM has {rom.Length} bytes, expected 1048576");
        Array.Copy(rom, Bus.Rom, rom.Length);
        Cpu = new Cpu(Bus); Bus.Cpu = Cpu; Io = Bus.Io;
        Reset();
    }
    public void Reset() { Io.Reset(); Cpu.Reset(); }

    /// Runs until the given CPU cycle.
    public void RunUntil(long cycle)
    {
        var cpu = Cpu; Stop = false;
        while (cpu.Cycles < cycle && !Stop)
        {
            if (cpu.Cycles >= nextSync)
            {
                Io.Sync(); OnQuantum?.Invoke(); nextSync = cpu.Cycles + Quantum;
                if (Io.ResetRequest) { Io.ResetRequest = false; Resets++; Reset(); continue; }
            }
            if (Io.IrqDirty) Io.EvalIrq();
            if (Io.IrqLevel > cpu.IMask && !cpu.IntInhibit)
            {
                int v = Io.IrqVector, l = Io.IrqLevel;
                OnInterrupt?.Invoke(v, l);
                Io.Acknowledge(v);
                cpu.Interrupt(v, l);
                continue;
            }
            if (cpu.Sleeping) { cpu.Cycles = Math.Max(cpu.Cycles, nextSync); continue; }
            cpu.Run(Math.Min(nextSync, cycle), true);
        }
    }
    public void RunMs(double ms) => RunUntil(Cpu.Cycles + (long)(ms * (Hz / 1000)));

    /// Calls one ROM function using the Renesas/Hitachi ABI (R4-R7, FR4-FR11; result in R0/FR0).
    public bool Call(uint addr, long maxInstr = 5_000_000)
    {
        const uint magic = 0xFFFFBFF0;            // return address: an empty RAM cell where we stop
        var c = Cpu; c.PR = magic; c.PC = addr; c.Sleeping = false;
        long end = c.Instrs + maxInstr;
        while (c.PC != magic) { if (c.Instrs >= end || Stop) return false; c.Step(); }
        return true;
    }
}
