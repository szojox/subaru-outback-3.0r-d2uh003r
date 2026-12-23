# Definitions

Most of the files were made from the machine code by scripts and then checked in the emulator. They are not manufacturer documentation.

## Editors

| Program | File | How |
|---|---|---|
| RomRaider | [D2UH003R_RomRaider_FastECU.xml](../definitions/romraider/D2UH003R_RomRaider_FastECU.xml) | *ECU Definitions → ECU Definition Manager → Add*, then open the ROM |
| FastECU | the same file | add it as a RomRaider definition file in the settings |
| EcuFlash | [D2UH003R.xml](../definitions/ecuflash/D2UH003R.xml) | copy it into the folder with your ROM metadata, for example `rommetadata/subaru/Outback` |

- Both files hold the same 605 tables. [TABLES.md](../definitions/TABLES.md) lists them with units, ranges and confidence.
- If another D2UH003R definition is installed, move this one above it or remove the other one.
- RomRaider corrects the checksums on every save. It also writes the date and a counter to 0xFFC4C-0xFFC4F.
- After saving in any program, run `python tools/checksum.py file.bin` before you flash. With `--fix new_file.bin` it writes a corrected copy.
- The *Diagnostics - Throttle Self-test* tables are test data for the throttle safety check. Leave them stock.
- Switches and single values (rev limit, fan temperatures, one fault code) are not tables and are not in the XML files. Many are in the
  [community definitions](https://github.com/Merp/SubaruDefs).

## Logging

| Program | File |
|---|---|
| RomRaider Logger | [D2UH003R_logger_SSM.xml](../definitions/logger/D2UH003R_logger_SSM.xml): 31 parameters |
| RomRaider Logger | [D2UH003R_logger_OBD.xml](../definitions/logger/D2UH003R_logger_OBD.xml): 7 parameters, among them commanded lambda and lambda with a fine resolution |
| FastECU | the same files, one at a time |

The ECU answers over CAN (ISO 15765, 500 kbit/s), not over the K-line. RomRaider Logger uses one protocol at a time, so there are two files.
[LOGGER.md](../definitions/LOGGER.md) has the addresses and formulas. FastECU may skip commanded lambda (PID 44): it expects four bytes and this ECU sends two.
The [logger in this repository](logger.md) reads both groups together.

## CSV files

| File | Rows | Contents |
|---|---|---|
| [tables.csv](../definitions/tables.csv) | 605 | tables: address, size, scaling, axes, input and output variables, functions, confidence |
| [ram_variables.csv](../definitions/ram_variables.csv) | 64 | the RAM variables whose meaning is known best |
| [logger_parameters.csv](../definitions/logger_parameters.csv) | 38 | source of the logger files |
| [dtc.csv](../definitions/dtc.csv) | 213 | fault codes: on or off, record, bits in RAM, functions |
| [ssm_parameters.csv](../definitions/ssm_parameters.csv) | 70 | SSM values with the RAM variable behind each one |
| [ssm_switches.csv](../definitions/ssm_switches.csv) | 91 | SSM on/off values |
| [can.csv](../definitions/can.csv) | 38 | CAN frames, byte by byte |
| [io.csv](../definitions/io.csv) | 39 | analog inputs and serial channels |
| [eeprom.csv](../definitions/eeprom.csv) | 12 | EEPROM layout |
| [interrupts.csv](../definitions/interrupts.csv) | 121 | interrupt vectors, handlers and rates |
| [functions.csv](../definitions/functions.csv) | 3427 | every function: group, tables, callers, calls per second. 366 have a description |
| [ram.csv](../definitions/ram.csv) | 5362 | every RAM address the code uses directly: type, functions that write and read it. 149 have a name |
| [constants.csv](../definitions/constants.csv) | 2941 | single values that the code reads outside the 605 tables, without the values themselves |

- Addresses in columns such as *written by* are the start of the function.
- `+5` at the end of a list means five more.
- The formula in *FreeSSM conversion* is applied from left to right to the raw number: `-128/4` means (x − 128) / 4. The RAM variable can use another unit,
  for example mmHg where SSM reports kPa.
- *reported as supported* in the SSM files comes from the list that the ECU sends in answer to `AA`.
- *set or cleared by* in `dtc.csv` is empty when the number of the code is calculated at run time and was not seen in the emulator.
- `trip bytes` in `dtc.csv` are two raw bytes of the record. The second one is probably the number of trips before the code is stored.

## How sure is it

75 table names come from the RomRaider community. The other 530 were worked out from the code: which variables go into the table, which one
comes out and what the program does with it. 402 tables have high confidence, 172 medium, 31 low. *Low* means that only the inputs and outputs are certain.

For the other files the column *evidence* says where a fact comes from. *Meaning uncertain* is a guess from the functions that use the value.

## What was tested

| | Result |
|---|---|
| RomRaider 1.2.0, its own code | loads all 605 tables; all 22,612 table and axis values equal the ROM; a saved change has correct checksums |
| RomRaider Logger 1.2.0, its own code | loads both logger files and selects ISO 15765 |
| FastECU, its own definition code | accepts all 605 tables from the RomRaider file and from the EcuFlash file |
| Logger addresses | the emulated ECU answers all 31 SSM parameters in one request, and the 7 OBD parameters |
| Source of the SSM values | all 63 values with one RAM variable behind them follow it in the emulator |
| SSM addresses of the fault codes | 204 of the 213 records match the places that FreeSSM uses |

Not tested: EcuFlash itself, the windows and menus of RomRaider and FastECU, logging in a car with those two programs, and any other car.

## Change a definition

Edit `tables.csv`, `ram_variables.csv` or `logger_parameters.csv` and run `python tools/build_definitions.py`. It makes the XML files and the three
lists again. The other CSV files are results of the analysis and are not generated from anything here. If you find a mistake, please open an issue.
