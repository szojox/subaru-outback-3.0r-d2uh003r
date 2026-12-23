# Emulator

It runs the complete ECU program on a PC: start-up, interrupts, sensors, CAN and the crankshaft signal. It was written to check modified ROM files before they go into a car, and to see what the program really calculates. ROM files are only read, never changed.

## Build

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download). In the folder `emulator/`:

```
dotnet build -c Release -o out
./out/sh7058emu verify ../rom/stock.bin modified.bin
```

## Commands

| Command | What it does |
|---|---|
| `verify <stock> <modified> [ms]` | runs both ROMs and compares them, see below |
| `boot <rom> [ms]` | start-up only: exceptions, resets, interrupts |
| `engine <rom> [rpm] [ms] [channel=value ...]` | whole program with a crank signal. ADC values are 0–1023. AN4 and AN5 are the pedal (set both to the same value), AN28 is coolant temperature |
| `transient <rom> <input> <output> <variable> ...` | whole program over time with sensor values from a file |
| `diag <rom> <request hex> ...` | sends OBD or SSM requests over the emulated CAN bus, for example `diag rom.bin 0100 "A800 00000E 00000F"` |
| `diagscan <rom> <from> <to> <step>` | finds the addresses that SSM request `A8` accepts |
| `diagserver <rom> <port> [FFFFxxxx=value ...]` | an emulated car on a local TCP port, for testing a logger |
| `eeprom <rom>` | reads and writes a virtual EEPROM through a program in RAM, see [eeprom.md](eeprom.md) |
| `adcscan <rom> [base] [test]` | shows which ADC channel affects which variable |
| `vectors <file> [per opcode]` | random single-instruction tests |
| `fpvectors <file> [count]` | random floating-point tests for `tools/check_fpu.py` |

### verify

It compares program code, start-up, checksums, pedal maps, SI-DRIVE modes, throttle opening, open loop fuel, valve lift switching, radiator fans and fault codes.

- `ERROR` means that something is broken: an exception, a reset, a wrong checksum or changed program code.
- `NOTE` means that the modified ROM behaves differently. That is expected if you changed it on purpose.
- The exit code is 0 when there are no errors.

A change made on purpose in the program code, such as a switch from the community definitions, is reported as an `ERROR` as well.

### transient

```
./out/sh7058emu transient ../rom/stock.bin examples/full_throttle.txt result.txt FFFF7CDC FFFF785C FFFF7200 FFFF8A92b cams=50,150
```

This writes ignition timing, commanded enrichment, injection time and valve lift state over time. [RAM_VARIABLES.md](../definitions/RAM_VARIABLES.md) lists more variables. The suffix `b` means a one-byte variable; without it the variable is a `float`.

The first line of the input file names the columns: time in ms, engine speed, then RAM addresses. The following lines hold the values, and the emulator interpolates between them. The example is made up, not a recording from a car.

| Option | Meaning |
|---|---|
| `cams=limit,rate` | the cams follow their target up to `limit` degrees at `rate` degrees per second |
| `valve=limit,k[,hold]` | the cams move according to the valve duty that the ROM calculates: `k × (duty − hold)` degrees per second. This is an assumed model, so treat the result as an estimate |

With `valve=` the input file must set `FFFF3308b` = 1, `FFFF6E0Cb` = 8, `FFFF6E0Db` = 0 and `FFFF8F13b` = 0, as in the example. Otherwise the cam control switches off or the valve lift stays low.

## What was checked

- **Processor core:** compared with Ghidra's SH-2A instruction model and the processor manual.
- **Floating point:** 100,000 random operations compared with exact arithmetic, no differences.
- **Whole program:** the stock ROM starts and runs without exceptions, resets or accesses outside the memory map.
- **Sensors:** each analog input held at 0 or at full scale stores the fault code of the right sensor, for 10 inputs.
- **EEPROM:** the program reads the virtual chip at start-up and returns its VIN over OBD.
- **Checksums:** the ROM's own checksum code accepts the stock file and detects a changed bit.

## What it does not do

- It does not simulate combustion, knock, exhaust gas or anything else that depends on a real engine. It cannot tell you whether a map is safe.
- It does not simulate the immobiliser, other ECUs on the CAN bus or flashing. The EEPROM is empty except in the `eeprom` command.
- The tooth pattern of the crank and cam wheels is a guess. The program reads either the requested engine speed or half of it, so check the speed it reports.
- Instruction timing is approximate, and channel 9 of the timer unit does not count pulses.
- The peripherals have no tests of their own.
- `verify` calls functions at fixed addresses in D2UH003R. For another ROM, the addresses in `Verify.cs` must be changed.
