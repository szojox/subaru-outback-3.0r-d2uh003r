using System; using System.Collections.Generic; using System.Linq;
namespace Sh7058;

/// The whole program with a turning crankshaft and given analog inputs.
/// The crank tooth and cam pulse pattern is a GUESS: the ROM computes either the requested RPM or half of it. Trust the printed "rpm".
static class Engine
{
    const string Wheel = "111111111111111100100111111111111100";      // 1 = tooth, 0 = gap, every 10 crank degrees
    public static int Run(string rom, double crank, double ms, IEnumerable<string> set)
    {
        var m = new Machine(rom); int faults = 0; m.Cpu.OnFault = (v, pc, d) => { if (faults++ < 5) Console.WriteLine($"  exception v{v} pc={pc:X} {d}"); };
        for (int i = 0; i < 32; i++) m.Io.Adc[i] = 512;
        foreach (var x in set) { var p = x.Split('='); m.Io.Adc[int.Parse(p[0])] = ushort.Parse(p[1]); }
        m.RunMs(150); double t = m.Cpu.Cycles, step = Machine.Hz * 60 / crank / 36; int k = 0; long end = m.Cpu.Cycles + (long)(ms * Machine.Hz / 1000);
        while (m.Cpu.Cycles < end)
        {
            m.RunUntil((long)t); if (Wheel[k % 36] == '1') m.Io.CrankEdge();
            if (k % 12 == 5) for (int i = 0; i < 3; i++) m.Io.Capture0(i);
            k++; t += step;
        }
        float F(uint a) => BitConverter.UInt32BitsToSingle(m.Bus.R32(a));
        Console.WriteLine($"{System.IO.Path.GetFileNameWithoutExtension(rom),-9} rpm={F(0xFFFF6C24):F0} pedal={F(0xFFFF6B04):F2} % coolant={F(0xFFFF69FC):F1} C -> torque={F(0xFFFF82A4):F2} fan stage={m.Bus.R8(0xFFFF8837)} | exceptions={faults} resets={m.Resets} watchdog={m.Io.WdtOverflows} outside map={m.Bus.Bad.Count}");
        return faults + m.Resets;
    }
}
