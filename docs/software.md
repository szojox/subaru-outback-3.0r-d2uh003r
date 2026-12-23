# How the D2UH003R engine software works

This page describes what the ECU program does with its 605 tables: which sensor goes into which table, how the results are combined and what comes out. It was written from the machine code of the stock ROM. Many of the numbers were checked by running that code in the [emulator](emulator.md); the runs are listed in [software-checks.md](software-checks.md).

- [Reading the diagrams](#reading-the-diagrams)
- [1. Overview](#1-overview)
- [2. Memory map, start-up and checksums](#2-memory-map-start-up-and-checksums)
- [3. Airflow and engine load](#3-airflow-and-engine-load)
- [4. Fuel](#4-fuel)
- [5. Ignition timing](#5-ignition-timing)
- [6. Knock control and IAM](#6-knock-control-and-iam)
- [7. Intake cams (AVCS)](#7-intake-cams-avcs)
- [8. Valve lift switching](#8-valve-lift-switching)
- [9. Pedal, torque and throttle](#9-pedal-torque-and-throttle)
- [10. Idle](#10-idle)
- [11. Radiator fans and fuel pump](#11-radiator-fans-and-fuel-pump)
- [12. Limiters and fuel cuts](#12-limiters-and-fuel-cuts)
- [13. Diagnostics and logging](#13-diagnostics-and-logging)
- [What to watch when you tune](#what-to-watch-when-you-tune)
- [What is simplified or unknown](#what-is-simplified-or-unknown)

## Reading the diagrams

```mermaid
flowchart LR
    S(["sensor or input"]):::sensor --> T["table in ROM"]:::table --> V["calculation or variable"]:::calc --> O(["output"]):::out
    classDef sensor fill:#dbeafe,stroke:#1d4ed8,color:#111827
    classDef table fill:#fef3c7,stroke:#b45309,color:#111827
    classDef calc fill:#f3f4f6,stroke:#4b5563,color:#111827
    classDef out fill:#dcfce7,stroke:#15803d,color:#111827
```

How sure a statement is:

| Mark | Meaning |
|---|---|
| `emulator` | the original program did this in the emulator |
| `code` | read in the program only. A statement with no mark is also `code` |
| `guess` | an interpretation, not proven |

Six-digit addresses such as `0x0C8E0C` are tables in the ROM. Addresses that start with `FFFF` are variables in RAM, which a logger can read or the emulator can show. Shorter ones such as `0x3E038` are program functions, listed in [functions.csv](../definitions/functions.csv). Table names are the same as in the definition files, so you can search for them in RomRaider, FastECU or EcuFlash, and in [TABLES.md](../definitions/TABLES.md).

"Stock" means the unmodified ROM. Numbers in the text are stock values. In the term tables, "neutral" is the value that changes nothing.

Many limits are written as two numbers, for example "on at 104 °C, off below 102 °C". The gap stops the function from switching on and off all the time.

## 1. Overview

```mermaid
flowchart LR
    MAF(["mass airflow sensor"]):::sensor --> LOAD["engine load<br/>g per revolution"]:::calc
    RPM(["crank and cam sensors"]):::sensor --> LOAD
    PED(["accelerator pedal"]):::sensor --> TQ["requested torque"]:::calc
    SI(["SI-DRIVE switch"]):::sensor --> TQ
    TCU(["transmission over CAN"]):::sensor --> TQ
    TQ --> THR(["throttle motor"]):::out
    THR -. "air" .-> MAF
    LOAD --> FUEL["fuel"]:::calc --> INJ(["6 injectors"]):::out
    LOAD --> IGN["ignition timing"]:::calc --> COIL(["6 coils"]):::out
    LOAD --> CAM["cam target"]:::calc --> OCV(["cam oil valves"]):::out
    O2(["front and rear O2 sensors"]):::sensor --> FUEL
    KNK(["knock sensors"]):::sensor --> KC["knock control<br/>and IAM"]:::calc --> IGN
    KC -- "IAM" --> FUEL
    OIL(["oil temperature"]):::sensor --> LIFT["valve lift choice"]:::calc --> LV(["lift oil valves"]):::out
    LIFT --> IGN
    CAM --> IGN
    classDef sensor fill:#dbeafe,stroke:#1d4ed8,color:#111827
    classDef calc fill:#f3f4f6,stroke:#4b5563,color:#111827
    classDef out fill:#dcfce7,stroke:#15803d,color:#111827
```

Three things explain most of the behaviour:

1. **The pedal does not open the throttle directly.** It asks for torque, and other code turns that torque into a throttle angle.
2. **Fuel and timing follow engine load**, which comes from the airflow sensor and engine speed. An airflow sensor that reads low makes the mixture lean in open loop and also moves the engine to a different place in the timing maps.
3. **IAM changes both timing and fuel.** One learned number between 0 and 1 scales the knock advance and also moves the mixture between two open loop maps.
4. **The valve lift state selects whole groups of tables**: base timing, cam target, knock advance and coolant timing all have a low lift and a high lift version.
5. **Most corrections are neutral in normal driving.** With a warm engine at steady speed, final timing is base timing plus knock advance, and fuel is base time × (1 + enrichment) × closed loop correction.

## 2. Memory map, start-up and checksums

The processor is a Renesas SH7058 (big-endian) with 1 MB of flash.

| Address | Contents |
|---|---|
| `0x00000–0x01FFF` | processor vectors and boot code, not covered by the checksums below |
| `0x02000–0xBC7FF` | program, table descriptors and constants |
| `0xBC800–0xBEFFF` | drive-by-wire functions (checked in separate 2 KB blocks) |
| `0xC0000–0xDB7FF` | tables and constants |
| `0xDB800–0xDF7FF` | drive-by-wire tables (checked in separate 2 KB blocks) |
| `0xFFB80` | checksum table, 17 entries of 12 bytes, 14 of them used |
| `0xFFFF0000–` | RAM and processor registers |

The first checksum block covers `0x02000–0xFFAF7`. The other 13 cover the drive-by-wire code and tables a second time in blocks of 2 KB. One changed byte in a throttle table therefore breaks two checksums.

```mermaid
flowchart TD
    A(["power on"]):::sensor --> B["boot code"]:::calc --> C["set up RAM, ports and timers"]:::calc
    C --> D{"checksums<br/>correct?"}:::calc
    D -- "yes" --> E["normal program"]:::calc
    D -- "no" --> F["fault flag is set"]:::calc
    E --> G["timed tasks<br/>sensors, torque, throttle, idle"]:::calc
    E --> H["crank tasks<br/>injection, ignition, knock window"]:::calc
    E --> I["CAN messages<br/>transmission, dash, diagnostics"]:::calc
    E --> J["checksums and drive-by-wire<br/>self-test in the background"]:::calc
    J --> D
    classDef sensor fill:#dbeafe,stroke:#1d4ed8,color:#111827
    classDef calc fill:#f3f4f6,stroke:#4b5563,color:#111827
```

### Tasks

These are the periodic tasks of the program, measured at 2000 rpm by counting calls (`emulator`):

| Period | Starts at | Main jobs |
|---|---|---|
| 1 ms | `0x13E5A` | airflow sample, front O2 sensors |
| 4 ms | `0x13E9E` | engine speed, vehicle speed, combustion checks, valve lift choice |
| 8 ms | `0x14080` | CAN data, manifold pressure, fuel cut, open loop conditions, tip-in, idle, pedal and torque chain, most tests |
| 16 ms | `0x14900` | cruise control, fuel resume speed, cam target and cam control, fuel pump, EEPROM writes |
| 32 ms | `0x14B74` | purge, learning, radiator fan output |
| 64 ms | `0x14E60` | slow conditions, stationary rev limiter |
| 128 ms | `0x14F6A` | temperatures, coolant factor for open loop |
| 256 ms | `0x14FE4` | engine protection, slow thresholds |
| 512 ms | `0x1502E` | steady load test for the engine protection |
| every 120° of the crank | `0x1520E` | crank speed, cranking fuel |
| twice per revolution | `0x1574A` | includes the knock window |
| once per revolution | `0x15360` | engine load, injection time, wall film, final timing, knock correction, IAM |

This matters when you read a counter in the ROM. A value of 125 in an 8 ms task is one second. The same value in the crank task is 125 revolutions, so it is a shorter time at high rpm.

### Checksums

For every block: `sum of all 32-bit words + stored value = 0x5AA5A55A`. The sums are checked at start-up (`0x115DE`) and again while the engine runs (`0x79A80`). [`tools/checksum.py`](../tools/checksum.py) does the same calculation on a PC.

The drive-by-wire code protects itself in two more ways. Its variables are stored twice, the second time with all bits inverted. The torque and throttle functions also run on fixed test inputs with their own small tables (category *Diagnostics - Throttle Self-test*). Those tables are not tuning tables and should stay stock.

**Code:** checksum at start `0x115DE`, in the background `0x79A80`, message queues between tasks `0x65E0` and `0x66E0`. Interrupts: [ecu.md](ecu.md#interrupts-and-timing).

**Simplified or unknown:** what the car does after a failed checksum was not tested on a real ECU. The period of the crank tasks was measured at one engine speed.

## 3. Airflow and engine load

```mermaid
flowchart TD
    M(["MAF voltage"]):::sensor --> T1["MAF Sensor Scaling<br/>0x0CC194"]:::table --> F["airflow, g/s<br/>FFFF6A60"]:::calc
    F --> AV["average of<br/>two samples"]:::calc --> C["× intake temperature<br/>0x0C2918, 0x0C2950"]:::table
    IAT(["intake air temperature"]):::sensor --> C
    C --> LIM["upper limit by rpm<br/>0x0C2628"]:::table --> L["load = airflow × 60 / rpm<br/>limited to 4 g/rev"]:::calc
    RPM(["engine speed"]):::sensor --> L
    L --> FL["filter"]:::calc --> MP["× Engine Load Compensation (MP)<br/>0x0C2878, stock 1.0"]:::table --> OUT(["engine load<br/>FFFF6A8C"]):::out
    MAP(["manifold pressure"]):::sensor --> MP
    classDef sensor fill:#dbeafe,stroke:#1d4ed8,color:#111827
    classDef table fill:#fef3c7,stroke:#b45309,color:#111827
    classDef calc fill:#f3f4f6,stroke:#4b5563,color:#111827
    classDef out fill:#dcfce7,stroke:#15803d,color:#111827
```

### Formulas

1. `airflow average = (last sample + sample before) / 2`
2. `corrected airflow = airflow average × 0x0C2918 × 0x0C2950 + purge airflow`, not above `0x0C2628` (300 g/s)
3. `load = corrected airflow × 60 / rpm`, not above 4 g/rev
4. `filtered load = previous value + filter × (load − previous value)`, filter constant 0.06 at `0x0C2388`
5. `engine load = filtered load × 0x0C2878`

In a run with 40 g/s at 3000 rpm the program gave 0.800 g/rev, and with 80 g/s 1.600 g/rev, as the formula says. With 400 g/s the airflow stopped at 300 g/s (`emulator`).

| Term | RAM | Table or constant | Neutral |
|---|---|---|---|
| airflow | `FFFF6A60` | `0x0CC194` | – |
| intake temperature factors | `FFFF6AA4`, `FFFF6AA8` | `0x0C2918`, `0x0C2950` | 1 |
| airflow after the limit | `FFFF6A70` | `0x0C2628` | 300 g/s |
| load before the filter | `FFFF6A7C` | limit 4 g/rev | – |
| pressure factor | `FFFF6A88` | `0x0C2878` | 1, all cells in stock |
| engine load | `FFFF6A8C` | – | – |

### When the airflow sensor is not used

| Situation | Airflow | Load |
|---|---|---|
| engine not turning (`FFFF6BD0` bit 7) | `0x0C266C` by coolant temperature | – |
| cranking (`FFFF7154` bit 7) and shortly after | sensor | `0x0C26CC` by coolant temperature: 1.55 g/rev at 10 °C, 1.0 at 90 °C and above (`emulator`) |
| airflow fault flag (`FFFF8F13` bit 6) | – | `0.00264 × manifold pressure in mmHg − 0.0851`, not below 0 |

The community names of the two coolant tables contain the word "Failsafe". In this ROM they mostly serve the engine start.

**The highest measurable airflow.** The limit of 300 g/s is far above what this engine can use. The load limit of 4 g/rev is also never reached. A stock-power engine at full throttle stays near 2 g/rev.

**Code:** `0x24EE0`, airflow sample `0x25352`.

The ROM also holds a factory model of cylinder filling: `0x0C71A4` for low valve lift and `0x0C7440` for high lift (function `0x37824`). The program uses it to correct fuel at the moment the lift changes. It is also a useful reference for checking an airflow sensor, because it predicts load from manifold pressure and engine speed.

**Simplified or unknown:** a second branch keeps the load steady at very high pressure changes. Its limits are so high in stock (10 000 rpm, 160 °C coolant) that it never works. The list of fault codes behind the airflow fault flag was not traced.

## 4. Fuel

### Injection time

```mermaid
flowchart TD
    LOAD(["engine load"]):::sensor --> B["base time = 6675 µs × load<br/>FFFF7240"]:::calc
    OL["open loop enrichment"]:::calc --> SUM
    CLT["closed loop lambda target"]:::calc --> SUM
    AS["other enrichments:<br/>after start and warm-up<br/>wall film when load changes<br/>after a fuel cut<br/>hot coolant and hot intake air"]:::table --> SUM
    SUM["1 + sum of enrichments<br/>FFFF71E8, FFFF71EC<br/>one per bank"]:::calc
    B --> MUL["×"]:::calc
    SUM --> MUL
    O2["O2 correction + learned trim<br/>one per bank"]:::calc --> MUL
    MUL --> ADD["+ valve lift correction<br/>FFFF7A1C"]:::calc --> CL["limit<br/>0.6 to 262 ms"]:::calc --> LAT["+ Injector Latency<br/>0x0CC82C"]:::table --> INJ(["injectors"]):::out
    BAT(["battery voltage,<br/>manifold pressure"]):::sensor --> LAT
    classDef sensor fill:#dbeafe,stroke:#1d4ed8,color:#111827
    classDef table fill:#fef3c7,stroke:#b45309,color:#111827
    classDef calc fill:#f3f4f6,stroke:#4b5563,color:#111827
    classDef out fill:#dcfce7,stroke:#15803d,color:#111827
```

**Formulas**

1. `base time = 6675 µs × engine load`, limited to 131 ms
2. `sum = (1 + all enrichments) × FFFF723C`, limited to 0…32
3. `pulse = lift correction + sum × cylinder trims × base time × thermal factor × (O2 correction + learned trim + extra trims)`, limited to 0.6…262 ms
4. `time on the injector = pulse + latency`

This was calculated outside the emulator for six operating points and compared with the program: cruise, full throttle, hot coolant, cold engine, very high airflow. The largest difference was 0.1 µs (`emulator`).

| Enrichment (added) | RAM | Table or constant | Neutral | When it works |
|---|---|---|---|---|
| open loop or protection, the larger one | `FFFF7238` | see below | 0 | high load |
| warm-up | `FFFF7284` | `0x0C5858` × `0x0C5888` × `0x0C58BC` | 0 | coolant below 20 °C |
| after start | `FFFF7270` | start value `0x0C5A1A` or `0x0C5A3A`, decay `0x0C5A5A` | 0 | after every start, 3.5 % when warm, 30 % at −40 °C |
| after start, low rpm part | `FFFF7250` | `0x0C6276` | 0 | the first seconds, off above 6000 rpm |
| wall film | `FFFF7290` | `0x0C6384` and others | 0 | load changes; can be negative |
| hot restart | `FFFF78AC` | constants | 0 | coolant ≥ 100 °C and intake air ≥ 60 °C |
| fuel resume | `FFFF79F8` | `0x0C5E50`, `0x0C5E70` | 0 | after a fuel cut, mainly below 60 °C coolant |
| closed loop target | `FFFF799C`, `FFFF79A0` | `0x0C6C0C` to `0x0C6FD8` | 0 | closed loop, one value per bank |
| closed loop transition | `FFFF79C8`, `FFFF79CC` | – | 0 | one value per bank |

| Factor (multiplied) | RAM | Neutral |
|---|---|---|
| O2 correction, bank 1 and 2 | `FFFF72F0`, `FFFF72F4` | 1 |
| learned trim, bank 1 and 2 | `FFFF76E0`, `FFFF76E4` | 0 (added to the O2 correction) |
| cylinder trims | `FFFF7938`, `FFFF79D0` (first of six) | 1 |
| thermal factor | `FFFF78F4` | 1 |

**Hot restart:** the enrichment is 15 % from 100 °C coolant and 60 °C intake air, and 5 % from 90 °C and 50 °C. It also asks for more fuel pump power.

**Code:** `0x2F944`, base time in `0x2FE2C`, latency `0x2FE9C`, after start `0x3025A`, wall film `0x305D0`, `0x30ABE`, `0x3083E`.

Enrichments are **added** to each other, then multiplied by the base time. Two enrichments of 10 % give 20 %, not 21 %. Only the O2 correction and the learned trim multiply the whole result. The learned trim is also used in open loop, so an error learned while cruising changes the full-throttle mixture as well.

### Cranking and after start

While the engine is being cranked, injection time does not depend on engine load at all:

`cranking pulse = 0x0C6238 (coolant) × 0x0C6A78 (rpm, coolant) × 0x0C592C (manifold pressure) × 0x0C5950 (pedal) × 0x0C597C (intake air)`

| Coolant | −40 °C | −20 °C | 0 °C | 20 °C | 40 °C | 80 °C and above |
|---|---|---|---|---|---|---|
| `0x0C61D8` | 141 ms | 100 ms | 65 ms | 32 ms | 17 ms | 8.3 ms |

- The program calculated 30.2, 8.6 and 2.25 ms at −20, 20 and 80 °C with 260 mmHg in the manifold. The formula gives the same (`emulator`).
- The four coolant tables `0x0C61D8` to `0x0C6238` are chosen by a program flag and by the number of injections so far (`0x0C626C`).
- **The pedal** acts through `0x0C5950`. The factor is 1 up to 60 % pedal and 0 from 70 %, so a pedal on the floor stops the cranking fuel and clears a flooded engine.
- A first pulse on all cylinders is given only when the battery has at least 5.5 V and the coolant is at least 40 °C (`0x2F6EA`).

After the start the extra fuel decays in steps. The delay before the decay begins is in `0x0C5A8C`, the size of each step in `0x0C5A5A` and `0x0C564E`. Above 6000 rpm the after-start fuel is switched off at once.

### Fuel for load changes

Two separate functions add fuel when you open the throttle.

**Wall film** (`FFFF7290`) runs once per revolution. Part of the fuel stays on the intake port wall, so the program adds fuel when load rises and removes fuel when load falls:

`wall film = (fast part × coolant × rpm + slow part × coolant × rpm) × after-start factor`

Rising and falling load have their own tables: `0x0C62D0` to `0x0C6330` for coolant and `0x0C6436` to `0x0C6466` for rpm. Changes smaller than `0x0C6426` are ignored. One change is limited to between −0.2 and +0.2 g/rev.

**Tip-in** (`FFFF7A38`) is an extra injection, outside the normal pulse. It follows the change of throttle angle (`FFFF6978`) every 8 ms:

`tip-in = 0x0C5F1C (throttle change) × 0x0C5814 (rpm) × 0x0C5840 (pressure drop at the throttle) × 0x0C5F26 (coolant)`

| Throttle change | 0° | 10° | 15° | 20° | 30° |
|---|---|---|---|---|---|
| extra injection | 0.5 ms | 0.8 ms | 1.0 ms | 1.8 ms | 6.8 ms |

It works only when the change is at least 0.7° and the result at least 380 µs. A single pedal movement can use it at most 10 times, and only until the sum of changes reaches 44.8°. It is off during fuel cut and cranking. With a change of 8° the program gave 740 µs, as the table says (`emulator`).

**Code:** `0x2F072`, `0x2F6EA`, `0x2FF1E`, `0x301FC`, `0x3025A`, `0x308CC`, `0x37B90`.

### Choosing the open loop mixture

```mermaid
flowchart TD
    IN(["engine load, rpm"]):::sensor --> A["Primary Open Loop Fueling A<br/>0x0C6838"]:::table
    IN --> B["Primary Open Loop Fueling B<br/>0x0C6924"]:::table
    A --> MIX["B + (A − B) × (1 − IAM)"]:::calc
    B --> MIX
    IAM(["IAM<br/>FFFF3018"]):::sensor --> MIX
    MIX --> SM{"below 2 %, or CL to OL<br/>delay still running?"}:::calc
    SM -- "yes" --> Z["0"]:::calc
    SM -- "no" --> R["short ramp"]:::calc
    Z --> MAX["larger of the two"]:::calc
    R --> MAX
    P(["accelerator pedal"]):::sensor --> PM["Primary Open Loop Fueling Minimum<br/>0x0C57CC"]:::table --> SID{"SI-DRIVE mode I?"}:::calc
    SID -- "no" --> MAX
    SID -- "yes: not used" --> Z
    MAX --> MU["× coolant factor 0x0C5E00<br/>× pedal factor 0x0C66B8"]:::table --> E["commanded enrichment x<br/>FFFF785C"]:::calc
    HT(["coolant ≥ 120 °C, throttle ≥ 75°"]):::sensor --> H["Open Loop Fueling (High Coolant Temp)<br/>0x0C6678, replaces the result"]:::table --> E
    E --> LAM(["lambda = 1 / (1 + x)"]):::out
    classDef sensor fill:#dbeafe,stroke:#1d4ed8,color:#111827
    classDef table fill:#fef3c7,stroke:#b45309,color:#111827
    classDef calc fill:#f3f4f6,stroke:#4b5563,color:#111827
    classDef out fill:#dcfce7,stroke:#15803d,color:#111827
```

Code: `0x34B58`, `0x3518C`, `0x34E14`.

- With IAM = 1 only map **B** is used. With IAM = 0 only map **A** is used. In between they are blended in proportion. If you change one map, change the other as well.
- If B is richer than A at some point, the program uses B there and ignores IAM.
- The definition files show these maps as lambda. The ROM stores the enrichment `x`, so lambda 0.80 is stored as 0.25.
- With both maps rich, IAM 0, 0.5 and 1 gave 13.3, 11.7 and 10.2 % at 4500 rpm and full load (`emulator`).
- The coolant factor is 1 from 90 °C and falls to 0.79 at 20 °C and 0 at −40 °C. The warm-up enrichment is added separately.
- At full throttle and 3000 rpm the main maps are still zero at 1.6 g/rev. The 10 % enrichment there comes from the pedal table `0x0C57CC`, which starts at 58 % pedal and is full at 65 % (`emulator`).

**The delay before open loop** (`0x34E14`, every 8 ms). A counter runs while at least one of these is true, and starts again from zero when both are false:

| Input | On above | Off below |
|---|---|---|
| pedal | `0x0C57C0`: 58 % up to 3600 rpm, 0 % from 4000 rpm | 3.9 less |
| base injection time | `0x0C5DF8`: 8.7 ms at 3600 rpm, 4.5 ms at 4000 rpm, 0 from 4400 rpm | 256 µs less |

The delay is 625 counts, which is **5 seconds**, at an atmospheric pressure of 700 mmHg or more, and 6 counts at 650 mmHg or less (`0x0C5DE4`). It is skipped completely, so open loop can begin at once, in each of these cases (`0x34FA8`):

- coolant below 5 °C
- engine speed 3900 rpm or more (until it falls below 3700)
- pedal 40 % or more
- engine speed 4300 rpm or more

So in practice the delay matters only for a light pedal at low rpm.

### Engine protection

Function `0x356FA`, every 256 ms. It asks for at least 15 % enrichment, or 25 % when hotter. The larger of this value and the open loop enrichment is used, and closed loop is switched off.

| Condition | On | Off |
|---|---|---|
| time since start | 5 minutes | – |
| coolant | 104 °C | below 102 °C |
| throttle angle | above `0x0C5E38`: 50° at 2000 rpm, 15° at 2800, 10° at 3200 | below 9° |
| engine speed | 100 rpm | below 50 rpm |
| engine load above a table for vehicle speed and rpm (`0x29108`) | after a delay | below it for a delay |
| **level 25 %** | coolant 106 °C and below 4400 rpm | below 104 °C or 4600 rpm |

All conditions must be met. With 50° throttle at 3000 rpm and rising coolant temperature the enrichment changed to 15 % at 104.5 °C and 25 % at 106.3 °C, and went back to normal below 102 °C (`emulator`).

There is also a map for hot coolant (`0x0C6678`). It replaces the normal result at 120 °C and more with the throttle at 75° or more, until the throttle is below 70°.

### Closed loop and learning

```mermaid
flowchart TD
    AF(["front O2 sensors<br/>one per bank"]):::sensor --> SC["sensor scaling<br/>0x0CC2D8, 0x0CC340"]:::table --> LM["measured lambda"]:::calc
    ATM(["atmospheric pressure"]):::sensor --> PC["pressure compensation<br/>0x0C280C"]:::table --> LM
    TG["target lambda<br/>0x0C5AEA, 0x0C6C0C to 0x0C6FD8"]:::table --> ER["error"]:::calc
    LM --> ER
    RO(["rear O2 sensors"]):::sensor --> TR["slow trim of the target"]:::calc --> TG
    ER --> PI["controller<br/>gain 0x0C677C, 0x0C5B78<br/>integral 0x0C5BB4 to 0x0C5C68"]:::table --> COR(["O2 correction<br/>per bank"]):::out
    COR --> LRN["learning by airflow cell<br/>0x0C6118, 0x0C614C"]:::table --> LIM["limits by coolant temperature<br/>0x0C6158, 0x0C6178"]:::table --> TRM(["learned trim<br/>per bank, ±20 % at most"]):::out
    classDef sensor fill:#dbeafe,stroke:#1d4ed8,color:#111827
    classDef table fill:#fef3c7,stroke:#b45309,color:#111827
    classDef calc fill:#f3f4f6,stroke:#4b5563,color:#111827
    classDef out fill:#dcfce7,stroke:#15803d,color:#111827
```

**When closed loop is allowed** (`0x312B0`). All of these must be true:

| Condition | Value |
|---|---|
| coolant | −12 °C or more |
| time after start | longer than a value that depends on start coolant temperature |
| open loop enrichment and engine protection | both 0 |
| engine speed | below 5800 rpm (off above 6000) |
| pressure drop at the throttle, or engine speed | not above 610 mmHg, or below 1200 rpm |
| fuel cut | over, and a waiting counter has reached 0 (120 counts, minus 60 when the throttle opens above 4°) |
| target enrichment | below 11 % |

The same function sets three weaker permissions, which other parts of the program use, for example for learning.

**The target** (`FFFF7318`) is close to lambda 1. The tables `0x0C6C0C` to `0x0C6FD8` only move it by up to 1.4 % rich. A or C is used at low lift, B or D at high lift. During a cold start (start coolant below 20 °C) table `0x0C5AEA` adds another offset.

**The correction** is limited to between 0.7 and about 1.35. The limits also depend on the resistance of the front sensor (`0x0C5684`, `0x0C56B4`), because a cold sensor measures badly.

**The gain** is `0x0C677C (airflow, rpm)`, `0x0C5B78 (airflow)` from 1.0 at 2 g/s down to 0.12 above 80 g/s, and coolant factors that are all 1 in stock. More airflow means less delay between injector and sensor, but also a stronger effect of every step.

**Learning.** The averaged correction moves into a stored value for the present airflow cell (`0x0C6118`). The trim that is used is limited by coolant temperature:

| Coolant | up to 30 °C | 40 °C | 50 °C | 60 °C | 70 °C | 80 °C and above |
|---|---|---|---|---|---|---|
| largest learned trim | ±3 % | ±5 % | ±8 % | ±12 % | ±16 % | ±20 % |

So a large fuel error that is corrected with a hot engine is corrected only in part when the engine is cold.

**Code:** permission `0x312B0`, gains `0x3180E`, controller `0x320AE`, averages `0x31DF0`, target `0x3253C`, learning `0x3303A`, `0x32B94`.

### Overrun fuel cut

```mermaid
flowchart LR
    PED(["pedal released"]):::sensor --> C{"rpm above resume speed<br/>+ 200 rpm?"}:::calc
    RPM(["engine speed"]):::sensor --> C
    C -- "yes" --> ST["cut cylinders one after another"]:::table --> OFF(["no fuel"]):::out
    OFF --> R{"pedal pressed, or rpm<br/>below resume speed?"}:::calc
    R -- "yes" --> BACK["fuel back,<br/>timing −9.8°"]:::table --> ON(["normal running"]):::out
    classDef sensor fill:#dbeafe,stroke:#1d4ed8,color:#111827
    classDef table fill:#fef3c7,stroke:#b45309,color:#111827
    classDef calc fill:#f3f4f6,stroke:#4b5563,color:#111827
    classDef out fill:#dcfce7,stroke:#15803d,color:#111827
```

`resume speed = 0x0C5F94 (coolant) + offsets`

| Coolant | −40 to −20 °C | 0 to 30 °C | 50 °C | 60 °C | 70 °C | 80 °C and above |
|---|---|---|---|---|---|---|
| resume speed | 1650 rpm | 1900 rpm | 1500 rpm | 1300 rpm | 1100 rpm | 1000 rpm |

| Offset | Value |
|---|---|
| vehicle speed below 2 km/h | + `0x0C5FB4`, 350–600 rpm |
| engine speed falling very fast (`FFFF6C08` below −50) | + 1000 rpm |
| one load flag (read by `0x2737A`) | + 100 rpm |
| airflow offset by vehicle speed active (`FFFF8414`) | + 600 rpm |
| fault flag `FFFF8F1C` | + 5000 rpm, so overrun cut practically never starts |

**The cylinders do not go off together.** Each has its own delay, chosen by engine speed, gear and transmission state. Two typical patterns (`emulator`):

| Case | What happened |
|---|---|
| 3000 rpm, 3rd gear, transmission state not 2 or 4 | 3 cylinders at once, the other 3 after 200 ms |
| 3500 rpm, 3rd gear, transmission state 2 | one more cylinder about every 100 ms, all six off after 0.6 s |

Fuel comes back in the same way. In the first run it returned from 1000 rpm in three steps and the timing was reduced by 9.84° at that moment (`0x0C825C`). You may feel this as a light jerk at low speed (`guess`).

**Fewer cylinders for a gear change.** When the transmission asks for less torque (`FFFF65C5` = 1), the program switches off some of the next 12 injections and also retards the timing. The number comes from `0x0C6A24` and the pattern from `0x0C60C8`. This works above `0x0C6072` (1300 rpm when warm). With a request of 40 at 3500 rpm, 10 of 12 injections were off and the timing fell by 29.9° (`emulator`).

**Code:** resume speed `0x383D6`, start of the cut `0x38900`, delays `0x380D4`, cylinder flags `0x386A8`, gear change `0x3A83E`, `0x3AA3C`.

**Simplified or unknown:**

- The meaning of the transmission states 0, 1, 2 and 4 (`FFFF6488`) is not known. They come from a CAN frame.
- Rear sensor control moves the closed loop target slowly. Only its place in the program is known.
- The waiting time after start and the second cylinder trim (`0x36C2C`, `0x37518`) were read but not tested.

## 5. Ignition timing

```mermaid
flowchart TD
    IN(["engine load, rpm"]):::sensor --> M1["Base Timing A, B<br/>low valve lift, cams at target"]:::table
    IN --> M2["Base Timing C, D<br/>high valve lift, cams at target"]:::table
    IN --> M3["Base Timing E, F<br/>low valve lift, cams at rest"]:::table
    IN --> M4["Base Timing G, H<br/>high valve lift, cams at rest"]:::table
    CAM(["actual / target cam angle<br/>FFFF7D78, 0 to 1"]):::sensor --> BL
    M1 --> BL["blend<br/>A with E, B with F,<br/>C with G, D with H"]:::calc
    M2 --> BL
    M3 --> BL
    M4 --> BL
    LS(["valve lift state"]):::sensor --> SEL["choose one, smooth the change"]:::calc
    BL --> SEL
    SEL --> IDL["blend with idle timing"]:::calc --> SUM["add corrections"]:::calc
    KC["knock correction<br/>FFFF7EA4"]:::calc --> SUM
    CO["coolant 0x0C812E to 0x0C815E<br/>intake air 0x0C818C"]:::table --> SUM
    RT["other corrections,<br/>see the table below"]:::table --> SUM
    CB["cylinder balance<br/>0x0C8514 to 0x0C8730"]:::table --> SUM
    SUM --> LM["limits 0x0C7FF8, 0x0C8020<br/>then −20° to 69.65°"]:::table --> OUT(["final timing<br/>6 cylinders, FFFF7CDC"]):::out
    classDef sensor fill:#dbeafe,stroke:#1d4ed8,color:#111827
    classDef table fill:#fef3c7,stroke:#b45309,color:#111827
    classDef calc fill:#f3f4f6,stroke:#4b5563,color:#111827
    classDef out fill:#dcfce7,stroke:#15803d,color:#111827
```

Code: base maps `0x3EBC0`, choice `0x3EC88`, final sum `0x3E038`.

All eight base maps are read every time. For low lift, for example, the result is `A × k + E × (1 − k)`, where `k` is the actual cam angle divided by the target. A change made only in A–D is therefore only partly active while the cams are still moving. In the stock ROM, E–H are exact copies of A–D, so change them in pairs.

**How `k` is calculated** (`0x3EAB6`): `k = (actual angle bank 1 + bank 2) / (target bank 1 + bank 2)`, between 0 and 1. If both targets are 0, `k` falls by 0.015 per run. During cranking and with the cam control disabled, `k` is 1.

**Which pair is used** (`0x3EC88`):

| Lift | Normal | With the flag `FFFF7C98` bit 0 and a counter |
|---|---|---|
| low (`FFFF8A92` = 1) | A blended with E → `FFFF7D64` | B blended with F → `FFFF7D68` |
| high (`FFFF8A92` = 3) | C blended with G → `FFFF7D6C` | D blended with H → `FFFF7D70` |

At full throttle A and B gave the same number, and so did C and D. At light load they differ by several degrees (`emulator`). The change from one to the other is smoothed with a factor of 0.2, so it takes a few revolutions.

### Final sum

`final timing = base − FFFF7DC4 − FFFF7DD0 − FFFF7DE8 − FFFF7DD8 + all other terms`

then not below `FFFF7D14`, not above `FFFF7CF4`, and at last between −20° and 69.65°. This was calculated outside the emulator for six operating points and was equal to `FFFF7CDC` each time (`emulator`):

| Case | Base | Knock | Coolant | Intake air | Final |
|---|---|---|---|---|---|
| 2500 rpm, light load | 38.0 | +0.1 | 0 | 0 | 38.1° |
| 3000 rpm, full throttle, IAM 1 | 17.5 | +11.0 | 0 | 0 | 28.5° |
| 4500 rpm, full throttle, IAM 0.5 | 14.4 | +4.7 | 0 | 0 | 19.1° |
| 4500 rpm, full throttle, IAM 0 | 14.4 | 0 | 0 | 0 | 14.4° |
| 4500 rpm, full throttle, IAM 1, intake air 70 °C | 14.4 | +9.4 | 0 | −3.2 | 20.6° |
| 2500 rpm, coolant 0 °C | 26.6 | +0.6 | +9.8 | 0 | 37.1° |

All terms:

| Term | RAM | Sign | Where it comes from |
|---|---|---|---|
| base timing | `FFFF7D20` | + | maps above, blended with idle timing |
| coolant temperature | `FFFF7DA8` | + | `0x0C812E` to `0x0C815E`: A or C at low lift, B or D at high lift; A and B are used at idle (`FFFF828C` = 1) |
| intake air temperature | `FFFF7DAC` | + | `0x0C818C`, 0 to −6° |
| knock correction | `FFFF7EA4` | + | [section 6](#6-knock-control-and-iam) |
| catalyst heating | `FFFF7DC4` | − | `0x0C89E4`, `0x0C8A0C`, all zeros in stock |
| warm-up retard | `FFFF7DD0` | − | `0x0C9B20`, up to 15° |
| rpm damping | `FFFF7DB0` | + | `0x0C81B8` to `0x0C8248` |
| torque reduction for a gear change | `FFFF7DF0` | + (negative values) | `0x0C8278`, limits `0x0C82B4`, `0x0C82F8` |
| sudden throttle opening | `FFFF7E34` | + (negative values) | `0x0C8370` to `0x0C8498`, zeros for the automatic |
| fuel coming back after a cut | `FFFF7DDC` | + (negative values) | `0x0C825C` |
| low manifold vacuum | `FFFF7E04` | + (negative values) | `0x0C8358`, `0x0C8364` |
| cams behind their target | `FFFF7E90` | + (negative values) | `0x0C876C`, `0x0C879C`, scaled by IAM |
| cylinder balance | `FFFF7E54` | +, per cylinder | `0x0C8514` to `0x0C8730` |

Two more subtracted terms are not in the table: `FFFF7DD8`, which is zero in stock, and `FFFF7DE8`, which is a learned value from another function, 0 to 5°. Cranking and one idle state skip the sum and use a fixed value.

### When each correction works

| Correction | Conditions |
|---|---|
| idle timing | with the pedal released and low rpm; `FFFF7D24` = 0 means idle timing only, 1 means base maps only |
| coolant | always. +9.8° at −10 °C and below, 0 from 20 °C at idle and low lift |
| intake air | always. 0 up to 50 °C, −1.1° at 60 °C, −3.2° at 70 °C, −4.9° at 90 °C, −6° from 100 °C |
| rpm damping | idle only: below 1450 rpm, not more than 50 rpm above target, vehicle below 2 km/h, coolant at least 15 °C, after-start fuel finished |
| warm-up retard | start coolant between 15 and 35 °C, vehicle at least 3 km/h. It grows by 0.35° per run and falls by 0.1° per run |
| gear change | the transmission asks for less torque with a request below 60. The way back is limited by `0x3FD64` |
| fuel after a cut | −9.84° when injection starts again |
| low vacuum | 500–4000 rpm, throttle below 54°, coolant at least 60 °C, during a fast throttle opening |
| cams behind target | coolant at least 75 °C, pedal pressed, 2 s after start, below 6000 rpm |
| sudden throttle opening | manual gearbox only, all zeros for the automatic |

**The low limit** `FFFF7D14` is the larger of `0x0C7FF8` (rpm) and `0x0C8020` (coolant). When the engine is warm this is close to 0° at 2500 rpm and more. So a large retard does not give a timing of −20°. In the gear change run a retard of 29.9° left 0.04° (`emulator`).

**The high limit** `FFFF7CF4` is 69.65° in stock, which means it does nothing.

**Cylinder balance** is calculated for each cylinder and was 0 in all runs.

### Coil charging time

The time comes from `0x0CC89C` with engine speed (500–7500 rpm) and battery voltage (8–16 V), function `0x0AB7C`. At 500 rpm it is 1248 counts at 8 V and 992 counts at 12 V. The unit is a timer count. Above about 3000 rpm the time gets shorter, because there is less time between sparks.

**Code:** idle blend and base `0x3EBC0` to `0x3EC88`, coolant `0x3F224`, intake air `0x3FCFE`, damping `0x3F33A`, warm-up `0x3F960`, gear change `0x3FD64`, low vacuum `0x3FE64`, tip-in `0x40636`, cams `0x40F40`, limits `0x3DD0C`, `0x3DDC8`, sum `0x3E038`.

**Simplified or unknown:**

- What sets the flag that selects maps B, D, F and H is not known. If you tune A and C, make the same change in B and D.
- The learned value `FFFF7DE8` (0 to 5° less timing) works when the pedal is pressed. What it learns from was not traced.

## 6. Knock control and IAM

```mermaid
flowchart TD
    K(["2 knock sensors"]):::sensor --> W["knock window<br/>0x0CBEE0, 0x0CBEF0"]:::table --> LV["signal level"]:::calc
    LV --> CMP{"level above background<br/>× 3.5 to 3.9 (0x0CC4B4)?"}:::table
    CMP -- "knock" --> FBD["feedback −1.05°<br/>limit −7°"]:::calc
    CMP -- "no knock" --> FBU["feedback +0.35°<br/>after a delay, up to 0"]:::calc
    CMP --> IAM["IAM up or down, 0 to 1<br/>FFFF3018"]:::calc
    CMP --> FINE["fine learning per load and rpm cell<br/>−0.35° on knock, +0.35° without"]:::calc
    MX["Knock Correction Advance Max<br/>A 0x0C9868 low lift<br/>B 0x0C99C8 high lift"]:::table --> X["advance × IAM<br/>FFFF7EC8"]:::calc
    IAM --> X
    FBD --> SUM["sum<br/>FFFF7EA4"]:::calc
    FBU --> SUM
    X --> SUM
    FINE --> SUM
    SUM --> IGN(["ignition timing"]):::out
    IAM --> OL(["open loop mixture"]):::out
    classDef sensor fill:#dbeafe,stroke:#1d4ed8,color:#111827
    classDef table fill:#fef3c7,stroke:#b45309,color:#111827
    classDef calc fill:#f3f4f6,stroke:#4b5563,color:#111827
    classDef out fill:#dcfce7,stroke:#15803d,color:#111827
```

`knock correction = feedback + knock advance × IAM + fine learning`

| Term | RAM | Table or constant | Neutral |
|---|---|---|---|
| feedback | `FFFF7EA8` | steps `0x0C7D5C` (1.05°), `0x0C7D60` (0.35°), limit `0x0C7D58` (7°) | 0 |
| advance from the map | `FFFF7EC4` | `0x0C9868` low lift, `0x0C99C8` high lift | – |
| advance × IAM | `FFFF7EC8` | IAM `FFFF3018` | – |
| fine learning | `FFFF7ED8` | cells from `FFFF302C` | 0 |
| total | `FFFF7EA4` | – | – |

With IAM 0.5 at 3000 rpm the program added 5.52° instead of 11.05° (`emulator`).

Three mechanisms react at different speeds:

| Mechanism | Code | Reaction | Range |
|---|---|---|---|
| feedback correction | `0x4130A` | at once, forgotten after recovery | 0 to −7° |
| fine learning | `0x42774` | stored for each load and rpm cell | −5° to +8°, never more than the advance IAM has taken away |
| IAM | `0x41E78` | changes in steps, affects the whole map | 0 to 1 |

- The IAM step is halved each time the direction changes, so the value settles instead of swinging.
- `base timing + knock advance × IAM` is the timing the engine really gets. With IAM = 1 the whole knock map is added.
- After an ECU reset IAM starts at 0.5 and the step is also 0.5 (`0x4215A`). It then goes 0.5 → 1 without knock. With knock it goes 0.5 → 0, and later up in smaller steps.
- One step up needs 255 runs without knock (`0x0C89B8`). The function runs once per revolution, so this is about 8 s at 2000 rpm and 4 s at 4000 rpm, and only while the learning conditions are met.
- Fine learning goes up only as far as `(1 − IAM) × map advance`. With IAM = 1 it can therefore only take timing away.
- When fine learning is active, a knock also adds a fast part: −0.7° for each knock down to −10°, and back in steps of 0.35°.
- Feedback works only above a minimum load, which depends on engine speed, and not while idle timing is active.
- If the program finds a fault in the knock system, feedback goes to a fixed −5° and the learned parts are not used. IAM is then treated as 0.

### Finding knock

The signal of each sensor is measured only in a short window of each combustion. `0x0CBEE0` gives the start and `0x0CBEF0` the length by engine speed. Their unit, in crank degrees or time, was not worked out. The level is compared with the background noise of the same engine speed:

| Engine speed | up to 5200 rpm | 5600 rpm | 6000 rpm and above |
|---|---|---|---|
| level needed, × background (`0x0CC4B4`) | 3.5 | 3.7 | 3.9 |

The background level has a minimum (`0x0CC6F4`), so a very quiet engine does not report knock for every small noise.

### Reading a log

- **Feedback moves, fine learning is 0, IAM is 1**: short knock events, no lasting problem.
- **Fine learning stays negative in some cells**: the same load and rpm knocks again and again.
- **IAM below 1**: timing is lower everywhere, and the open loop mixture also moves toward map A.

**Code:** window `0x0B320`, feedback `0x4130A`, maps `0x41C74`, IAM `0x41E78`, reset `0x4215A`, fine learning `0x42774`, total `0x41252`.

**Simplified or unknown:** the emulator gives no real knock signal. The steps and limits in this section are from the code only.

## 7. Intake cams (AVCS)

```mermaid
flowchart TD
    IN(["engine load, rpm"]):::sensor --> C["Intake Cam Advance Angle Cruise<br/>0x0CD860, low lift"]:::table
    IN --> N["Intake Cam Advance Angle Non-Cruise<br/>0x0CDA14, high lift"]:::table
    LS(["valve lift state"]):::sensor --> SEL["choose"]:::calc
    C --> SEL
    N --> SEL
    SEL --> OT["× oil temperature 0x0CD2D6<br/>× throttle 0x0CD2F0"]:::table --> TG["target angle<br/>FFFF8C28, FFFF8C2C"]:::calc
    TG --> ER["angle error<br/>per bank"]:::calc
    ACT(["cam sensors<br/>FFFF8B6C, FFFF8B70"]):::sensor --> ER
    ER --> D["duty by error and rpm<br/>0x0CD63C, 0x0CD728"]:::table --> SUM["+"]:::calc
    H["learned holding duty<br/>FFFF8C5C"]:::calc --> SUM
    SUM --> CUR["valve current correction<br/>0x0CD5DC"]:::table --> V(["oil control valves"]):::out
    V -. "cams move" .-> ACT
    classDef sensor fill:#dbeafe,stroke:#1d4ed8,color:#111827
    classDef table fill:#fef3c7,stroke:#b45309,color:#111827
    classDef calc fill:#f3f4f6,stroke:#4b5563,color:#111827
    classDef out fill:#dcfce7,stroke:#15803d,color:#111827
```

Code: target `0x5A460`, duty `0x59FD0`, output `0x59C3C`. **Target**

`target = map (load, rpm) × throttle factor × oil temperature factor`

The oil factor is 0.1 at −40 °C, 0.5 at −20 °C, 0.9 at 0 °C and 1 from 10 °C. The throttle factor is 1 in stock. The target moves through a filter, so a jump in the map becomes a short ramp. In the emulator the stock map gave 50° at 3000 rpm with high load and 18.5° at 5500 rpm at full throttle.

The target is 0 during cranking, with some cam faults, and in neutral or park at standstill.

**Control**

| Part | Table | When |
|---|---|---|
| holding duty, learned | `FFFF8C58`, `FFFF8C5C` | always, limited to 24.4–52.8 % |
| duty by error | `0x0CD63C`, `0x0CD728` | error above 0.5° |
| duty by speed of change | all zeros | rate above 2 |
| oil temperature gain | multiplies both | – |

The control starts after a delay that depends on start coolant temperature, and only when the oil is warm enough. Before that the valves get a small fixed duty.

**Learning of the holding duty** (`0x5A88C`) needs a target above 3°, a steady target and an actual angle that does not move (less than 2° of change). The learned value then follows the duty slowly.

**Effect on timing.** While the cams move, `k` is below 1 and base timing comes partly from maps E–H. If a cam stays behind its target at high load, a separate function takes timing away (`0x40F40`, `0x0C876C`, `0x0C879C`).

The map names come from the community definitions. In this ROM the choice between "Cruise" and "Non-Cruise" depends only on the **valve lift state**, not on driving at a steady speed. At idle the target is 0°.

The program learns the duty at which each valve holds the cam still. If the duty stays outside the limits in `0x0CD3B6` and `0x0CD3D6` (about 16–57 %), the program counts it and sets a fault flag.

**Simplified or unknown:** the emulator has no oil pressure. Cam movement in the test runs was a simple model, so the runs check the calculation and not the speed of the real cams.

## 8. Valve lift switching

The intake valves have a low and a high lift. Oil pressure makes the change, so oil temperature matters.

```mermaid
stateDiagram-v2
    Low: Low lift
    High: High lift
    [*] --> Low
    Low --> High: throttle above the threshold for this rpm + 5 to 8.4°
    Low --> High: engine speed reaches 4000 rpm
    High --> Low: throttle below the threshold for this rpm
    note right of High
        Changes: base timing maps, cam target map,
        knock advance map, coolant timing table,
        fuel correction at the moment of change
    end note
```

Code: `0x57378` picks the oil temperature range and `0x5767A` compares the throttle angle with the threshold table for that range. The temperature ranges have a short overlap, so the table does not change back and forth.

**Rules**

1. At 4000 rpm and above the lift is always high. It can return to low below 3800 rpm.
2. Below that, high lift is chosen when `throttle angle ≥ threshold (rpm) + 8.4°` with cold or very hot oil, or `+ 5°` in the two middle ranges.
3. Low lift returns when the throttle angle falls below the threshold itself.
4. With the pedal released below 3800 rpm, or at standstill in neutral, low lift is chosen.
5. For a short time after the start, or after some faults, the function does not run and the lift stays fixed.
6. With warm oil (about 80 °C) there are two tables. The second is used only in SI-DRIVE mode S#.

A high throttle angle in a middle range therefore gives high lift from about 1300 rpm. For this reason most full-throttle driving uses only the high lift tables: timing C and D, cam map "Non-Cruise" and knock advance B.

Results from the emulator, stock ROM, engine speed rising:

| Oil temperature | Table | Switch at 79° throttle | at 20° | at 12° |
|---|---|---|---|---|
| 30 °C | `0x0CCF90` | 2270 rpm | 3260 rpm | 3560 rpm |
| 80 °C | `0x0CCFD8`, in S# `0x0CD020` | 1310 rpm | 1350 rpm | 1370 rpm |
| 110 °C | `0x0CD064` | 1810 rpm | 1850 rpm | 1870 rpm |
| 120 °C | `0x0CD0A4` | 2450 rpm | 3260 rpm | 3560 rpm |

After the engine speed has reached 4000 rpm, that condition ends only below 3800 rpm. The change also waits for the timing maps (`0x0C8A7C`) and for the fuel correction (`0x0C5EAC`, `0x0C5ED8`), so that everything changes close to the moment when the valves do.

**The fuel correction at the change** (`FFFF7A1C`) uses the factory filling model. The program knows how much air each lift gives at this manifold pressure and corrects the pulse for the few injections that were calculated with the old lift.

**Simplified or unknown:** the state `FFFF8A92` has the values 1 (low) and 3 (high). Other values were not seen. The effect of a stuck valve on fuel and timing was not tested.

## 9. Pedal, torque and throttle

```mermaid
flowchart TD
    PED(["accelerator pedal"]):::sensor --> LIMP["× speed limiter 0x0C25C0, 0x0DB83C, 0x0DB854<br/>or failsafe rev limiter 0x0DB830, 0x0DB848"]:::table --> P["pedal<br/>FFFF6B04"]:::calc
    SPD(["vehicle speed, rpm"]):::sensor --> LIMP
    P --> A["Requested Torque A<br/>0x0DC648"]:::table --> S["mode S"]:::calc
    P --> C["Requested Torque C<br/>0x0DCDC8"]:::table --> SS["mode S#35;"]:::calc
    P --> B["Requested Torque B<br/>0x0DCA08"]:::table --> I["mode I<br/>limited to 200 to 250 units<br/>0x0CA54C, 0x0CA60C"]:::table
    SW(["SI-DRIVE switch"]):::sensor --> SEL["chosen torque<br/>FFFF81D4"]:::calc
    S --> SEL
    SS --> SEL
    I --> SEL
    SEL --> CC["larger: cruise control torque"]:::calc
    CC --> LCAN["smaller: torque limit<br/>FFFF646C"]:::calc --> SMO["smoothing by gear, speed, rpm and mode"]:::table
    SMO --> EXT["smaller: external torque request<br/>FFFF86D0, only when active"]:::calc
    EXT --> MAX["smaller: DBW Torque - Maximum Torque (RPM)<br/>0x0DB9DC"]:::table
    MAX --> T["Target Throttle Plate Position<br/>A 0x0DBC64, not above B 0x0DC164"]:::table
    T --> ADD["+"]:::calc
    IDLE["idle throttle angle<br/>FFFF8380"]:::calc --> ADD
    ADD --> DLY["short delay"]:::calc --> MOT(["throttle motor"]):::out
    classDef sensor fill:#dbeafe,stroke:#1d4ed8,color:#111827
    classDef table fill:#fef3c7,stroke:#b45309,color:#111827
    classDef calc fill:#f3f4f6,stroke:#4b5563,color:#111827
    classDef out fill:#dcfce7,stroke:#15803d,color:#111827
```

Code, in order: `0xBCC74` pedal, `0xBE100` torque maps, `0xBDF70`, `0xBDD16` cruise, `0xBD954` and `0xBDAD6` smoothing, `0xBD7F8` external limit, `0xBD768` maximum, `0xBD650` throttle map, `0xBD348` sum.

- The speed limiter and the failsafe rev limiter act on the **pedal value**. From there the reduction passes through the whole torque path.
- The speed limiter works only from 4000 rpm. In mode I it uses the 185–190 km/h table. In S and S# it uses the 225–230 or the 255–260 km/h table, depending on a flag (`FFFF654C`). Exact values are in [section 12](#12-limiters-and-fuel-cuts).
- The torque unit is internal to the ECU. It is not Nm.
- `0x0DB9DC` has the last word. Raising a pedal map above it changes nothing.
- With the pedal on the floor in S and S#, the throttle is already almost fully open. Higher torque maps change the pedal feel there, but add hardly any air:

| Pedal to the floor, stock ROM | 2000 rpm | 2800 rpm | 3600 rpm | 4800 rpm | 6400 rpm |
|---|---|---|---|---|---|
| S and S#: torque units / throttle | 330 / 97 % | 330 / 95 % | 330 / 94 % | 330 / 91 % | 324 / 89 % |
| I: torque units / throttle | 250 / 95 % | 250 / 43 % | 250 / 34 % | 250 / 36 % | 245 / 52 % |

### The chain step by step

| Step | Function | What it does | Result |
|---|---|---|---|
| 1 | `0xBCC74` | `pedal × limiter multiplier`. During cruise control the larger of this and the cruise request | `FFFF6B04` |
| 2 | `0xBE100` | torque from map A, B or C | `FFFF81D4` |
| 3 | `0xBE76C` | in mode I not above 250 units, or 200 after a gear change | – |
| 4 | `0xBDF70` | after a mode change the torque moves in steps of at most 100 units | – |
| 5 | `0xBDD16` | larger of this and the cruise torque, smaller of this and the transmission limit | – |
| 6 | `0xBD954`, `0xBDAD6` | smoothing of fast increases | – |
| 7 | `0xBD7F8` | smaller of this and an external request, only while the request is active | – |
| 8 | `0xBD768` | smaller of this and `0x0DB9DC` | – |
| 9 | `0xBD650` | throttle angle from map A, not above map B | `FFFF8044` |
| 10 | `0xBD348` | `+ idle angle` (`FFFF8380`), then a delay line of up to 50 samples | `FFFF8060` |

**Smoothing** works only above a torque limit and from 10 km/h (off below 5 km/h). It is off in neutral and with the clutch pressed. The torque may then rise only by a fixed step per run. The step is multiplied by gear (0.63 in low gears, up to 1 in the highest) and in mode S# by a further 1.5 to 3. This is most of the difference that you feel between S and S#: the full-throttle torque is the same, but S# reaches it sooner.

**Reducing** the torque is never slowed down.

**The throttle map** has two tables. Map A gives the angle for torque and rpm. Map B is the highest allowed angle for the same point. If you raise only map A, map B still limits it.

Mode I is limited by torque, not by the pedal. For a short time after a gear change the limit drops from 250 to 200 units and then returns in steps of one unit.

**Simplified or unknown:** the source of the external request (`FFFF86D0`) is not confirmed. It can come from stability control (`guess`). The self-test compares the result of the same functions with fixed inputs, and the reaction to a wrong result was not tested on a real ECU.

## 10. Idle

```mermaid
flowchart TD
    CT(["coolant temperature"]):::sensor --> TR["Idle Speed Target A to F<br/>0x0CA7F0 to 0x0CA890"]:::table --> T["target rpm<br/>FFFF8428"]:::calc
    ST(["gear, battery, start-up phase"]):::sensor --> TR
    T --> ER["rpm error"]:::calc
    RPM(["engine speed"]):::sensor --> ER
    ER --> CON["controller<br/>0x0CB578, 0x0CB60C"]:::table --> SUM["sum of airflows"]:::calc
    BASE["base airflow by coolant"]:::table --> SUM
    LOADS["offsets: gear engaged, fans,<br/>electrical load, after start"]:::table --> SUM
    LRN["learned offset"]:::calc --> SUM
    SUM --> AF["requested idle airflow<br/>FFFF8394"]:::calc --> ANG["Idle Airflow - Throttle Angle for Airflow"]:::table --> THR(["idle throttle angle"]):::out
    ER --> IGN["fast correction<br/>through idle timing"]:::calc --> TIM(["ignition timing"]):::out
    classDef sensor fill:#dbeafe,stroke:#1d4ed8,color:#111827
    classDef table fill:#fef3c7,stroke:#b45309,color:#111827
    classDef calc fill:#f3f4f6,stroke:#4b5563,color:#111827
    classDef out fill:#dcfce7,stroke:#15803d,color:#111827
```

Code: target `0x48F24`, airflow sum `0x481B0`, angle `0x4819C`. The idle angle is added to the pedal angle all the time, not only at idle.

### Target speed

Six tables are chosen by state (`FFFF8498`):

| State | When | Table | Warm engine |
|---|---|---|---|
| 1 | cranking and the first seconds | A | 650 rpm |
| 2 | the same, with start coolant of 119 °C or more | B | 650 rpm |
| 3 | after some time with the pedal released and coolant below 119 °C, only in certain gear positions | C | 650 rpm |
| 4 | normal idle | D | 650 rpm |
| 5, 6 | a separate operating mode chosen by four flags | E, F | 900 rpm |

The highest of these values is used:

- the table for the state, by coolant temperature: 1350 rpm at −20 °C, 1225 at 20 °C, 975 at 50 °C and 650 from 80 °C (table D)
- 720 or 770 rpm in one A/C state
- 700 rpm with one of several loads switched on
- 725 rpm for a short time after the start
- 800 rpm when the battery voltage has been below 12 V (11 V with a high electrical load) for a longer time
- the start value for battery charging, 1000 rpm, which goes down after the first 1000 rpm are reached

In the emulator the target one second after the start was 1560 rpm at −20 °C, 1460 rpm at 20 °C and 1000 rpm at 50 and 90 °C. The last two are the battery charging value.

### Airflow, not throttle angle

The program adds up airflow in g/s and turns the sum into an angle at the end:

`idle airflow = base + offsets + controller + learned value`

| Term | RAM | Table or constant |
|---|---|---|
| base by coolant and state | `FFFF83B0` | `0x0CA6B0` to `0x0CA710`: 12.9 g/s at −10 °C, 11.5 at 20 °C, 3.9 from 80 °C |
| radiator fan | `FFFF8520` | `0x0CAA90`, up to 0.44 g/s |
| loads and A/C | `FFFF8524`, `FFFF8518` | constants, up to 0.7 and 1.5 g/s |
| gear engaged | `FFFF851C` | by coolant, with a ramp after the shift |
| catalyst heating | `FFFF85B8` | – |
| pedal released | `FFFF85CC` | `0x0CAC14`, `0x0CAC3C`, up to 1.5 g/s |
| rpm falling fast | `FFFF8620` | `0x0CB400`: 0.2 g/s for 100 rpm, 2 g/s for 400 rpm, 10 g/s for 800 rpm |
| controller | `FFFF841C` | `0x0CB578`, `0x0CB60C` |
| learned | `FFFF3294` | – |

**Pedal released while driving:** a minimum airflow by engine speed (`0x0CA780`, 0.3 to 25 g/s) keeps the throttle open enough. It limits the vacuum in the manifold and makes the fuel cut smoother.

**Atmospheric pressure:** the sum is multiplied by a factor (`FFFF8084`), so idle stays the same at high altitude.

### Controller

The program compares engine speed with an *expected* speed that moves toward the target through a filter, not with the target itself. After a sudden change of target the controller therefore does not fight against the engine. The correction table is different for speeds above and below the target. The correction starts only when idle has been reached and stops when the pedal is pressed.

Ignition helps the slow airflow: [rpm damping](#when-each-correction-works) changes the timing within one revolution.

### Learning

Every 2 seconds, when idle is steady, the program moves a small part of the controller output to the learned value (`0x4DBB8`). Conditions: coolant at least 80 °C, controller output between −0.3 and +0.3 g/s. After a battery reset the first steps are large (0.1) and later ones small. An idle that is a little wrong after a battery reset is normal until this is finished.

**Code:** target `0x48F24`, `0x49488`, `0x4977C`, expected speed `0x49FA8`, controller `0x4A164`, `0x4A4C8`, offsets `0x4B558`, pedal released `0x4C3F4`, falling rpm `0x4D210`, learning `0x4DBB8`, sum `0x481B0`.

**Simplified or unknown:** the flags for the loads (`0x27352`, `0x2737A`, `0x273C8`, `0x27494`) are not all matched with a switch or a relay. One controller variant in the code is switched off by a constant (`0x0C9D94` = 0).

## 11. Radiator fans and fuel pump

```mermaid
stateDiagram-v2
    direction LR
    Off: Fans off
    One: Stage 1, 41 to 70 % duty
    Two: Stage 2, 100 % duty
    [*] --> Off
    Off --> One: 95 °C
    One --> Two: 102 °C
    Two --> One: 99.9 °C
    One --> Off: 91.9 °C
```

These are stock values for three of the four threshold sets. The fourth starts stage 1 at 97 °C and stops it at 93.9 °C. Which set is used depends on operating conditions. The thresholds are single constants, not tables, so they are not among the 605 definitions.

**Duty.** In stage 1 the duty comes from `0x0CCB74` by coolant temperature. Other states use a fixed 50, 70 or 100 %, or table `0x0CCB8C`. The output is updated every 32 ms (`0x50E54`). The fans also add a little idle air, see [section 10](#10-idle).

**Fan operation after the engine is switched off** is a separate function (`0x51060`). It depends on several temperatures and ends after a counter. It was not tested.

The fuel pump has three power levels, 33, 67 and 100 %. The program calculates fuel flow from injection time and engine speed (`0x441D6`) and compares it with two tables, `0x0C9CD0` (33 to 67 %) and `0x0C9CB8` (to 100 %), which depend on battery voltage and manifold pressure.

`fuel flow = rpm / 60 × 8.81 × injection time × 0.0000108`, then a slow filter (0.99)

| Level | Change up at a flow of | Lower value at |
|---|---|---|
| 33 → 67 % | 19.1 | 5.8 |
| 67 → 100 % | 73.3 | 60.0 |

The lower values belong to low battery voltage or a small pressure difference. A change down needs a flow that is 1 unit lower. After a hot restart the flow is calculated 80 units higher, so the pump runs at full power. If you install larger injectors, this calculation is wrong, because it only knows the injection time.

### A/C compressor

The compressor is switched off for a short time when the pedal goes above `0x0C049C`. That is 30 % up to 24 km/h. From 32 km/h the value is above 100 %, so the switch-off never happens. A second threshold table (`0x0C04A8`) decides how long it stays off. The function is active from 2 km/h (`0x15F64`, `0x16084`).

## 12. Limiters and fuel cuts

Everything that can stop the engine from making more power, in one table:

| Limiter | Works by | On | Off | Checked |
|---|---|---|---|---|
| rev limit | fuel cut | 7000 rpm | below 6970 rpm | `emulator` |
| rev limit at 0 km/h | fuel cut | 5000 rpm | below 4800 rpm | `emulator` |
| long high rpm while standing | fuel cut above 1500 rpm | see below | below 1250 rpm | `emulator` |
| speed limit, mode I | pedal × 1 → 0.10 | 185–190 km/h, from 4000 rpm | below | `emulator` |
| speed limit, S and S#, flag `FFFF654C` = 1 | pedal × 1 → 0.10 | 225–230 km/h, from 4000 rpm | below | `emulator` |
| speed limit, S and S#, flag = 0 | pedal × 1 → 0.10 | 255–260 km/h, from 4000 rpm | below | `emulator` |
| failsafe rev limit | pedal × 1 → 0.10 | 4300–4700 rpm, only with certain faults | no fault | `code` |
| gear change | fewer injections and less timing | request from the transmission | end of request | `emulator` |
| mode I torque | torque limit | 250 units, 200 after a gear change | – | `emulator` |
| highest torque | `0x0DB9DC` | 227–330 units by rpm | – | `emulator` |
| engine protection | mixture 15–25 % richer | coolant 104 °C and load | below 102 °C | `emulator` |
| overrun | fuel cut by cylinder | pedal released | resume speed or pedal | `emulator` |

```mermaid
flowchart TD
    A(["rpm ≥ 7000"]):::sensor --> C["fuel cut, all cylinders"]:::calc
    B(["standing still,<br/>high rpm for a long time"]):::sensor --> C
    D(["pedal released"]):::sensor --> E["fuel cut, cylinder by cylinder"]:::calc
    F(["gear change request"]):::sensor --> G["some of 12 injections off<br/>+ less timing"]:::calc
    H(["speed limit or fault"]):::sensor --> I["pedal value × 1 to 0.10"]:::calc
    C --> INJ(["injectors"]):::out
    E --> INJ
    G --> INJ
    I --> THR(["throttle"]):::out
    classDef sensor fill:#dbeafe,stroke:#1d4ed8,color:#111827
    classDef calc fill:#f3f4f6,stroke:#4b5563,color:#111827
    classDef out fill:#dcfce7,stroke:#15803d,color:#111827
```

**Rev limit.** `0x0C5274` (7000) and `0x0C5278` (6970). **At standstill the limit is lower**: 5000 rpm on, 4800 rpm off, while vehicle speed is 0. In the emulator the cut started at 5008 rpm at 0 km/h and did not start at 3 km/h. A third limit for hot oil has values of 10 000 rpm and 200 °C and never works in stock.

**Long high rpm while standing** (`0x392C2`). It protects a standing or slowly moving car whose engine runs fast for a long time. It works with the pedal pressed, coolant at least 60 °C, no throttle fault and a vehicle speed below 6 km/h. One counter for each range runs every 64 ms:

| Engine speed | Allowed time |
|---|---|
| 5600 rpm and more | 30 s |
| 4000 rpm and more | 70 s |
| 2600 rpm and more | 300 s |

When a time has passed, fuel is cut above 1500 rpm and comes back below 1250 rpm. In the emulator the counter was set close to its limit, because a full run takes too long.

**The speed limiter is soft.** It reduces the pedal value in proportion between the two speeds and does not cut fuel. At 256.6 km/h the multiplier was 0.71 and at 258.6 km/h 0.38 (`emulator`).

**Code:** rev limit `0x38DB4`, stationary limit `0x391AC`, `0x392C2`, cut flags `0x386A8`, speed limiter `0xBCD70`.

**Simplified or unknown:** the two sources that set the flag `FFFF654C` are CAN functions. Which cars send it is not known.

## 13. Diagnostics and logging

```mermaid
flowchart LR
    T(["logger or scan tool"]):::sensor -- "CAN ID 7E0" --> R["request decoder"]:::calc
    R --> O["OBD services"]:::calc
    R --> S["SSM request A8<br/>list of addresses"]:::calc
    S --> TB["table of allowed logical addresses<br/>0x000 to 0x34F"]:::table --> V["scaled copy of a RAM variable"]:::calc
    O --> V
    V -- "CAN ID 7E8" --> T
    classDef sensor fill:#dbeafe,stroke:#1d4ed8,color:#111827
    classDef table fill:#fef3c7,stroke:#b45309,color:#111827
    classDef calc fill:#f3f4f6,stroke:#4b5563,color:#111827
```

- Over CAN this ECU answers SSM requests for **logical addresses 0x000–0x34F only**, up to 84 addresses in one request. It does not return arbitrary RAM. Parameters that other Subaru definitions read as raw RAM addresses do not work here.
- [LOGGER.md](../definitions/LOGGER.md) lists the parameters in the logger files and [RAM_VARIABLES.md](../definitions/RAM_VARIABLES.md) lists the internal variables.
- The program knows 213 fault codes, and 109 of them are enabled in the stock ROM. How they are set: [ecu.md](ecu.md#fault-codes).
- A stored fault can change how the engine runs. The program keeps one flag byte for each group of faults (`FFFF8F10` to `FFFF8F14`), and many functions in this description read those flags. A fault in the knock system gives −5°, a fault in the airflow sensor changes the load calculation, and a throttle fault starts the failsafe rev limit.
- The stock ROM also has a loader that takes a program into RAM over CAN: [eeprom.md](eeprom.md).

## What to watch when you tune

| You change | Also think of |
|---|---|
| base timing A or C | B and D, and the copies E to H. Otherwise the timing changes when the cams move or the flag changes |
| timing at full throttle | the engine is in high lift there, so C, D, G, H and knock advance B |
| knock advance maps | the final timing changes by `change × IAM`. The low lift and the high lift map are separate |
| open loop maps A and B | change both. Also the pedal table `0x0C57CC`, which sets 10 % at full pedal, and is off in mode I |
| airflow sensor scaling | load changes with it, so timing, cam targets, mixture and learning cells all move |
| injectors | the constant 6675 µs, latency `0x0CC82C`, cranking tables, the 600 µs minimum and the fuel pump calculation |
| requested torque maps | the limit `0x0DB9DC`, mode I limits, throttle map B and the smoothing |
| throttle maps | they are checked by a separate checksum block, so two checksums change |
| valve lift thresholds | whole groups of tables change at another point: timing, cams, knock advance |
| cam targets | base timing follows the actual angle through `k`. The lag correction can also take timing away |
| overrun cut and resume speed | fuel comes back together with −9.84° of timing from `0x0C825C`, so both change how smooth it feels |
| idle speed | target tables A to F, base airflow, and the loads that raise the target |
| rev limit | valve springs, knock window and dwell tables are not made for higher speeds. The dwell table ends at 7500 rpm |
| self-test tables | never. They are test data and not tuning tables |

After every change: correct the checksums, then run the ROM in the [emulator](emulator.md) before it goes into the car. The emulator finds a program that crashes or a wrong table. It cannot tell you if the engine likes the timing or the mixture. For that you need a wideband sensor and a knock log.

## What is simplified or unknown

Each section above has its own list. The most important points together:

- **Closed loop fuel** (section 4): the order of the blocks, the tables and the main conditions are from the code. The rear sensor control is only partly traced.
- **Ignition maps A or B, C or D**: the choice inside each pair depends on a program flag (`FFFF7C98`, bit 0) and a counter. What sets the flag has not been worked out.
- **Conditions** such as failsafe states, delays and hysteresis are left out where they do not change the main path.
- The emulator runs the code, not an engine. It confirms what the program calculates from given inputs. It says nothing about how much power or knock a real engine gives.
- 10 of the 605 tables belong to modules whose purpose is not identified. Their category starts with *Unidentified*. Every table has a confidence level in [tables.csv](../definitions/tables.csv).
