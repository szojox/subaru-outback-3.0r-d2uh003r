# The ECU

Each fact says where it comes from: **car** (seen on a real ECU), **emulator** (the original program reacted to a given signal)
or **code** (read from the disassembly only).

```mermaid
flowchart LR
    S(["sensors<br/>28 of 32 analog inputs react"]):::sensor --> CPU
    K(["crank and cam signals"]):::sensor --> CPU
    CAN["vehicle CAN<br/>500 kbit/s"]:::bus <--> CPU
    CPU["SH7058<br/>1 MB flash, 48 KB RAM"]:::calc --> O(["injectors, coils, throttle motor,<br/>cam and valve lift oil valves"]):::out
    CPU <-- "SCI3" --> E["EEPROM 93C66<br/>256 words"]:::table
    CPU <-- "SCI4, 9-byte frames" --> X["another chip,<br/>probably immobiliser"]:::table
    classDef sensor fill:#dbeafe,stroke:#1d4ed8,color:#111827
    classDef table fill:#fef3c7,stroke:#b45309,color:#111827
    classDef calc fill:#f3f4f6,stroke:#4b5563,color:#111827
    classDef bus fill:#ede9fe,stroke:#6d28d9,color:#111827
    classDef out fill:#dcfce7,stroke:#15803d,color:#111827
```

## Memory

| Addresses | Contents |
|---|---|
| 0x00000-0x01FFF | reset vectors and boot code, outside the checksums |
| 0x02000 | start of the application |
| 0x02928-0x03450 | one short entry routine per interrupt |
| 0x5C050 | SSM read table: 848 pointers, one per logical address |
| 0x5CD90 | SSM write table: 848 pointers, 26 of them do something |
| 0x8BDF8 | 213 bytes that turn fault codes on (1) or off |
| 0x8BED0 | 213 fault code records of 20 bytes |
| 0xBC800-0xBEFFF | drive-by-wire code, checked separately in 2 KB blocks |
| 0xC0000-0xDB7FF | tables and constants |
| 0xDB800-0xDF7FF | drive-by-wire tables, checked separately in 2 KB blocks |
| 0xFFB80 | checksum table, 14 blocks in use |
| 0xFFC50 | interrupt vector table of the application (VBR) |
| 0xFFFF0000-0xFFFFBFFF | 48 KB RAM |
| 0xFFFFE400- | CPU registers |

Every checksum block has the same rule: the sum of its 32-bit words plus the stored value is 0x5AA5A55A (code and emulator).
The [software description](software.md#2-memory-map-start-up-and-checksums) shows when the program checks them.

## CAN

500 kbit/s. Diagnostics: request 7E0, answer 7E8 (car). Everything below is from the emulator.

| Direction | IDs |
|---|---|
| sends every 10 ms | 410, 411, 412, 601 |
| sends every 50 ms | 600 |
| receives | 003, 420, 421, 422, 501, 512, 513, 514, 515, 520, 620, 7DF, 7E0 |

Examples: 410 bytes 5-6 are engine speed, 421 bytes 6-7 the turbine speed of the transmission, 512 bytes 2-3 vehicle speed in steps of
0.05625 km/h, 513 four wheel speeds, 514 byte 6 the SI-DRIVE button. All two-byte values have the low byte first.
The full list with every tested byte: [definitions/can.csv](../definitions/can.csv).

It was made by sending each byte alone and comparing the whole RAM, and by changing one RAM variable and comparing the sent frames.

## Diagnostic services

Tested one by one in the emulator, each after a fresh start:

| Request | Answer |
|---|---|
| 01, 02, 03, 04, 06, 07, 09 | normal OBD services. Supported PIDs: `BFBFA893`, `911FB119`, `FEDC8040` |
| AA | ECU ID 4B4A346107 and the list of supported functions |
| A8 | reads logical addresses 000-34F, up to 84 in one request |
| B8 | writes logical addresses; only 26 of them have code |
| 10 43 | accepted; opens the way to 27. 10 03 is refused with 22 |
| 27 | seed and key, only after 10 43 |
| 34, B6, 37, 31 | loader, only after 27. Accepts a program into RAM, see [eeprom.md](eeprom.md) |
| 05, 08, 0A, 14, 18, 1A, 22, 3E, 81, 83, A0, B0, BA | no answer |

`A8` does not read free addresses. The number is an index into the pointer table at 0x5C050. Lists:
[ssm_parameters.csv](../definitions/ssm_parameters.csv) and [ssm_switches.csv](../definitions/ssm_switches.csv).

## Analog inputs

Each input was set to a different value in the emulator, and all RAM was compared. Then each input was held at 0 and at full scale to see
which fault code the ECU reports. That confirms the main sensors twice:

| Input | Sensor | Fault code at 0 / full scale |
|---|---|---|
| AN2 | manifold pressure | P0107 / P0108 |
| AN3 | air flow | P0102 / P0103 |
| AN4, AN5 | accelerator pedal | P2122 / P2123, P2127 / P2128 |
| AN8, AN9 | knock sensors | P0327 / P0328, P0332 / P0333 |
| AN26 | atmospheric pressure | P2228 / P2229 |
| AN28 | coolant temperature | P0117 / P0118 |
| AN29 | intake air temperature | P0112 / P0113 |
| AN31 | oil temperature | P0197 / P0198 |

A too high battery voltage on AN1 stores P2089, P2093, P0077 and P0083, the codes of the cam and valve lift oil valves.

All 32 inputs: [definitions/io.csv](../definitions/io.csv).

## Fault codes

213 records, 109 of them on in the stock ROM (code). Each test calls one of two functions with the number of the record: 0x81BEA when it
failed and 0x81C88 when it passed.

```mermaid
flowchart TD
    T["test of one part,<br/>for example a sensor voltage"]:::calc --> Q{"passed?"}:::calc
    Q -- "no" --> F["0x81BEA<br/>test failed"]:::calc --> E{"code turned on<br/>at 0x8BDF8?"}:::table
    Q -- "yes" --> P["0x81C88<br/>test passed"]:::calc --> E
    E -- "yes" --> M["bit in FFFF9AEA+: fault present<br/>bit in FFFF9B28+: test not finished"]:::calc
    E -- "no" --> N(["nothing happens"]):::out
    M --> S["stored bytes FFFF3394+"]:::calc --> D(["OBD 03 and 07,<br/>SSM"]):::out
    classDef table fill:#fef3c7,stroke:#b45309,color:#111827
    classDef calc fill:#f3f4f6,stroke:#4b5563,color:#111827
    classDef out fill:#dcfce7,stroke:#15803d,color:#111827
```

[definitions/dtc.csv](../definitions/dtc.csv) lists every record with its bit, its SSM addresses and the functions that set, clear or check it.
For 75 of the 109 active codes the function that sets it is known.

A fresh start in the emulator stores P0604 and P0607. That comes from the empty emulated RAM and EEPROM, not from the ROM.

## Interrupts and timing

[definitions/interrupts.csv](../definitions/interrupts.csv) lists every vector with its handler. The rates are from the emulator at 2000 rpm:

- Two vectors run 1000 times per second: CMT1 and one in the timer unit ATU10.
- ATU0 runs 200 times per second in two vectors.
- ATU3, ATU4 and ATU5 follow the crankshaft: injection and ignition.

[definitions/functions.csv](../definitions/functions.csv) also shows how often each function was called per second.

## EEPROM

93C66 type, 256 words of 16 bits, on SCI3, chip select port F76C bit 3 (code and emulator). ROM functions: 0x10A94 read word, 0x10B18 write word,
0x10ADA write enable and disable. Layout: [definitions/eeprom.csv](../definitions/eeprom.csv). More: [eeprom.md](eeprom.md).
