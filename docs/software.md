# How the D2UH003R engine software works

This page describes what the ECU program does with its 605 tables: which sensor goes into which table, how the results are combined and what comes out. It was written from the machine code of the stock ROM, and many of the numbers were checked by running that code in the [emulator](emulator.md).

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
- [12. Diagnostics and logging](#12-diagnostics-and-logging)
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

Six-digit addresses such as `0x0C8E0C` are tables in the ROM. Addresses that start with `FFFF` are variables in RAM, which a logger can read or the emulator can show. Shorter ones such as `0x3E038` are program functions, listed in [functions.csv](../definitions/functions.csv). Table names are the same as in the definition files, so you can search for them in RomRaider, FastECU or EcuFlash, and in [TABLES.md](../definitions/TABLES.md).

"Stock" means the unmodified ROM. Numbers in the text are stock values.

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

For every block: `sum of all 32-bit words + stored value = 0x5AA5A55A`. The sums are checked at start-up (`0x115DE`) and again while the engine runs (`0x79A80`). [`tools/checksum.py`](../tools/checksum.py) does the same calculation on a PC.

The drive-by-wire code protects itself in two more ways. Its variables are stored twice, the second time with all bits inverted. The torque and throttle functions also run on fixed test inputs with their own small tables (category *Diagnostics - Throttle Self-test*). Those tables are not tuning tables and should stay stock.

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

Code: `0x24EE0`. If the airflow sensor has failed, airflow and load come from the coolant temperature tables `0x0C266C` and `0x0C26CC`. In one other fault state the load is estimated from manifold pressure.

The ROM also holds a factory model of cylinder filling: `0x0C71A4` for low valve lift and `0x0C7440` for high lift (function `0x37824`). The program uses it to correct fuel at the moment the lift changes. It is also a useful reference for checking an airflow sensor, because it predicts load from manifold pressure and engine speed.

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

Code: `0x2F944`, base time in `0x2FE2C`. Enrichments are **added** to each other, then multiplied by the base time. Two enrichments of 10 % give 20 %, not 21 %. Only the O2 correction and the learned trim multiply the whole result. The learned trim is also used in open loop, so an error learned while cruising changes the full-throttle mixture as well.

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
- The delay before open loop runs while the pedal is above `0x0C57C0` **or** the base injection time is above `0x0C5DF8`. It starts again from zero when both are below. Its length comes from `0x0C5DE4` (atmospheric pressure).
- A separate engine protection function (`0x356FA`) can ask for at least 15 % or 25 % enrichment. The larger value wins.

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

This part is drawn in less detail than the rest. See [What is simplified or unknown](#what-is-simplified-or-unknown).

### Fuel cut

Fuel is cut on overrun and comes back below `0x0C5F94` (1000–1900 rpm depending on coolant temperature). For a gear change the transmission can also ask for less torque, and the program then switches off injection in selected cylinders (`0x0C6A24`, pattern in `0x0C60C8`).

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

The final sum, exactly as the code does it:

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

Three mechanisms react at different speeds:

| Mechanism | Code | Reaction | Range |
|---|---|---|---|
| feedback correction | `0x4130A` | at once, forgotten after recovery | 0 to −7° |
| fine learning | `0x42774` | stored for each load and rpm cell | −5° to +8°, never more than the advance IAM has taken away |
| IAM | `0x41E78` | changes in steps, affects the whole map | 0 to 1 |

- The IAM step is halved each time the direction changes, so the value settles instead of swinging.
- `base timing + knock advance × IAM` is the timing the engine really gets. With IAM = 1 the whole knock map is added.
- If the program finds a fault in the knock system, feedback goes to a fixed −5° and the learned parts are not used.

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

Code: target `0x5A460`, duty `0x59FD0`, output `0x59C3C`. The map names come from the community definitions. In this ROM the choice between "Cruise" and "Non-Cruise" depends only on the **valve lift state**, not on driving at a steady speed. At idle the target is 0°.

The program learns the duty at which each valve holds the cam still. If the duty stays outside the limits in `0x0CD3B6` and `0x0CD3D6` (about 16–57 %), the program counts it and sets a fault flag.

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

Code: `0x57378` picks the oil temperature range and `0x5767A` compares the throttle angle with the threshold table for that range. Results from the emulator, stock ROM, engine speed rising:

| Oil temperature | Table | Switch at 79° throttle | at 20° | at 12° |
|---|---|---|---|---|
| 30 °C | `0x0CCF90` | 2270 rpm | 3260 rpm | 3560 rpm |
| 80 °C | `0x0CCFD8`, in S# `0x0CD020` | 1310 rpm | 1350 rpm | 1370 rpm |
| 110 °C | `0x0CD064` | 1810 rpm | 1850 rpm | 1870 rpm |
| 120 °C | `0x0CD0A4` | 2450 rpm | 3260 rpm | 3560 rpm |

After the engine speed has reached 4000 rpm, that condition ends only below 3800 rpm. The change also waits for the timing maps (`0x0C8A7C`) and for the fuel correction (`0x0C5EAC`, `0x0C5ED8`), so that everything changes close to the moment when the valves do.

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
- The speed limiter works only from 4000 rpm. In mode I it uses the 185–190 km/h table. In S and S# it uses the 225–230 or the 255–260 km/h table, depending on a flag (`FFFF654C`).
- The torque unit is internal to the ECU. It is not Nm.
- `0x0DB9DC` has the last word. Raising a pedal map above it changes nothing.
- With the pedal on the floor in S and S#, the throttle is already almost fully open. Higher torque maps change the pedal feel there, but add hardly any air:

| Pedal to the floor, stock ROM | 2000 rpm | 2800 rpm | 3600 rpm | 4800 rpm | 6400 rpm |
|---|---|---|---|---|---|
| S and S#: torque units / throttle | 330 / 97 % | 330 / 95 % | 330 / 94 % | 330 / 91 % | 324 / 89 % |
| I: torque units / throttle | 250 / 95 % | 250 / 43 % | 250 / 34 % | 250 / 36 % | 245 / 52 % |

Mode I is limited by torque, not by the pedal. For a short time after a gear change the limit drops from 250 to 200 units and then returns in steps of one unit.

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

The fuel pump has three power levels, 33, 67 and 100 %. The program calculates fuel flow from injection time and engine speed (`0x441D6`) and compares it with two tables, `0x0C9CD0` (33 to 67 %) and `0x0C9CB8` (to 100 %), which depend on battery voltage and manifold pressure.

## 12. Diagnostics and logging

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
- The stock ROM also has a loader that takes a program into RAM over CAN: [eeprom.md](eeprom.md).

## What is simplified or unknown

- **Closed loop fuel** (section 4): the order of the blocks and the tables are from the code, but the conditions for entering closed loop and the rear sensor control are only partly traced.
- **Ignition maps A or B, C or D**: the choice inside each pair depends on a program flag (`FFFF7C98`, bit 0) and a counter. What sets the flag has not been worked out.
- **Tip-in enrichment** is calculated by separate code and is not drawn.
- **Conditions** such as failsafe states, delays and hysteresis are left out where they do not change the main path.
- The emulator runs the code, not an engine. It confirms what the program calculates from given inputs. It says nothing about how much power or knock a real engine gives.
- 10 of the 605 tables belong to modules whose purpose is not identified. Their category starts with *Unidentified*. Every table has a confidence level in [tables.csv](../definitions/tables.csv).
