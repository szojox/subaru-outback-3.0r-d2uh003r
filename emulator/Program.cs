using System; using System.Diagnostics; using System.Globalization; using System.Linq;
namespace Sh7058;
static class Program
{
    const string Help = """
        SH7058 emulator for ROM D2UH003R (Subaru Outback 3.0R 2008). ROM files are only read.

          boot <rom> [ms]                              start-up only: exceptions, resets, interrupts
          verify <stock> <modified> [ms]               runs both ROMs and compares them; exit code 0 = no errors
          engine <rom> [rpm] [ms] [channel=value ...]  whole program with a crank signal; ADC values 0-1023
          transient <rom> <input> <output> <variable> ... [cams=limit,rate | valve=limit,k[,hold]]
          adcscan <rom> [base] [test]                  which ADC channel affects which variable
          diag <rom> <request hex> ...                 sends OBD/SSM requests over the emulated CAN bus
          diagscan <rom> <from> <to> <step>            finds the addresses that SSM request A8 accepts
          diagserver <rom> <port> [FFFFxxxx=value ...] emulated car on a local TCP port, for testing loggers
          eeprom <rom>                                 EEPROM read and write through a program in RAM, virtual chip
          vectors <file> [per opcode]                  random single-instruction tests
          fpvectors <file> [count]                     random FPU tests for tools/check_fpu.py
        """;
    static int Main(string[] a)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        double D(int i, double d) => a.Length > i ? double.Parse(a[i]) : d;
        switch (a.Length > 1 ? a[0] : "")
        {
            case "boot": return Boot(a[1], D(2, 300));
            case "verify" when a.Length > 2: return Verify.Run(a[1], a[2], D(3, 300));
            case "engine": return Engine.Run(a[1], D(2, 5000), D(3, 400), a.Skip(4));
            case "adcscan": return Scan.Run(a[1], (int)D(2, 512), (int)D(3, 250));
            case "transient" when a.Length > 4: return Transient.Run(a[1], a[2], a[3], a.Skip(4).ToArray());
            case "diag" when a.Length > 2: return Diag.RunCli(a[1], a.Skip(2).ToArray());
            case "diagscan" when a.Length > 4: return Diag.Scan(a[1], Convert.ToUInt32(a[2], 16), Convert.ToUInt32(a[3], 16), Convert.ToUInt32(a[4], 16));
            case "diagserver" when a.Length > 2: return Diag.Server(a[1], (int)D(2, 0), a.Skip(3).ToArray());
            case "eeprom": return Eeprom.Test(a[1]);
            case "vectors": SelfTest.Vectors(a[1], (int)D(2, 12), 1); return 0;
            case "fpvectors": SelfTest.FpVectors(a[1], (int)D(2, 10000), 1); return 0;
        }
        Console.WriteLine(Help); return 2;
    }
    static int Boot(string rom, double ms)
    {
        var m = new Machine(rom); int faults = 0; m.Cpu.OnFault = (v, pc, d) => { if (faults++ < 20) Console.WriteLine($"exception v{v} pc={pc:X} {d} t={m.Ms:F3}"); };
        var sw = Stopwatch.StartNew(); m.RunMs(ms);
        Console.WriteLine($"t={m.Ms:F0} ms pc={m.Cpu.PC:X6} instructions={m.Cpu.Instrs} exceptions={faults} resets={m.Resets} watchdog={m.Io.WdtOverflows} outside map={m.Bus.Bad.Count} ({m.Cpu.Instrs / sw.Elapsed.TotalSeconds / 1e6:F0} MIPS)");
        for (int i = 0; i < 256; i++) if (m.Io.IrqCount[i] > 0) Console.WriteLine($"  interrupt {i}: {m.Io.IrqCount[i]}");
        foreach (var b in m.Bus.Bad.Take(30)) Console.WriteLine($"  {b.Key.kind} {b.Key.addr:X8} pc={b.Key.pc:X} x{b.Value}");
        return faults + m.Resets;
    }
}
