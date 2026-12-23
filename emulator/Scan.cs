using System; using System.Linq; using System.Threading.Tasks;
namespace Sh7058;
/// Which ADC channel affects which variable: all channels = base value, one channel = test value.
static class Scan
{
    static readonly (string, uint)[] Vars = { ("pedal", 0xFFFF6B04), ("coolant", 0xFFFF69FC), ("rpm", 0xFFFF6BF0), ("64B8", 0xFFFF64B8), ("intake temp", 0xFFFF6A08), ("speed", 0xFFFF6BDC) };
    static float[] One(string rom, int ch, int val, int bas) { var m = new Machine(rom); for (int i = 0; i < 32; i++) m.Io.Adc[i] = (ushort)(i == ch ? val : bas); m.RunMs(160); return Vars.Select(v => BitConverter.UInt32BitsToSingle(m.Bus.R32(v.Item2))).Concat(new[] { (float)m.Bus.R16(0xFFFF6E0C) }).ToArray(); }
    public static int Run(string rom, int bas, int val)
    {
        var r = new float[33][]; Parallel.For(0, 33, new ParallelOptions { MaxDegreeOfParallelism = 4 }, i => r[i] = One(rom, i - 1, val, bas));
        Console.WriteLine($"base {bas}: " + string.Join("  ", r[0].Select((x, j) => $"{(j < Vars.Length ? Vars[j].Item1 : "6E0C")}={x:F2}")));
        for (int i = 1; i < 33; i++) { var d = Enumerable.Range(0, r[0].Length).Where(j => r[i][j] != r[0][j]).Select(j => $"{(j < Vars.Length ? Vars[j].Item1 : "6E0C")}={r[i][j]:F2}"); if (d.Any()) Console.WriteLine($"  AN{i - 1} = {val}: {string.Join("  ", d)}"); }
        return 0;
    }
}
