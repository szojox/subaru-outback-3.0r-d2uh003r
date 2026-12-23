# Emulator checks of the software description

These runs back the statements marked `emulator` in [software.md](software.md). Every run used the stock ROM and the command `transient` (see [emulator.md](emulator.md)). It runs the whole program with a turning crankshaft while chosen RAM variables follow a file.

A RAM value that is held fixed shows what the code does with it. It does not show that a real car reaches that state. No run had an exception, a reset or a watchdog event.

**Pass** means that the program did what the description says. **Open** means that something was not explained.

## How to repeat a run

The first line of the input file names the variables, the other lines give time in ms, engine speed and values. An address with `b` at the end is one byte, all others are floats:

```text
ms rpm FFFF6BF0 FFFF6C24 FFFF6BDC FFFF6E48b
0 4500 4500 4500 0 0
1400 5300 5300 5300 0 0
```

```powershell
./out/sh7058emu transient ../rom/stock.bin input.txt output.txt FFFF7AB7b
```

Common values, when a row gives no other: coolant 90 °C, oil 90 °C, intake air 20 °C, manifold 400 mmHg, atmosphere 760 mmHg, battery 14 V, 80 km/h, 4th gear, pedal 20 %, throttle 20°, IAM 1, mode S. "Full throttle" means pedal 100 %, throttle 75°, manifold 740 mmHg.

## Tasks

| Check | Method | Result |
|---|---|---|
| task periods | count the calls of every function during a run at 2000 rpm | 1000, 250, 125, 62.5, 31, 15.6, 7.8, 3.9 and 2 calls per second, and three crank tasks with 102, 67 and 33. **Pass** |

## Airflow, load and fuel

| Check | Input | Result |
|---|---|---|
| load formula | 3000 rpm, 40 and 80 g/s; 5000 rpm, 140 g/s | 0.800, 1.600 and 1.680 g/rev; the formula gives the same. **Pass** |
| airflow limit | 6000 rpm, 400 g/s | airflow 299.995 g/s, load 3.000. **Pass** |
| load at the start | 2000 rpm, 20 g/s, coolant 10 °C | 1.55 g/rev, the value of `0x0C26CC` at 10 °C, while the formula gives 0.6. **Pass** |
| base time | six runs, load 0.8 to 3.0 | 5340.7, 10677.4, 11214.0, 20024.7 µs = 6675 × load. **Pass** |
| pulse formula | cruise, full throttle, full throttle with coolant 112 °C, coolant 10 °C, 400 g/s | 5374.96, 11813.3, 12376.5, 10782.9, 22707.3 µs; calculated 5374.98, 11813.4, 12376.6, 10782.9, 22707.2. **Pass** |
| sum of enrichments | same runs | 1.0064, 1.1064, 1.1037, 1.0422, 1.1340; calculated the same. **Pass** |
| open loop minimum by pedal | 3000 rpm, 80 g/s, full throttle | main maps 0, pedal table 0.1016, result 0.1016. **Pass** |
| IAM and the open loop maps | 4500 rpm, 160 g/s, full throttle, IAM 0, 0.5, 1 | 0.1328, 0.1172, 0.1016. The middle value is the average. **Pass** |
| cranking pulse | 200 rpm, manifold 260 mmHg, coolant −20, 20, 80 °C | 30249, 8594, 2254 µs; calculated 99992 × 0.3025, 28408 × 0.3025, 8336 × 0.894 × 0.3025. **Pass** |
| tip-in | 2000 rpm, throttle change 8° in one step | 740 µs; the table gives 500 + 0.8 × 300 = 740. **Pass** |
| engine protection | 3000 rpm, throttle 50°, 5 minutes after start and steady load held; coolant 103 → 110 → 100 °C | 15 % at 104.5 °C, 25 % at 106.3 °C, 0 at 101.5 °C. **Pass** |
| the same without the held values | coolant 110 °C | no protection. The time and the steady load condition are needed. **Pass** |

## Fuel cuts and limiters

| Check | Input | Result |
|---|---|---|
| overrun, 3000 rpm | pedal released at 60 km/h, 3rd gear, transmission state not 2 or 4 | cut at once for 3 cylinders, all six 200 ms later. Fuel back at 999, 909 and 820 rpm; timing −9.84° from 992 rpm. **Pass** |
| overrun, 3500 rpm | the same, transmission state 2 | cylinders off one by one at 631, 730, 829, 928, 1036 and 1126 ms. **Pass** |
| rev limit | 6500 → 7100 → 6500 rpm | on at 7002, off at 6969 rpm. **Pass** |
| rev limit at standstill | 4500 → 5300 → 4600 rpm at 0 km/h, then at 3 km/h | 0 km/h: on at 5008, off at 4791 rpm. 3 km/h: no cut. **Pass** |
| long high rpm while standing | 5700 rpm, counter set to 512 of 469 | cut flag on. The full time of 30 s was calculated from the task period and not measured. **Pass** |
| speed limit, mode I | 178 → 195 km/h, 4800 rpm | multiplier below 1 from 185.1 km/h, 0.10 from 191 km/h. **Pass** |
| speed limit, S, flag 1 | 215 → 240 km/h | from 225.2 km/h, 0.10 from 232 km/h. **Pass** |
| speed limit, S, flag 0 | 245 → 265 km/h | from 255.1 km/h, 0.10 from 260.5 km/h. **Pass** |
| speed limit at low rpm | 215 → 265 km/h at 3800 rpm | multiplier stays 1. **Pass** |
| gear change | 3500 rpm, full throttle, request 40 for 200 ms | 10 of 12 injections off, timing term −29.88°, final timing 0.04°. After the request the timing came back in about 300 ms. **Pass** |

## Ignition

The terms were read from RAM and added up outside the emulator, then compared with `FFFF7CDC`.

| Run | Terms | Sum | ROM |
|---|---|---|---|
| 2500 rpm, 25 g/s | 38.006 + 0.091 | 38.097 | 38.097 |
| 3000 rpm, 85 g/s, full throttle | 17.453 + 11.036 | 28.489 | 28.489 |
| 4500 rpm, 160 g/s, IAM 0.5 | 14.365 + 4.702 | 19.067 | 19.067 |
| 4500 rpm, 160 g/s, IAM 0 | 14.365 | 14.365 | 14.365 |
| 4500 rpm, 160 g/s, IAM 1, intake air 70 °C | 14.365 + 9.404 − 3.164 | 20.605 | 20.606 |
| 2500 rpm, 40 g/s, coolant 0 °C | 26.631 + 0.649 + 9.844 | 37.124 | 37.124 |

All six: **Pass**.

| Check | Input | Result |
|---|---|---|
| knock advance × IAM | 3000 rpm, full throttle, IAM 1 and 0.5 | 11.05° and 5.52°. **Pass** |
| map pairs | 2500 rpm light load; 3000 rpm full throttle | A 31.6, B 38.1, C 38.0, D 40.5°; at full throttle A = B = 11.2 and C = D = 17.4°. **Pass** |

## Cams, lift and idle

| Check | Input | Result |
|---|---|---|
| cam target | 3000 rpm full throttle, 5500 rpm full throttle, idle | 50.0°, 18.5°, 0°. **Pass** |
| cam angle and base timing | cams follow the target by a simple model | `k` = 1 after the cams reached the target. **Pass** |
| lift change | oil 90 °C, full throttle, engine speed rising | high lift from 1318 rpm. More temperatures are in [software.md](software.md#8-valve-lift-switching). **Pass** |
| idle target | 900 rpm, coolant −20, 20, 50, 90 °C, 1.3 s after the start | 1560, 1460, 1000, 1000 rpm. **Pass** |

## Not tested

- Knock detection, feedback, IAM steps and fine learning. The emulator has no knock signal.
- Closed loop control and learning over a long time.
- Fan operation after the engine is off, A/C switching, hot restart fuel.
- Idle control with a real engine. The engine speed in the runs comes from the file and does not react.
- Stability control requests, failsafe rev limit, a second fault at the same time.
