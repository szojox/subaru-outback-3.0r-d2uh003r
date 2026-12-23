# Logger parameters

Generated from [logger_parameters.csv](logger_parameters.csv). These are the addresses that this ECU answers over CAN (ISO 15765, 500 kbit/s, request `7E0`, reply `7E8`).

- One SSM request (`A8`) may hold at most 84 addresses. All SSM parameters below take 35, so they fit in one request.
- SSM answers only for addresses `0x000000`-`0x00034F`. Raw RAM addresses (`FFFFxxxx`) are not available over CAN.
- `x` in the formula is the raw big-endian number.

| Protocol | ID | Address | Bytes | Name | Formula | Unit | Note |
|---|---|---|---|---|---|---|---|
| SSM | P8 | `0x00E` | 2 | Engine Speed | `x*0.25` | rpm | Engine speed |
| SSM | P9 | `0x010` | 1 | Vehicle Speed | `x` | km/h | Vehicle speed |
| SSM | U101 | `0x029` | 1 | Accelerator Pedal | `x*100/255` | % | Accelerator pedal position |
| SSM | P13 | `0x015` | 1 | Throttle Opening | `x*100/255` | % | 100 % = 80 degrees |
| SSM | P12 | `0x013` | 2 | Mass Airflow | `x*0.01` | g/s | Airflow after the sensor scaling |
| SSM | P18 | `0x01D` | 1 | MAF Sensor Voltage | `x*0.02` | V | Mass airflow sensor voltage |
| SSM | U102 | `0x00D` | 1 | Manifold Absolute Pressure | `x` | kPa | Manifold absolute pressure |
| SSM | P24 | `0x023` | 1 | Atmospheric Pressure | `x` | kPa | Atmospheric pressure |
| SSM | U103 | `0x046` | 1 | Lambda Bank 1 (SSM) | `x/128` | lambda | Front oxygen sensor; the OBD value (PID 34) has a finer resolution |
| SSM | U104 | `0x047` | 1 | Lambda Bank 2 (SSM) | `x/128` | lambda | Front oxygen sensor; the OBD value (PID 38) has a finer resolution |
| SSM | P3 | `0x009` | 1 | AF Correction Bank 1 | `x*100/128-100` | % | Short term fuel correction |
| SSM | P4 | `0x00A` | 1 | AF Learning Bank 1 | `x*100/128-100` | % | Long term fuel correction |
| SSM | U105 | `0x00B` | 1 | AF Correction Bank 2 | `x*100/128-100` | % | Short term fuel correction |
| SSM | U106 | `0x00C` | 1 | AF Learning Bank 2 | `x*100/128-100` | % | Long term fuel correction |
| SSM | U107 | `0x020` | 1 | Injector Pulse Width Bank 1 | `x*0.256` | ms | Injector pulse width |
| SSM | U108 | `0x021` | 1 | Injector Pulse Width Bank 2 | `x*0.256` | ms | Injector pulse width |
| SSM | U109 | `0x011` | 1 | Ignition Timing | `x*0.5-64` | deg | Ignition timing before top dead center |
| SSM | U110 | `0x0F9` | 1 | IAM | `x/16` | multiplier | Ignition advance multiplier: 1 = full advance; lower after knock |
| SSM | U111 | `0x028` | 1 | Knock Correction Advance | `x*0.5-64` | deg | Advance from the knock map plus the stored fine learning |
| SSM | U112 | `0x199` | 1 | Fine Knock Learning | `x*0.25-32` | deg | Stored fine knock learning applied now |
| SSM | U113 | `0x11E` | 1 | Valve Lift State | `x` | state | 1 = low lift; 3 = high lift |
| SSM | U114 | `0x03C` | 1 | AVCS Angle Bank 1 | `x-50` | deg | Measured intake cam advance |
| SSM | U115 | `0x03D` | 1 | AVCS Angle Bank 2 | `x-50` | deg | Measured intake cam advance |
| SSM | U116 | `0x03E` | 1 | AVCS Valve Duty Bank 1 | `x*100/255` | % | Cam control valve duty |
| SSM | U117 | `0x03F` | 1 | AVCS Valve Duty Bank 2 | `x*100/255` | % | Cam control valve duty |
| SSM | P2 | `0x008` | 1 | Coolant Temperature | `x-40` | C | Engine coolant temperature |
| SSM | U118 | `0x113` | 1 | Oil Temperature | `x-40` | C | Engine oil temperature |
| SSM | P11 | `0x012` | 1 | Intake Air Temperature | `x-40` | C | Intake air temperature |
| SSM | P17 | `0x01C` | 1 | Battery Voltage | `x*0.08` | V | Battery voltage |
| SSM | U119 | `0x016` | 2 | Rear O2 Voltage Bank 1 | `x*0.005` | V | Rear oxygen sensor voltage |
| SSM | U120 | `0x01A` | 2 | Rear O2 Voltage Bank 2 | `x*0.005` | V | Rear oxygen sensor voltage |
| OBD | PID12 | `0x0C` | 2 | Engine Speed (OBD) | `x*0.25` | rpm | Mode 01 PID 0C |
| OBD | PID13 | `0x0D` | 1 | Vehicle Speed (OBD) | `x` | km/h | Mode 01 PID 0D |
| OBD | PID16 | `0x10` | 2 | Mass Airflow (OBD) | `x*0.01` | g/s | Mode 01 PID 10 |
| OBD | PID14 | `0x0E` | 1 | Ignition Timing (OBD) | `x*0.5-64` | deg | Mode 01 PID 0E |
| OBD | PID68 | `0x44` | 2 | Commanded Lambda (OBD) | `x/32768` | lambda | Mode 01 PID 44; target mixture including open loop enrichment. This ECU answers with 2 bytes; FastECU expects 4 and may skip it |
| OBD | PID52 | `0x34` | 4 | Lambda Bank 1 (OBD) | `x/2147483648` | lambda | Mode 01 PID 34; the first two bytes are lambda and the other two the sensor current |
| OBD | PID56 | `0x38` | 4 | Lambda Bank 2 (OBD) | `x/2147483648` | lambda | Mode 01 PID 38; the first two bytes are lambda and the other two the sensor current |
