# Subaru Outback 3.0R ECU (D2UH003R): definitions, emulator, logger and software description

Free tools and notes for the engine ECU of the **2008 Subaru Outback 3.0R** (European market, EZ30R, 5EAT, SI-DRIVE), ROM **D2UH003R**,
ECU ID 4B4A346107. The CPU is a Renesas **SH7058** with 1 MB of flash. The ECU is made by Denso and answers over CAN.

The stock program was taken apart function by function and then run on a PC in an emulator written for this ECU. The results are here:
what the program does, which table does what, and which claims were tested.

## What works

| | State |
|---|---|
| Emulator of the ECU with crank, cams, analog inputs, CAN, interrupts and EEPROM | runs the whole stock program without exceptions or resets |
| Check of a modified ROM before flashing | compares it with the stock ROM in the emulator |
| 605 tables for RomRaider, FastECU and EcuFlash | all 22,612 values read by RomRaider equal the ROM. EcuFlash itself was not tested |
| 38 parameters for RomRaider Logger | the emulated ECU answers all of them. Not tested in a car |
| CAN logger: 34 values to a CSV file, any J2534 interface | the English version was tested with the emulator, the original version in a car |
| 213 fault codes, CAN frames, SSM values, inputs, interrupts, RAM and function lists | from the code and the emulator, see [docs/definitions.md](docs/definitions.md) for how sure each one is |
| Checksum check and repair | gives the same result as the check in the ROM |
| Read and write the EEPROM over CAN with a program in RAM | **emulator only**, see [docs/eeprom.md](docs/eeprom.md) |

## Start here

1. [docs/software.md](docs/software.md): how the engine software works, with 17 block diagrams, formulas, conditions and limits: fuel, ignition, knock, cams, valve lift, throttle, idle, limiters. It ends with a list of what to watch when you tune. The emulator runs behind it are in [docs/software-checks.md](docs/software-checks.md).
2. [docs/ecu.md](docs/ecu.md): memory map, CAN frames, diagnostic services, inputs, interrupts, fault codes.
3. [docs/definitions.md](docs/definitions.md): use the tables in RomRaider, FastECU or EcuFlash, and what each CSV file holds.
4. [docs/logger.md](docs/logger.md): record a drive to a CSV file.
5. [docs/emulator.md](docs/emulator.md): check a ROM before you flash it.
6. [docs/eeprom.md](docs/eeprom.md): what the EEPROM holds and how the program reaches it.

## Folders

- `definitions/` CSV files, and the XML files for the editors and RomRaider Logger
- `emulator/` SH7058 emulator in C# (.NET 8, Windows or Linux)
- `logger/` CAN logger for Windows, one C# file, with tests that need no car
- `tools/` checksum check and repair, definition check, build of the XML files
- `rom/` empty; put your own dump there

## Quick check of your ROM

```
python tools/checksum.py rom/stock.bin
python tools/check_definitions.py rom/stock.bin
```

The first command tells you if the file is D2UH003R, if its checksums are right and if it is stock. The second compares all 605 tables with
the descriptors inside your ROM. If your ROM ID is different, do not use these definitions: the addresses will not match.

## Before you start

- **No ROM files and no tuned maps here**, and please do not ask for them. Read your own ECU first and keep that file.
- You can destroy the ECU, or an engine with a bad map. A correct checksum does not mean safe values. Everything here comes without warranty.
- An EEPROM dump holds the VIN and probably the immobiliser data of the car. Do not post it.
- A changed ECU program can make a car illegal on public roads. The rules depend on the country.

## Credits and licence

GPL-3.0, see [LICENSE](LICENSE). Not affiliated with Subaru, Denso or Renesas.

- 75 table names marked `community`: [Merp/SubaruDefs](https://github.com/Merp/SubaruDefs) and the [RomRaider](https://github.com/RomRaider/RomRaider) community.
- Names of SSM parameters and fault codes: [FreeSSM](https://github.com/Comer352L/FreeSSM).
- Steps and numbers of the factory CAN loader: [FastECU](https://github.com/miikasyvanen/FastECU) by Miika Syvänen.
- Disassembly: [Ghidra](https://github.com/NationalSecurityAgency/ghidra).
- Reverse engineering and tests in the car: [szojox](https://github.com/szojox).

A similar project for the Hitachi M32R ECU: [subaru-hitachi-m32r-ecu](https://github.com/szojox/subaru-hitachi-m32r-ecu).
