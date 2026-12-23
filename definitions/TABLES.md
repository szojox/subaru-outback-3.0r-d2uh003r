# All tables in ROM D2UH003R

605 tables in 87 categories. Generated from [tables.csv](tables.csv), which also holds the axis addresses, conversion formulas, functions and descriptors.

- **Confidence**: high = the role follows directly from the code or from the community definition; medium = probable; low = only the inputs and outputs are certain.
- **Size** is columns × rows. **Range** is the lowest and highest stock value.
- Names marked with * come from the RomRaider community definitions. All other names were read from the code and are not the manufacturer's.
- “ECU units” means that the physical unit is not known.

## Categories

- [Air Conditioning](#air-conditioning) (2)
- [Atmospheric Pressure Estimation](#atmospheric-pressure-estimation) (3)
- [Camshaft Position Sensors](#camshaft-position-sensors) (2)
- [Crankshaft Sensor](#crankshaft-sensor) (1)
- [Cruise Control](#cruise-control) (33)
- [Diagnostics - Catalyst and O2 Sensors](#diagnostics---catalyst-and-o2-sensors) (8)
- [Diagnostics - Fuel System](#diagnostics---fuel-system) (5)
- [Diagnostics - Misfire](#diagnostics---misfire) (45)
- [Diagnostics - Sensors (module 0x76)](#diagnostics---sensors-module-0x76) (1)
- [Diagnostics - Thermostat](#diagnostics---thermostat) (1)
- [Diagnostics - Throttle](#diagnostics---throttle) (2)
- [Diagnostics - Throttle Self-test](#diagnostics---throttle-self-test) (20)
- [Drive-by-Wire - External Torque Request](#drive-by-wire---external-torque-request) (3)
- [Drive-by-Wire - Pedal Smoothing](#drive-by-wire---pedal-smoothing) (8)
- [Drive-by-Wire - Torque](#drive-by-wire---torque) (16)
- [Drive-by-Wire Throttle (DBW)](#drive-by-wire-throttle-dbw) (7)
- [Evaporative Purge](#evaporative-purge) (11)
- [Failsafe Rev Limiter](#failsafe-rev-limiter) (2)
- [Fuel Pump](#fuel-pump) (2)
- [Fueling - AF Correction / Learning](#fueling---af-correction--learning) (5)
- [Fueling - After Fuel Resume](#fueling---after-fuel-resume) (2)
- [Fueling - After Start](#fueling---after-start) (13)
- [Fueling - CL/OL Transition](#fueling---clol-transition) (3)
- [Fueling - Closed Loop](#fueling---closed-loop) (24)
- [Fueling - Cranking](#fueling---cranking) (17)
- [Fueling - Fuel Cut](#fueling---fuel-cut) (4)
- [Fueling - Injection](#fueling---injection) (9)
- [Fueling - Injectors](#fueling---injectors) (1)
- [Fueling - Primary Open Loop](#fueling---primary-open-loop) (6)
- [Fueling - Rear O2 Control](#fueling---rear-o2-control) (23)
- [Fueling - Thermal Protection](#fueling---thermal-protection) (4)
- [Fueling - Tip-in Enrichment](#fueling---tip-in-enrichment) (7)
- [Fueling - Transmission Torque Reduction](#fueling---transmission-torque-reduction) (3)
- [Fueling - Valve Lift Change](#fueling---valve-lift-change) (3)
- [Fueling - Wall Film (Transient)](#fueling---wall-film-transient) (19)
- [Idle - After-start Airflow](#idle---after-start-airflow) (13)
- [Idle - Airflow](#idle---airflow) (27)
- [Idle - Catalyst Heating Airflow](#idle---catalyst-heating-airflow) (2)
- [Idle - Controller](#idle---controller) (5)
- [Idle - Cranking Airflow](#idle---cranking-airflow) (4)
- [Idle - Learning](#idle---learning) (5)
- [Idle - Pedal Release Airflow](#idle---pedal-release-airflow) (4)
- [Idle - Stall Protection](#idle---stall-protection) (3)
- [Idle - Supervision](#idle---supervision) (1)
- [Idle - Target RPM](#idle---target-rpm) (6)
- [Idle - Transmission Load Airflow](#idle---transmission-load-airflow) (5)
- [Idle Control](#idle-control) (6)
- [Ignition Coils](#ignition-coils) (1)
- [Ignition Timing - Advance](#ignition-timing---advance) (13)
- [Ignition Timing - Cam Angle](#ignition-timing---cam-angle) (4)
- [Ignition Timing - Catalyst Heating](#ignition-timing---catalyst-heating) (4)
- [Ignition Timing - Compensation](#ignition-timing---compensation) (5)
- [Ignition Timing - Cylinder Balance](#ignition-timing---cylinder-balance) (12)
- [Ignition Timing - Fuel Resume](#ignition-timing---fuel-resume) (1)
- [Ignition Timing - Idle](#ignition-timing---idle) (7)
- [Ignition Timing - Knock Control](#ignition-timing---knock-control) (3)
- [Ignition Timing - Limits](#ignition-timing---limits) (6)
- [Ignition Timing - RPM Damping](#ignition-timing---rpm-damping) (4)
- [Ignition Timing - Tip-in Damping](#ignition-timing---tip-in-damping) (32)
- [Ignition Timing - Transmission Request](#ignition-timing---transmission-request) (5)
- [Ignition Timing - Vacuum](#ignition-timing---vacuum) (2)
- [Ignition Timing - Valve Lift Change](#ignition-timing---valve-lift-change) (1)
- [Ignition Timing - Warm-up](#ignition-timing---warm-up) (1)
- [Knock Sensor](#knock-sensor) (5)
- [Mass Airflow / Engine Load](#mass-airflow--engine-load) (8)
- [Miscellaneous - Sensor Scalings](#miscellaneous---sensor-scalings) (2)
- [Miscellaneous - Thresholds](#miscellaneous---thresholds) (1)
- [O2 Sensors - Front](#o2-sensors---front) (2)
- [O2 Sensors - Front Heater](#o2-sensors---front-heater) (8)
- [O2 Sensors - Rear Heater](#o2-sensors---rear-heater) (8)
- [OBD Reported Values](#obd-reported-values) (3)
- [Radiator Fans](#radiator-fans) (1)
- [Sensor Scalings and Filters](#sensor-scalings-and-filters) (5)
- [Throttle - Position](#throttle---position) (1)
- [Torque Model](#torque-model) (6)
- [Transmission / Torque](#transmission--torque) (7)
- [Unidentified - Combustion (module 0x3C)](#unidentified---combustion-module-0x3c) (2)
- [Unidentified - Electrical Load (module 0x17)](#unidentified---electrical-load-module-0x17) (3)
- [Unidentified - Misc (module 0x24)](#unidentified---misc-module-0x24) (1)
- [Unidentified - Misc (module 0x2B)](#unidentified---misc-module-0x2b) (1)
- [Unidentified - Misc (module 0x4E)](#unidentified---misc-module-0x4e) (1)
- [Unidentified - PWM Output (module 0x56)](#unidentified---pwm-output-module-0x56) (2)
- [Valve Lift - Oil Valve Control](#valve-lift---oil-valve-control) (4)
- [Valve Lift - Switching](#valve-lift---switching) (5)
- [Variable Valve Timing (AVCS)](#variable-valve-timing-avcs) (27)
- [Vehicle Speed Limiter](#vehicle-speed-limiter) (3)
- [Volumetric Efficiency](#volumetric-efficiency) (2)

## Air Conditioning

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C049C` | A/C - Compressor Cutoff at High Pedal - Pedal Threshold A | high | uint16 | 1×2 | 30 … 112.059 | % | Vehicle Speed | `FFFF6340` |
| `0x0C04A8` | A/C - Compressor Cutoff at High Pedal - Pedal Threshold B | high | uint16 | 1×2 | 30 … 112.059 | % | Vehicle Speed | `FFFF6344` |

## Atmospheric Pressure Estimation

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C27D0` | Baro Estimation - Minimum Throttle Angle for Estimation | high | uint16 | 1×15 | 10.58 … 47.33 | deg | Engine Speed | `FFFF6EE4` |
| `0x0C27F8` | Baro Estimation - Estimation Filter Factor | high | uint16 | 1×2 | 0.005 … 0.5 | factor | Input (RAM FFFF6EE0) | `FFFF6EDC` |
| `0x0C2A0C` | Baro Estimation - Pressure Drop Across Throttle | high | uint8 | 15×31 | 0 … 100 | mmHg | Engine Speed and Throttle Angle | `FFFF6EE0` |

## Camshaft Position Sensors

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CC758` | Cam Sensor - Sensor Delay (RPM) - Bank 1 | medium | float | 1×15 | 0 … 2.35 | counter | Engine Speed |  |
| `0x0CC7D0` | Cam Sensor - Sensor Delay (RPM) - Bank 2 | medium | float | 1×15 | 0 … 2.74 | counter | Engine Speed |  |

## Crankshaft Sensor

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C281C` | Crank Sensor - Instantaneous RPM Factor | medium | float | 1×2 | 1 … 1 | factor | Engine Speed | `FFFF6DFC` |

## Cruise Control

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C1860` | Cruise - Integral Term Speed Error Lower Limit | high | uint16 | 1×6 | -0.00122074 … -0.00122074 | km/h | Vehicle Speed | `FFFF679C` |
| `0x0C1884` | Cruise - Integral Term Speed Error Upper Limit | high | uint16 | 1×6 | 0.0012207 … 0.0012207 | km/h | Vehicle Speed | `FFFF67A0` |
| `0x0C18CC` | Cruise - Integral Term (Speed Error) | high | uint16 | 1×15 | -249.999 … 249.999 | ECU units | Speed Error | `FFFF6768` |
| `0x0C1910` | Cruise - Integral Term Multiplier (Vehicle Speed) | high | uint16 | 1×9 | 0.700206 … 2.00003 | multiplier | Vehicle Speed | `FFFF6770` |
| `0x0C1930` | Cruise - Full Load Vacuum Threshold | medium | uint16 | 1×3 | 50.0008 … 50.0008 | mmHg | Input (RAM FFFFBEB0) |  |
| `0x0C1948` | Cruise - Flag 6744 Torque Threshold | medium | uint16 | 1×4 | 320 … 320 | ECU torque units | Vehicle Speed |  |
| `0x0C1974` | Cruise - Additional Torque on Engagement | medium | uint16 | 1×9 | 0.800793 … 6.00107 | ECU units | Vehicle Speed | `FFFF67B4` |
| `0x0C19C4` | Cruise - Proportional Term (Speed Error) | high | uint16 | 1×15 | -0.241016 … 0.241016 | ECU units | Speed Error | `FFFF6784` |
| `0x0C1A08` | Cruise - Proportional Term Multiplier (Vehicle Speed) | high | uint16 | 1×9 | 0.500008 … 2.00003 | multiplier | Vehicle Speed | `FFFF678C` |
| `0x0C1A30` | Cruise - Proportional Term Multiplier (Manifold Pressure) | high | uint16 | 1×5 | 1.00002 … 1.00002 | multiplier | Manifold Pressure | `FFFF6790` |
| `0x0C1A4C` | Cruise - Torque Limit Compensation (Atmospheric Pressure) | high | uint16 | 1×4 | 1 … 1 | ECU torque units | Atmospheric Pressure | `FFFF6754` |
| `0x0C1A68` | Cruise - Speed Error for Downshift | medium | uint16 | 1×5 | 0.321569 … 0.321569 | ECU units | Input |  |
| `0x0C1A8C` | Cruise - Gear Factor A (read directly by address) | medium | float | 1×6 | 1 … 1 | factor | Gear |  |
| `0x0C1ABC` | Cruise - Initial Torque Gear Factor (read directly by address) | high | float | 1×6 | 1 … 1 | factor | Gear |  |
| `0x0C1AEC` | Cruise - Proportional Term Gear Factor (read directly by address) | high | float | 1×6 | 1 … 1 | factor | Gear |  |
| `0x0C1B2C` | Cruise - Output to Pedal Request Conversion A | high | float | 1×10 | 0 … 100 | ECU units | Input |  |
| `0x0C1B7C` | Cruise - Output to Pedal Request Conversion B | high | float | 1×10 | 0 … 100 | ECU units | Input |  |
| `0x0C1BB0` | Cruise - Set Speed Change While Coasting (SET Button) | medium | float | 1×3 | 100 … 100 | km/h | Vehicle Speed |  |
| `0x0C1BC8` | Cruise - Set Speed Change While Accelerating (RES Button) | medium | float | 1×3 | 12 … 12 | km/h | Vehicle Speed |  |
| `0x0C1BE0` | Cruise - Set Speed Step While Button Held A | medium | float | 1×3 | 0.29 … 0.29 | km/h | Vehicle Speed | `FFFF681C` |
| `0x0C1BF8` | Cruise - Set Speed Step While Button Held B | medium | float | 1×3 | 0.29 … 0.29 | km/h | Vehicle Speed | `FFFF6820` |
| `0x0C1C10` | Cruise - Set Speed Offset A | medium | float | 1×3 | 0 … 0 | km/h | Vehicle Speed | `FFFF688C` |
| `0x0C1C28` | Cruise - Set Speed Offset B | medium | float | 1×3 | 0 … 0 | km/h | Vehicle Speed | `FFFF6890` |
| `0x0C1C74` | Cruise - Integral Term Multiplier (Speed Error, Acceleration) | high | uint16 | 9×7 | 0.999467 … 3.99939 | multiplier | Input (RAM FFFF66F4) and Input (RAM FFFF66FC) | `FFFF6794` |
| `0x0C1D1C` | Cruise - Integral Term Multiplier (Manifold Pressure, RPM) | high | uint16 | 5×5 | 1.00002 … 1.60012 | multiplier | Manifold Pressure and Engine Speed | `FFFF6774` |
| `0x0C1D94` | Cruise - Speed Holding Torque (Vehicle Speed, Gear) - Manual | high | uint16 | 11×6 | 5.69833 … 265.302 | ECU units | Vehicle Speed and Gear | `FFFF6730` |
| `0x0C1E5C` | Cruise - Speed Holding Torque (Vehicle Speed, Gear) - Automatic | high | uint16 | 11×6 | 5.69833 … 265.302 | ECU units | Vehicle Speed and Gear | `FFFF6730` |
| `0x0C1F08` | Cruise - Initial Torque on Engagement - Below Set Speed | high | uint16 | 5×5 | 2.00198 … 125.002 | ECU units | Vehicle Speed and Input (RAM FFFF66F4) | `FFFF677C` |
| `0x0C1F64` | Cruise - Initial Torque - Slightly Below Set Speed | high | uint16 | 5×5 | 0 … 2.99809 | ECU units | Vehicle Speed and Input (RAM FFFF66F4) | `FFFF6780` |
| `0x0C1FD8` | Cruise - Proportional Term Multiplier (Speed Error, Acceleration) | high | uint16 | 9×7 | 0.999467 … 26.4149 | multiplier | Input (RAM FFFF66F4) and Input (RAM FFFF66FC) | `FFFF6798` |
| `0x0C20A0` | Cruise - Torque to Throttle Opening Conversion | high | uint16 | 7×11 | 0 … 100 | % | Engine Speed and Input (RAM FFFF6724) |  |
| `0x0C2154` | Cruise - Acceleration While Returning to Set Speed (RESUME) | medium | uint16 | 3×3 | 5 … 12 | ECU units | Speed Error and Set Speed |  |
| `0x0C218C` | Cruise - Vehicle Speed Filter | medium | float | 4×5 | 0.25 … 0.8 | factor | Input (RAM FFFF669C) and Input (RAM FFFF66FC) |  |

## Diagnostics - Catalyst and O2 Sensors

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C3E58` | Catalyst Test - Weight 9100 - Bank 1, Test A | medium | uint16 | 1×5 | 0.498047 … 1.00098 | factor | Input (RAM FFFF905C) | `FFFF9100` |
| `0x0C3E78` | Catalyst Test - Weight 9100 - Bank 1, Test B | medium | uint16 | 1×5 | 1.00098 … 1.00098 | factor | Input (RAM FFFF905C) | `FFFF9100` |
| `0x0C3E98` | Catalyst Test - Weight 9104 - Bank 2, Test A | medium | uint16 | 1×5 | 0.498047 … 1.00098 | factor | Input (RAM FFFF9060) | `FFFF9104` |
| `0x0C3EB8` | Catalyst Test - Weight 9104 - Bank 2, Test B | medium | uint16 | 1×5 | 1.00098 … 1.00098 | factor | Input (RAM FFFF9060) | `FFFF9104` |
| `0x0C3ED0` | Catalyst Test - Weight 90EC - Bank 1, Test A | medium | uint16 | 1×3 | 0.131836 … 1.00098 | factor | Input (RAM FFFF8D08) | `FFFF90EC` |
| `0x0C3EE4` | Catalyst Test - Weight 90EC - Bank 1, Test B | medium | uint16 | 1×3 | 0.131836 … 1.00098 | factor | Input (RAM FFFF8D08) | `FFFF90EC` |
| `0x0C3EF8` | Catalyst Test - Weight 90F0 - Bank 2, Test A | medium | uint16 | 1×3 | 0.131836 … 1.00098 | factor | Input (RAM FFFF8D24) | `FFFF90F0` |
| `0x0C3F0C` | Catalyst Test - Weight 90F0 - Bank 2, Test B | medium | uint16 | 1×3 | 0.131836 … 1.00098 | factor | Input (RAM FFFF8D24) | `FFFF90F0` |

## Diagnostics - Fuel System

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C421C` | Fuel System Test - Deviation at Commanded Enrichment | medium | uint16 | 1×5 | 0.844971 … 1.06006 | ratio | Commanded Enrichment | `FFFF9778` |
| `0x0C423C` | Fuel System Test - Expected Sensor Response at Commanded Enrichment | medium | uint16 | 1×5 | 0.670044 … 2 | ratio | Commanded Enrichment | `FFFF9594` |
| `0x0C4270` | Fuel System Test - Minimum Load for Correction Check | high | uint16 | 1×10 | 0.280029 … 0.349976 | g/rev | Engine Speed | `FFFF8FC4` |
| `0x0C42A0` | Fuel System Test - Total Correction Upper Limit (Airflow) - Too Lean | high | uint16 | 1×7 | 1.26501 … 1.40002 | ratio | Airflow | `FFFF8F9C` |
| `0x0C42CC` | Fuel System Test - Total Correction Lower Limit (Airflow) - Too Rich | high | uint16 | 1×7 | 0.599976 … 0.734985 | ratio | Airflow | `FFFF8FA0` |

## Diagnostics - Misfire

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C3BF8` | Misfire - Rapid Manifold Pressure Change Threshold A | high | uint8 | 1×10 | 11 … 30 | mmHg | Engine Speed | `FFFF9760` |
| `0x0C3C2C` | Misfire - Rapid Manifold Pressure Change Threshold B | high | uint8 | 1×10 | 7 … 15 | mmHg | Engine Speed | `FFFF9764` |
| `0x0C3C70` | Misfire - Rapid Manifold Pressure Change Threshold C | high | uint8 | 1×14 | 7 … 15 | mmHg | Engine Speed | `FFFF9768` |
| `0x0C3CA0` | Misfire - Comparison Factor 91C0 - Mode 1 | medium | uint8 | 1×8 | 0 … 0.609375 | factor | Engine Speed | `FFFF91C0` |
| `0x0C3CC8` | Misfire - Comparison Factor 91C0 - Mode 0 | medium | uint8 | 1×8 | 0 … 0.5 | factor | Engine Speed | `FFFF91C0` |
| `0x0C3CE8` | Misfire - Comparison Factor 91C4 - Mode 1 | medium | uint8 | 1×6 | 0.328125 … 0.632812 | factor | Engine Speed | `FFFF91C4` |
| `0x0C3D08` | Misfire - Comparison Factor 91C8 - Mode 1 | medium | uint8 | 1×6 | 0.601562 … 0.617188 | factor | Engine Speed | `FFFF91C8` |
| `0x0C3D28` | Misfire - Comparison Factor 91C4 - Mode 0 | medium | uint8 | 1×6 | 0.203125 … 0.601562 | factor | Engine Speed | `FFFF91C4` |
| `0x0C3D48` | Misfire - Comparison Factor 91C8 - Mode 0 | medium | uint8 | 1×6 | 0.273438 … 0.601562 | factor | Engine Speed | `FFFF91C8` |
| `0x0C3D68` | Misfire - Comparison Factor 91CC - Mode 1 | medium | uint8 | 1×6 | 0.421875 … 0.601562 | factor | Engine Speed | `FFFF91CC` |
| `0x0C3D88` | Misfire - Comparison Factor 91D0 - Mode 1 | medium | uint8 | 1×6 | 0.601562 … 0.601562 | factor | Engine Speed | `FFFF91D0` |
| `0x0C3DA8` | Misfire - Comparison Factor 91CC - Mode 0 | medium | uint8 | 1×6 | 0.179688 … 0.601562 | factor | Engine Speed | `FFFF91CC` |
| `0x0C3DC8` | Misfire - Comparison Factor 91D0 - Mode 0 | medium | uint8 | 1×6 | 0.421875 … 0.601562 | factor | Engine Speed | `FFFF91D0` |
| `0x0C3E04` | Misfire - RPM Zone Index for Crank Wheel Learning | medium | uint8 | 1×13 | 0 … 12 | ECU units | Engine Speed | `FFFF9617`, `FFFF9781` |
| `0x0C3F3C` | Misfire - Minimum Manifold Pressure A | high | uint16 | 1×10 | 175 … 272 | mmHg | Engine Speed | `FFFF91BC` |
| `0x0C3F88` | Misfire - Minimum Manifold Pressure B | high | uint16 | 1×14 | 175 … 302 | mmHg | Engine Speed | `FFFF91BC` |
| `0x0C3FA4` | Misfire - Threshold Multiplier (Coolant Temp) - Copy 1 (unused) | medium | uint16 | 1×16 | 1 … 4.93994 | multiplier | Coolant Temp |  |
| `0x0C3FC4` | Misfire - Threshold Multiplier (Coolant Temp) - Copy 2 (unused) | medium | uint16 | 1×16 | 1 … 4.93994 | multiplier | Coolant Temp |  |
| `0x0C3FE4` | Misfire - Threshold Multiplier (Coolant Temp) - Copy 3 (unused) | medium | uint16 | 1×16 | 1 … 4.93994 | multiplier | Coolant Temp |  |
| `0x0C4004` | Misfire - Threshold Multiplier 91A8 (Coolant Temp) | medium | uint16 | 1×16 | 1 … 4.93994 | multiplier | Coolant Temp | `FFFF91A8` |
| `0x0C4024` | Misfire - Threshold Multiplier 91AC (Coolant Temp) | medium | uint16 | 1×16 | 1 … 4.93994 | multiplier | Coolant Temp | `FFFF91AC` |
| `0x0C4044` | Misfire - Threshold Multiplier 91B0 (Coolant Temp) | medium | uint16 | 1×16 | 1 … 4.93994 | multiplier | Coolant Temp | `FFFF91B0` |
| `0x0C408C` | Misfire - Threshold 917C at Idle - Mode 0 | medium | uint16 | 1×10 | 9.39933 … 24.414 | ECU units | Engine Speed | `FFFF917C` |
| `0x0C40A8` | Misfire - Threshold 917C at Idle - Mode 1 | medium | uint16 | 1×2 | 3999.02 … 3999.02 | ECU units | Engine Speed | `FFFF917C` |
| `0x0C40D4` | Misfire - Threshold 9188 at Idle - Mode 0 | medium | uint16 | 1×10 | -19.0431 … -4.0284 | ECU units | Engine Speed | `FFFF9188` |
| `0x0C40F0` | Misfire - Threshold 9188 at Idle - Mode 1 | medium | uint16 | 1×2 | -4000 … -4000 | ECU units | Engine Speed | `FFFF9188` |
| `0x0C411C` | Misfire - Threshold 9194 at Idle - Mode 0 | medium | uint16 | 1×10 | 10.0098 … 30.7617 | ECU units | Engine Speed | `FFFF9194` |
| `0x0C4138` | Misfire - Threshold 9194 at Idle - Mode 1 | medium | uint16 | 1×2 | 4000 … 4000 | ECU units | Engine Speed | `FFFF9194` |
| `0x0C4164` | Misfire - Threshold 91A0 at Idle - Mode 0 | medium | uint16 | 1×10 | 5.98145 … 30.6396 | ECU units | Engine Speed | `FFFF91A0` |
| `0x0C4180` | Misfire - Threshold 91A0 at Idle - Mode 1 | medium | uint16 | 1×2 | 4000 … 4000 | ECU units | Engine Speed | `FFFF91A0` |
| `0x0C41AC` | Misfire - Threshold 91A4 at Idle - Mode 0 | medium | uint16 | 1×10 | 8.05664 … 24.6582 | ECU units | Engine Speed | `FFFF91A4` |
| `0x0C41C8` | Misfire - Threshold 91A4 at Idle - Mode 1 | medium | uint16 | 1×2 | 3999.02 … 3999.02 | ECU units | Engine Speed | `FFFF91A4` |
| `0x0C41F4` | Misfire - Minimum Manifold Pressure C | medium | uint16 | 1×10 | 241 … 304 | mmHg | Engine Speed | `FFFF9770` |
| `0x0C4364` | Misfire - Crank Wheel Learning RPM Breakpoints | medium | float | 1×13 | 600 … 7000 | rpm | Breakpoint Number | `FFFF91D4` |
| `0x0C44B0` | Misfire - Catalyst Damaging Misfire Count | high | uint8 | 10×10 | 15 … 90 | count | Engine Load and Engine Speed | `FFFF95E2`, `FFFF9790` |
| `0x0C45A0` | Misfire - Threshold 917C Under Load - Mode 0 | medium | uint16 | 10×10 | 7.20207 … 50.0487 | ECU units | Engine Load and Engine Speed | `FFFF917C` |
| `0x0C4678` | Misfire - Threshold 917C Under Load - Mode 1 | medium | uint16 | 2×2 | 3999.02 … 3999.02 | ECU units | Engine Load and Engine Speed | `FFFF917C` |
| `0x0C46D0` | Misfire - Threshold 9188 Under Load - Mode 0 | medium | uint16 | 10×10 | -26.4893 … -4.0284 | ECU units | Engine Load and Engine Speed | `FFFF9188` |
| `0x0C47A8` | Misfire - Threshold 9188 Under Load - Mode 1 | medium | uint16 | 2×2 | -4000 … -4000 | ECU units | Engine Load and Engine Speed | `FFFF9188` |
| `0x0C4800` | Misfire - Threshold 9194 Under Load - Mode 0 | medium | uint16 | 10×10 | 8.05664 … 50.0488 | ECU units | Engine Load and Engine Speed | `FFFF9194` |
| `0x0C48D8` | Misfire - Threshold 9194 Under Load - Mode 1 | medium | uint16 | 2×2 | 4000 … 4000 | ECU units | Engine Load and Engine Speed | `FFFF9194` |
| `0x0C4930` | Misfire - Threshold 91A0 Under Load - Mode 0 | medium | uint16 | 10×10 | 8.66699 … 69.9463 | ECU units | Engine Load and Engine Speed | `FFFF91A0` |
| `0x0C4A08` | Misfire - Threshold 91A0 Under Load - Mode 1 | medium | uint16 | 2×2 | 4000 … 4000 | ECU units | Engine Load and Engine Speed | `FFFF91A0` |
| `0x0C4A60` | Misfire - Threshold 91A4 Under Load - Mode 0 | medium | uint16 | 10×10 | 6.34766 … 40.0391 | ECU units | Engine Load and Engine Speed | `FFFF91A4` |
| `0x0C4B38` | Misfire - Threshold 91A4 Under Load - Mode 1 | medium | uint16 | 2×2 | 7999.02 … 7999.02 | ECU units | Engine Load and Engine Speed | `FFFF91A4` |

## Diagnostics - Sensors (module 0x76)

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C4324` | Sensor Test - Counter Threshold (Signal 885C) | low | uint16 | 1×6 | 250 … 250 | counter | Input (RAM FFFF885C) | `FFFF9888` |

## Diagnostics - Thermostat

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C4BEC` | Thermostat Test - Expected Coolant Temp Rise (Vehicle Speed, Start Coolant Temp) | high | float | 8×5 | 0 … 154.8 | degC | Vehicle Speed and Coolant Temp at Start | `FFFF99A8` |

## Diagnostics - Throttle

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C42EC` | Throttle Test - Allowed Time of Target vs Actual Angle Error | high | uint16 | 1×4 | 31 … 125 | counter | Input (RAM FFFF8F44) | `FFFF8F5C` |
| `0x0C4304` | Throttle Test - Allowed Target vs Actual Angle Error | high | uint16 | 1×4 | 3.49998 … 24.9996 | deg | Input (RAM FFFF8F48) | `FFFF8F58` |

## Diagnostics - Throttle Self-test

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C43A4` | Throttle Self-test - Test Data - Pedal Conversion (self-test only) | high | float | 1×3 | 0 … 100 | ECU units | Test Input |  |
| `0x0C43B8` | Throttle Self-test - Test Data - Speed Limit (self-test only) | high | float | 1×2 | 0.5 … 1 | ECU units | Test Input |  |
| `0x0C43C8` | Throttle Self-test - Test Data - Torque Limiting (self-test only) | high | float | 1×2 | 0 … 1 | ECU units | Test Input |  |
| `0x0C43D8` | Throttle Self-test - Test Data - Torque Limit A (self-test only) | high | float | 1×2 | 0 … 400 | ECU units | Test Input |  |
| `0x0C43E8` | Throttle Self-test - Test Data - Torque Limit B (self-test only) | high | float | 1×2 | 0 … 200 | ECU units | Test Input |  |
| `0x0C43F8` | Throttle Self-test - Test Data - Torque Multiplier (RPM) (self-test only) | high | float | 1×2 | 0.5 … 1 | ECU units | Test Input |  |
| `0x0C4408` | Throttle Self-test - Test Data - Torque Rate Limit A (self-test only) | high | float | 1×2 | 100 … 200 | ECU units | Test Input |  |
| `0x0C4418` | Throttle Self-test - Test Data - Torque Rate Limit B (self-test only) | high | float | 1×2 | 0 … 20 | ECU units | Test Input |  |
| `0x0C4428` | Throttle Self-test - Test Data - Torque (Gear) (self-test only) | high | float | 1×2 | 100 … 600 | ECU units | Test Input |  |
| `0x0C4438` | Throttle Self-test - Test Data - Maximum Torque (self-test only) | high | float | 1×2 | 300 … 400 | ECU units | Test Input |  |
| `0x0C4448` | Throttle Self-test - Test Data - Torque Range A (self-test only) | high | float | 1×2 | 200 … 200 | ECU units | Test Input |  |
| `0x0C4458` | Throttle Self-test - Test Data - Torque Range B (self-test only) | high | float | 1×2 | 400 … 400 | ECU units | Test Input |  |
| `0x0C4524` | Throttle Self-test - Test Data - Pedal Map Weight A (self-test only) | high | uint8 | 2×2 | 0 … 1 | ECU units | Test Input X and Test Input |  |
| `0x0C4538` | Throttle Self-test - Test Data - Pedal Map Weight B (self-test only) | high | uint8 | 2×2 | 0 … 1 | ECU units | Test Input X and Test Input |  |
| `0x0C454C` | Throttle Self-test - Test Data - Pedal Map Weight C (self-test only) | high | uint8 | 2×2 | 0 … 1 | ECU units | Test Input X and Test Input |  |
| `0x0C4B50` | Throttle Self-test - Test Data - Pedal Map A (self-test only) | high | uint16 | 2×2 | 0 … 500 | ECU units | Test Input X and Test Input |  |
| `0x0C4B68` | Throttle Self-test - Test Data - Pedal Map B (self-test only) | high | uint16 | 2×2 | 0 … 400 | ECU units | Test Input X and Test Input |  |
| `0x0C4B80` | Throttle Self-test - Test Data - Pedal Map C (self-test only) | high | uint16 | 2×2 | 0 … 400 | ECU units | Test Input X and Test Input |  |
| `0x0C4B98` | Throttle Self-test - Test Data - Throttle for Torque (self-test only) | high | uint16 | 2×2 | 0 … 5.00107 | ECU units | Test Input X and Test Input |  |
| `0x0C4BB0` | Throttle Self-test - Test Data - Pedal Map D (self-test only) | high | uint16 | 2×2 | 0 … 300 | ECU units | Test Input X and Test Input |  |

## Drive-by-Wire - External Torque Request

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CAE48` | External Torque - Multiplier Percent (Intake Temp) | high | uint16 | 1×2 | 100 … 100 | % | Intake Temp | `FFFF86DC`, `FFFF86E8` |
| `0x0CAE88` | External Torque - Proportional Term (Torque Error) | high | uint16 | 1×15 | -18.0054 … 381.006 | ECU torque units | Torque Error | `FFFF86E0` |
| `0x0CB6E4` | External Torque - Throttle Angle for Torque Requested over CAN | high | uint16 | 16×15 | 0 … 83.9996 | deg | Engine Speed and Requested Torque | `FFFF86CC` |

## Drive-by-Wire - Pedal Smoothing

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CA3F0` | Pedal Smoothing - Torque Rate (Vehicle Speed) A | medium | uint8 | 1×6 | 5 … 40 | ECU torque units | Vehicle Speed | `FFFF82D8` |
| `0x0CA410` | Pedal Smoothing - Torque Rate (Vehicle Speed) B | medium | uint8 | 1×6 | 20 … 127.5 | ECU torque units | Vehicle Speed | `FFFF82DC` |
| `0x0CAFDC` | Pedal Smoothing - Rate Multiplier (Accelerator Pedal) A | medium | float | 1×5 | 1 … 30 | multiplier | Accelerator Pedal | `FFFF82E0` |
| `0x0CB008` | Pedal Smoothing - Torque Rate (RPM) A1 | medium | float | 1×6 | 100 … 100 | ECU torque units | Engine Speed | `FFFF82D0` |
| `0x0CB038` | Pedal Smoothing - Torque Rate (RPM) A2 | medium | float | 1×6 | 0.25 … 0.45 | ECU torque units | Engine Speed | `FFFF82D0` |
| `0x0CB064` | Pedal Smoothing - Rate Multiplier (Accelerator Pedal) B | medium | float | 1×5 | 1 … 5 | multiplier | Accelerator Pedal | `FFFF82E4` |
| `0x0CB090` | Pedal Smoothing - Torque Rate (RPM) B1 | medium | float | 1×6 | 100 … 100 | ECU torque units | Engine Speed | `FFFF82D4` |
| `0x0CB0C0` | Pedal Smoothing - Torque Rate (RPM) B2 | medium | float | 1×6 | 1 … 4 | ECU torque units | Engine Speed | `FFFF82D4` |

## Drive-by-Wire - Torque

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CA5AC` | DBW Torque - Pedal Torque Limit A (constant 400) | high | uint16 | 1×16 | 400 … 400 | ECU torque units | Engine Speed | `FFFF8308` |
| `0x0CA66C` | DBW Torque - Pedal Torque Limit B (constant 400) | high | uint16 | 1×16 | 400 … 400 | ECU torque units | Engine Speed | `FFFF8314` |
| `0x0CB0F8` | DBW Torque - Torque Step Smoothing Threshold (RPM) | high | float | 1×8 | 30 … 50 | ECU torque units | Engine Speed | `FFFF82E8` |
| `0x0CB138` | DBW Torque - Torque Step Smoothing Step (RPM) | high | float | 1×8 | 0.5 … 1 | ECU torque units | Engine Speed | `FFFF82EC` |
| `0x0CB538` | DBW Torque - Compensation 81C8 (Torque, RPM) (zeros) | high | uint16 | 2×2 | 0 … 0 | ECU torque units | Torque and Engine Speed | `FFFF81C8` |
| `0x0DB880` | DBW Torque - Accelerator Pedal Conversion | high | float | 1×10 | 0 … 100 | % | Accelerator Pedal | `FFFF6AF0` |
| `0x0DB8D0` | DBW Torque - Accelerator Pedal Conversion 2 | high | float | 1×10 | 0 … 100 | % | Accelerator Pedal |  |
| `0x0DB900` | DBW Torque - Multiplier (Accelerator Pedal) (constant 1) | high | float | 1×2 | 1 … 1 | multiplier | Accelerator Pedal |  |
| `0x0DB97C` | DBW Torque - Offset (Coolant Temp) (zeros) | medium | uint16 | 1×2 | 0 … 0 | ECU torque units | Coolant Temp |  |
| `0x0DB988` | DBW Torque - Torque Multiplier (RPM) (constant 1) | high | uint16 | 1×2 | 1 … 1 | multiplier | Engine Speed | `FFFF82CC` |
| `0x0DB9DC` | DBW Torque - Maximum Torque (RPM) | high | uint16 | 1×20 | 227.102 … 330.297 | ECU torque units | Engine Speed | `FFFF818C` |
| `0x0DBA2C` | DBW Torque - Torque Limit (Gear) (constant 1000) | high | float | 1×2 | 1000 … 1000 | ECU torque units | Gear |  |
| `0x0DBB7C` | DBW Torque - Pedal Map Weight (Vehicle Speed, Pedal) A | high | uint8 | 2×2 | 1 … 1 | factor | Vehicle Speed and Accelerator Pedal | `FFFF8328` |
| `0x0DBB90` | DBW Torque - Pedal Map Weight (Vehicle Speed, Pedal) B | high | uint8 | 2×2 | 1 … 1 | factor | Vehicle Speed and Accelerator Pedal | `FFFF832C` |
| `0x0DBBA4` | DBW Torque - Pedal Map Weight (Vehicle Speed, Pedal) C | high | uint8 | 2×2 | 1 … 1 | factor | Vehicle Speed and Accelerator Pedal | `FFFF8324` |
| `0x0DD0F8` | DBW Torque - Angle Offset (Torque, RPM) (zeros) | high | uint16 | 2×2 | 0 … 0 | deg | Torque and Engine Speed |  |

## Drive-by-Wire Throttle (DBW)

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CA54C` | Requested Torque Limit SI-Drive I (Steady)\* | high | uint16 | 1×16 | 250 … 250 | ECU torque units | Engine Speed | `FFFF8310` |
| `0x0CA60C` | Requested Torque Limit SI-Drive I (After Gear Change)\* | high | uint16 | 1×16 | 200 … 200 | ECU torque units | Engine Speed | `FFFF830C` |
| `0x0DBC64` | Target Throttle Plate Position A (Requested Torque)\* | high | uint16 | 26×21 | 0 … 82.2296 | deg | Requested Torque and Engine Speed |  |
| `0x0DC164` | Target Throttle Plate Position B (Requested Torque)\* | high | uint16 | 26×21 | 0 … 82.2296 | deg | Requested Torque and Engine Speed | `FFFF8174` |
| `0x0DC648` | Requested Torque A (Accelerator Pedal)\* | high | uint16 | 20×20 | 0 … 330.297 | ECU torque units | Accelerator Pedal and Engine Speed | `FFFF8318` |
| `0x0DCA08` | Requested Torque B (Accelerator Pedal)\* | high | uint16 | 20×20 | 0 … 255.703 | ECU torque units | Accelerator Pedal and Engine Speed | `FFFF831C` |
| `0x0DCDC8` | Requested Torque C (Accelerator Pedal)\* | high | uint16 | 20×20 | 0 … 330.297 | ECU torque units | Accelerator Pedal and Engine Speed | `FFFF8320` |

## Evaporative Purge

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C2EFC` | Purge - Flow Compensation (Intake Temp) | high | uint8 | 1×7 | 1 … 1.78125 | multiplier | Intake Temp | `FFFF6FCC` |
| `0x0C2F20` | Purge - Manifold Pressure Compensation A | high | uint8 | 1×7 | 0.349609 … 0.349609 | ECU units | Manifold Pressure | `FFFF6FC8` |
| `0x0C2F44` | Purge - Manifold Pressure Compensation B | high | uint8 | 1×7 | 0.349609 … 0.349609 | ECU units | Manifold Pressure | `FFFF6FC8` |
| `0x0C2F74` | Purge - Limit (Throttle Angle) | high | uint8 | 1×10 | 1 … 1 | ECU units | Throttle Angle Above Closed |  |
| `0x0C2FA8` | Purge - Limit (RPM) | high | uint8 | 1×10 | 0.328125 … 1 | ECU units | Engine Speed | `FFFF6FA4` |
| `0x0C2FEC` | Purge - Maximum Flow (Manifold Vacuum) | high | uint16 | 1×14 | 0 … 0.71991 | ECU units | Manifold Vacuum | `FFFF6FA0` |
| `0x0C3018` | Purge - Vapor Share of Intake Air (Atmospheric Pressure) A | high | uint16 | 1×4 | 0.0399933 … 0.0399933 | ECU units | Atmospheric Pressure | `FFFF6FC4` |
| `0x0C3030` | Purge - Vapor Share of Intake Air (Atmospheric Pressure) B | high | uint16 | 1×4 | 0 … 0 | ECU units | Atmospheric Pressure | `FFFF6FC4` |
| `0x0C3048` | Purge - Vapor Share of Intake Air (Atmospheric Pressure) C | high | uint16 | 1×4 | 0 … 0.0299988 | ECU units | Atmospheric Pressure |  |
| `0x0C30BC` | Purge - Valve Duty for Requested Flow | high | uint16 | 14×13 | 0.0300598 … 1.00006 | ECU units | Manifold Vacuum and Requested Purge Flow | `FFFF6F80` |
| `0x0C3258` | Purge - Valve Flow (Manifold Vacuum, Duty) | high | uint16 | 7×5 | 0 … 0.697632 | ECU units | Manifold Vacuum and Valve Duty | `FFFF6F84` |

## Failsafe Rev Limiter

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0DB830` | Failsafe Rev Limit - Throttle Multiplier 4300-4700 RPM A | high | uint8 | 1×2 | 0.101562 … 1 | multiplier | Engine Speed |  |
| `0x0DB848` | Failsafe Rev Limit - Throttle Multiplier 4300-4700 RPM B | high | uint8 | 1×2 | 0.101562 … 1 | multiplier | Engine Speed | `FFFF6B2C` |

## Fuel Pump

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C9CB8` | Fuel Pump - Fuel Flow Threshold - Switch to 100 Percent | high | uint16 | 2×2 | 60 … 73.3 | % | Battery Voltage and Manifold Pressure Relative | `FFFF7F94` Fuel flow used by the fuel pump control |
| `0x0C9CD0` | Fuel Pump - Fuel Flow Threshold - Switch from 33 to 67 Percent | high | uint16 | 2×2 | 5.8 … 19.1 | % | Battery Voltage and Manifold Pressure Relative |  |

## Fueling - AF Correction / Learning

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C58F0` | AF Learning - Learning Cell Index | high | uint8 | 1×6 | 15 … 15 | ECU units | Input (RAM FFFF76F0) | `FFFF76FA` |
| `0x0C6118` | AF Learning - Learning Cell Boundaries (unused) | medium | uint16 | 1×13 | 0 … 4095 | ECU units | Cell Number |  |
| `0x0C614C` | AF Learning - Learning Delay (Cell) | high | uint16 | 1×6 | 117 … 234 | counter | Learning Cell | `FFFF76F4` |
| `0x0C6158` | A/F Learning Min Limit (ECT)\* | high | uint16 | 1×16 | -0.199997 … -0.0299988 | ratio | Coolant Temp |  |
| `0x0C6178` | A/F Learning Max Limit (ECT)\* | high | uint16 | 1×16 | 0.0299988 … 0.199997 | ratio | Coolant Temp | `FFFF76EC` |

## Fueling - After Fuel Resume

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C5E50` | Fuel Resume - Enrichment (Coolant Temp) A | high | uint16 | 1×16 | 0 … 0.25 | ratio | Coolant Temp | `FFFF79FC` |
| `0x0C5E70` | Fuel Resume - Enrichment (Coolant Temp) B | high | uint16 | 1×16 | 0 … 0.0498047 | ratio | Coolant Temp |  |

## Fueling - After Start

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C564E` | After-start Fuel - Enrichment Decay Multiplier (Coolant Temp) | medium | uint8 | 1×16 | 1 … 2.5 | multiplier | Coolant Temp | `FFFF727C` |
| `0x0C5858` | After-start Fuel - Warm-up Enrichment (Coolant Temp) | high | uint8 | 1×16 | 0 … 0.351562 | ratio | Coolant Temp | `FFFF7284` |
| `0x0C5888` | After-start Fuel - Warm-up Enrichment Multiplier (RPM) | high | uint8 | 1×8 | 1 … 1 | multiplier | Engine Speed |  |
| `0x0C58BC` | After-start Fuel - Warm-up Enrichment Multiplier (Load) | high | uint8 | 1×11 | 0.179688 … 1 | multiplier | Engine Load |  |
| `0x0C58C7` | After-start Fuel - Second Warm-up Enrichment (Coolant Temp) | high | uint8 | 1×16 | 0 … 0 | ratio | Coolant Temp | `FFFF7288` |
| `0x0C5991` | After-start Fuel - Low RPM Multiplier (Coolant Temp) | high | uint8 | 1×16 | 1 … 2.75 | multiplier | Coolant Temp | `FFFF7258` |
| `0x0C5A1A` | After-start Fuel - Initial Enrichment (Coolant Temp) A | high | uint16 | 1×16 | 0.0349121 … 0.300049 | ratio | Coolant Temp |  |
| `0x0C5A3A` | After-start Fuel - Initial Enrichment (Coolant Temp) B | high | uint16 | 1×16 | 0.0349121 … 0.23999 | ratio | Coolant Temp | `FFFF7274` |
| `0x0C5A5A` | After-start Fuel - Enrichment Decay Rate (Coolant Temp) | high | uint16 | 1×16 | 6.48499e-05 … 0.000450134 | ratio | Coolant Temp |  |
| `0x0C5A8C` | After-start Fuel - Enrichment Decay Delay (Start Coolant Temp) | high | uint16 | 1×4 | 62 … 375 | counter | Coolant Temp at Start | `FFFF7280` |
| `0x0C5E4C` | After-start Fuel - Delay (Start Coolant Temp), Function 0x37660 | low | uint16 | 1×2 | 3750 … 3750 | counter | Coolant Temp at Start |  |
| `0x0C62C8` | After-start Fuel - Low RPM Multiplier Duration | high | uint16 | 1×4 | 63 … 63 | multiplier | Coolant Temp | `FFFF726A` |
| `0x0C6B18` | After-start Fuel - Multiplier (RPM Error, Coolant Temp) | high | uint8 | 13×12 | 0.046875 … 3.90625 | multiplier | Engine Speed Error and Coolant Temp | `FFFF725C` |

## Fueling - CL/OL Transition

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C57C0` | CL to OL Transition with Delay (Throttle)\* | high | uint8 | 1×2 | 0 … 58.1055 | deg | Engine Speed | `FFFF7890` |
| `0x0C5DE4` | CL to OL Delay (Atm. Pressure)\* | high | uint16 | 1×2 | 6 … 625 | counter | Atmospheric Pressure | `FFFF787C` |
| `0x0C5DF8` | CL to OL Transition with Delay (Base Pulse Width)\* | high | uint16 | 1×4 | 0 … 262140 | us | Engine Speed | `FFFF7894` |

## Fueling - Closed Loop

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C280C` | Front Oxygen Sensor Compensation (Atm. Pressure)\* | high | uint16 | 1×4 | 1 … 1.39999 | multiplier | Atmospheric Pressure | `FFFF6B80` |
| `0x0C5684` | Closed Loop - Lambda Lower Limit (Front Sensor Resistance) | medium | uint8 | 1×9 | 0.703125 … 0.953125 | lambda | Front Sensor Resistance |  |
| `0x0C56B4` | Closed Loop - Lambda Upper Limit (Front Sensor Resistance) | medium | uint8 | 1×9 | 1.10156 … 1.35156 | lambda | Front Sensor Resistance |  |
| `0x0C56BD` | Closed Loop - Gain Multiplier (Coolant Temp) | high | uint8 | 1×16 | 1 … 1 | multiplier | Coolant Temp | `FFFF7694` |
| `0x0C56CD` | Closed Loop - Integral Term Multiplier (Coolant Temp) A | high | uint8 | 1×16 | 1 … 1 | multiplier | Coolant Temp | `FFFF769C` |
| `0x0C56DD` | Closed Loop - Integral Term Multiplier (Coolant Temp) B | high | uint8 | 1×16 | 1 … 1 | multiplier | Coolant Temp |  |
| `0x0C5AD8` | Closed Loop - Delay (Load) | high | uint16 | 1×9 | 1 … 1 | counter | Engine Load | `FFFF76C0` |
| `0x0C5AEA` | CL Fueling Target Compensation (ECT)\* | high | uint16 | 1×16 | -0.0700073 … 0.0500031 | lambda offset | Coolant Temp | `FFFF757C` |
| `0x0C5B24` | Closed Loop - Delay (Time) B | medium | uint16 | 1×6 | 47 … 156 | counter | Time |  |
| `0x0C5B30` | Closed Loop - Target Lambda Rate of Change (Coolant Temp) | high | uint16 | 1×16 | -2.048e-09 … 0.0099945 | lambda per step | Coolant Temp | `FFFF7324` |
| `0x0C5B78` | Closed Loop - Gain (Airflow) | high | uint16 | 1×10 | 0.119995 … 1 | gain | Airflow | `FFFF7690` |
| `0x0C5BB4` | Closed Loop - Integral Term - Bank 1, Variant A | high | uint16 | 1×10 | 1.4 … 6.9 | ECU units | Input |  |
| `0x0C5BF0` | Closed Loop - Integral Term - Bank 1, Variant B | high | uint16 | 1×10 | 1.4 … 1.4 | ECU units | Input |  |
| `0x0C5C2C` | Closed Loop - Integral Term - Bank 2, Variant A | high | uint16 | 1×10 | 1.4 … 6.9 | ECU units | Input |  |
| `0x0C5C68` | Closed Loop - Integral Term - Bank 2, Variant B | high | uint16 | 1×10 | 1.4 … 1.4 | ECU units | Input |  |
| `0x0C5CB0` | Closed Loop - Signal Conversion Above 0.35 | low | uint16 | 1×13 | 0 … 0.710999 | ECU units | Input |  |
| `0x0C5CE4` | Closed Loop - Delay (Time) A | medium | uint16 | 1×6 | 32 … 2188 | counter | Time |  |
| `0x0C677C` | Closed Loop - Base Gain (Airflow, RPM) | high | uint8 | 10×9 | 5 … 10.8 | gain | Airflow and Engine Speed |  |
| `0x0C6C0C` | CL Fueling Target Compensation A (Load)\* | high | uint16 | 9×13 | -0.0140076 … -2.048e-09 | lambda offset | Engine Load and Engine Speed |  |
| `0x0C6D50` | CL Fueling Target Compensation B (Load)\* | high | uint16 | 9×13 | -0.0140076 … 0.00100708 | lambda offset | Engine Load and Engine Speed | `FFFF7318` |
| `0x0C6E94` | CL Fueling Target Compensation C (Load)\* | high | uint16 | 9×13 | -0.0140076 … -2.048e-09 | lambda offset | Engine Load and Engine Speed |  |
| `0x0C6FD8` | CL Fueling Target Compensation D (Load)\* | high | uint16 | 9×13 | -0.0140076 … 0.00100708 | lambda offset | Engine Load and Engine Speed | `FFFF7318` |
| `0x0CC2D8` | Front Oxygen Sensor #1 Scaling\* | high | float | 1×13 | 0.7586 … 1.37931 | lambda | Sensor Current | `FFFF5F84` |
| `0x0CC340` | Front Oxygen Sensor #2 Scaling\* | high | float | 1×13 | 0.7586 … 1.37931 | lambda | Sensor Current | `FFFF5F88` |

## Fueling - Cranking

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C2758` | Cranking - RPM Sum Threshold After Start | low | uint16 | 1×7 | 0 … 0 | rpm | Coolant Temp at Start |  |
| `0x0C2784` | Cranking - Minimum Soak Time for a Cold Start | low | uint16 | 1×7 | 24 … 24 | ECU units | Coolant Temp at Start |  |
| `0x0C5900` | Cranking - Initial Pulse Width Multiplier (Coolant Temp) | medium | uint8 | 1×2 | 1 … 1 | multiplier | Coolant Temp | `FFFF71B0` |
| `0x0C592C` | Cranking Fuel IPW Compensation (MAP)\* | high | uint8 | 1×10 | 0.21875 … 1 | ratio | Manifold Pressure |  |
| `0x0C5950` | Cranking Fuel IPW Compensation (Accelerator)\* | high | uint8 | 1×6 | 0 … 1 | ratio | Accelerator Pedal |  |
| `0x0C597C` | Cranking - Cranking Pulse Width Multiplier (Intake Temp) | high | uint8 | 1×5 | 1 … 1.04688 | multiplier | Intake Temp | `FFFF7244` |
| `0x0C59DC` | Cranking - Cranking Pulse Width Decay per Injection | medium | uint16 | 1×16 | 0.949997 … 0.979996 | ECU units | Coolant Temp at Start | `FFFF7170` |
| `0x0C6198` | Cranking - Initial Pulse Width (Coolant Temp) A | high | uint16 | 1×16 | 0 … 14812 | us | Coolant Temp |  |
| `0x0C61B8` | Cranking - Initial Pulse Width (Coolant Temp) B | high | uint16 | 1×16 | 0 … 14812 | us | Coolant Temp | `FFFF71DC` |
| `0x0C61D8` | Cranking Fuel Injector Pulse Width A (ECT)\* | high | uint16 | 1×16 | 8336 … 140728 | us | Coolant Temp | `FFFF71D4` |
| `0x0C61F8` | Cranking Fuel Injector Pulse Width B (ECT)\* | high | uint16 | 1×16 | 8336 … 98504 | us | Coolant Temp |  |
| `0x0C6218` | Cranking Fuel Injector Pulse Width C (ECT)\* | high | uint16 | 1×16 | 8336 … 63328 | us | Coolant Temp | `FFFF71D0`, `FFFF71D4` |
| `0x0C6238` | Cranking Fuel Injector Pulse Width D (ECT)\* | high | uint16 | 1×16 | 8336 … 140728 | us | Coolant Temp | `FFFF71D0` |
| `0x0C626C` | Cranking - Injection Count Before Cranking Pulse Change | high | uint16 | 1×5 | 0 … 3125 | counter | Coolant Temp |  |
| `0x0C6276` | Cranking - Cranking Pulse Width Decay (Coolant Temp) A | high | uint16 | 1×16 | 0.101562 … 3.14844 | ECU units | Coolant Temp |  |
| `0x0C6296` | Cranking - Cranking Pulse Width Decay (Coolant Temp) B | high | uint16 | 1×16 | 0.101562 … 2 | ECU units | Coolant Temp |  |
| `0x0C6A78` | Cranking Fuel IPW Compensation (RPM)\* | high | uint8 | 5×12 | 0.5 … 1 | ratio | Engine Speed and Coolant Temp | `FFFF71C8` |

## Fueling - Fuel Cut

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C5F90` | Fuel Cut - Overrun Cut Delay (Vehicle Speed) | medium | uint16 | 1×2 | 13 … 13 | counter | Vehicle Speed | `FFFF7A9E` |
| `0x0C5F94` | Fuel Cut - Fuel Resume RPM (Coolant Temp) | high | uint16 | 1×16 | 1000 … 1900 | rpm | Coolant Temp | `FFFF7A6C` |
| `0x0C5FB4` | Fuel Cut - Fuel Resume RPM Offset at Standstill | high | uint16 | 1×16 | 350 … 600 | rpm | Coolant Temp | `FFFF7A74` |
| `0x0C6724` | Fuel Cut - Threshold 7AB8 (RPM), Hot Oil | low | float | 1×3 | 200 … 200 | ECU units | Engine Speed | `FFFF7AB8` |

## Fueling - Injection

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C5608` | Injection - Injection End Angle (Coolant Temp) | high | uint8 | 1×16 | 230.625 … 260.156 | deg | Coolant Temp | `FFFF7198` |
| `0x0C562C` | Injection - Injection Angle Compensation (Manifold Pressure) | high | uint8 | 1×5 | -29.5312 … 9.84375 | deg | Manifold Pressure | `FFFF719C` |
| `0x0C563C` | Injection - Injection Angle Compensation (RPM) | high | uint8 | 1×2 | 0 … 0 | deg | Engine Speed | `FFFF7164` |
| `0x0C563E` | Injection - Pulse Width 716C Multiplier (Coolant Temp) | medium | uint8 | 1×16 | 0.898438 … 1 | multiplier | Coolant Temp | `FFFF716C` |
| `0x0C59CC` | Injection - Sync RPM Threshold A | medium | uint16 | 1×2 | 500 … 500 | rpm | Coolant Temp | `FFFF7190` |
| `0x0C59D8` | Injection - Sync RPM Threshold B | medium | uint16 | 1×2 | 300 … 300 | rpm | Coolant Temp | `FFFF7194` |
| `0x0C5A10` | Injection - Delay (Coolant Temp), Function 0x2EAD0 | low | uint16 | 1×5 | 125 … 2813 | counter | Coolant Temp |  |
| `0x0C6590` | Injection - Fuel Pressure Compensation (Manifold Vacuum) | high | float | 1×8 | 0.91625 … 1 | ratio | Manifold Pressure Relative | `FFFF7B4C` |
| `0x0C66CC` | Injection - Per-cylinder Trim Multiplier (RPM) | medium | float | 1×3 | 1 … 1 | multiplier | Engine Speed | `FFFF7994` |

## Fueling - Injectors

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CC82C` | Injector Latency\* | high | uint16 | 5×3 | 0.297 … 3.39 | ms | Battery Voltage and Manifold Pressure Relative | `FFFF724C` |

## Fueling - Primary Open Loop

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C57CC` | Primary Open Loop Fueling Minimum (Accelerator Pedal)\* | high | uint8 | 1×2 | 0.907801 … 1 | lambda | Accelerator Pedal | `FFFF786C` Minimum enrichment from the accelerator pedal |
| `0x0C5E00` | Open Loop - Enrichment Multiplier (Coolant Temp) | high | uint16 | 1×16 | 0 … 1 | multiplier | Coolant Temp | `FFFF7870` |
| `0x0C6678` | Open Loop Fueling (High Coolant Temp)\* | high | float | 1×14 | 0.795988 … 0.909091 | lambda | Engine Speed | `FFFF785C` Commanded open loop enrichment |
| `0x0C66B8` | Open Loop - Enrichment Multiplier (Accelerator Pedal) | high | float | 1×2 | 1 … 1 | multiplier | Accelerator Pedal | `FFFF7874` |
| `0x0C6838` | Primary Open Loop Fueling A\* | high | uint8 | 14×10 | 0.795031 … 1 | lambda | Engine Load and Engine Speed | `FFFF7884` Enrichment from Primary Open Loop Fueling A |
| `0x0C6924` | Primary Open Loop Fueling B\* | high | uint8 | 14×10 | 0.820513 … 1 | lambda | Engine Load and Engine Speed | `FFFF7864`, `FFFF7888` Enrichment from Primary Open Loop Fueling B |

## Fueling - Rear O2 Control

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C5710` | Rear O2 Control - Target Voltage Offset (Vehicle Speed) | high | uint8 | 1×8 | 0 … 0.0976562 | V | Vehicle Speed | `FFFF773C` |
| `0x0C5718` | Rear O2 Control - Step Multiplier (Air Mass) - State 0 | high | uint8 | 1×12 | 0.398438 … 1 | multiplier | Air Mass |  |
| `0x0C5724` | Rear O2 Control - Step Multiplier (Air Mass) - State 1 | high | uint8 | 1×12 | 0.398438 … 1 | multiplier | Air Mass |  |
| `0x0C5754` | Rear O2 Control - Step Multiplier (Airflow) - State 0 | high | uint8 | 1×9 | 0.25 … 1 | multiplier | Airflow |  |
| `0x0C5784` | Rear O2 Control - Step Multiplier (Airflow) - State 1 | high | uint8 | 1×9 | 0.203125 … 1 | multiplier | Airflow |  |
| `0x0C57B0` | Rear O2 Control - Target Voltage (Airflow) | high | uint8 | 1×8 | 0.678711 … 0.678711 | V | Airflow | `FFFF7800` |
| `0x0C5CF0` | Rear O2 Control - Switching Step (Airflow) A | high | uint16 | 1×9 | 0.00999451 … 0.0299988 | ratio | Airflow |  |
| `0x0C5D02` | Rear O2 Control - Switching Step (Airflow) B | high | uint16 | 1×9 | 0.00300598 … 0.0299988 | ratio | Airflow |  |
| `0x0C5D14` | Rear O2 Control - Switching Step (Airflow) C | high | uint16 | 1×9 | 0.00999451 … 0.0249939 | ratio | Airflow |  |
| `0x0C5D26` | Rear O2 Control - Switching Step (Airflow) D | high | uint16 | 1×9 | 0.00500488 … 0.0249939 | ratio | Airflow |  |
| `0x0C5D38` | Rear O2 Control - Integral Term (Airflow) A | high | uint16 | 1×9 | 1.52588e-05 … 1.52588e-05 | ratio | Airflow |  |
| `0x0C5D4A` | Rear O2 Control - Integral Term (Airflow) B | high | uint16 | 1×9 | 1.52588e-05 … 1.52588e-05 | ratio | Airflow |  |
| `0x0C5D5C` | Rear O2 Control - Correction Lower Limit (Air Mass) - State 0 | high | uint16 | 1×12 | -0.0249939 … -0.0200043 | ratio | Air Mass |  |
| `0x0C5D74` | Rear O2 Control - Correction Upper Limit (Air Mass) - State 0 | high | uint16 | 1×12 | 0.0099945 … 0.0249939 | ratio | Air Mass |  |
| `0x0C5D8C` | Rear O2 Control - Correction Lower Limit (Air Mass) - State 1 | high | uint16 | 1×12 | -0.0249939 … -0.0200043 | ratio | Air Mass |  |
| `0x0C5DA4` | Rear O2 Control - Correction Upper Limit (Air Mass) - State 1 | high | uint16 | 1×12 | 0.0099945 … 0.0249939 | ratio | Air Mass |  |
| `0x0C5DBC` | Rear O2 Control - Initial Air Mass (Start Coolant Temp) | high | uint16 | 1×16 | 0 … 19000 | g | Coolant Temp at Start | `FFFF7750` |
| `0x0C65D4` | Rear O2 Control - Integration Step Up (Airflow) | high | float | 1×9 | 0.0001 … 0.0001 | ratio | Airflow |  |
| `0x0C661C` | Rear O2 Control - Integration Step Down (Airflow) | high | float | 1×9 | 0.0001 … 0.0001 | ratio | Airflow |  |
| `0x0C70D4` | Rear O2 Control - Learning Lower Limit A | high | float | 2×2 | -0.03 … -0.03 | ratio | X Input and Y Input | `FFFF7840` |
| `0x0C70F4` | Rear O2 Control - Learning Upper Limit A | high | float | 2×2 | 0.03 … 0.03 | ratio | Input (RAM FFFF783C) and Input (RAM FFFF7834) | `FFFF7844` |
| `0x0C7114` | Rear O2 Control - Learning Lower Limit B | high | float | 2×2 | -0.03 … -0.03 | ratio | Input (RAM FFFF783C) and Input (RAM FFFF7834) | `FFFF7848` |
| `0x0C7134` | Rear O2 Control - Learning Upper Limit B | high | float | 2×2 | 0.03 … 0.03 | ratio | Input (RAM FFFF783C) and Input (RAM FFFF7834) | `FFFF784C` |

## Fueling - Thermal Protection

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C57DC` | Thermal Protection - Enrichment Multiplier (RPM) | medium | uint8 | 1×3 | 0.296875 … 1 | multiplier | Engine Speed | `FFFF7904` |
| `0x0C57DF` | Thermal Protection - Enrichment Multiplier (Coolant Temp) | medium | uint8 | 1×16 | 1 … 1 | multiplier | Coolant Temp | `FFFF7908` |
| `0x0C5E38` | Thermal Protection - Flag 78C8 Throttle Threshold (RPM) | low | uint16 | 1×6 | 9.92012 … 100.1 | deg | Engine Speed |  |
| `0x0C69DC` | Thermal Protection - Additional Enrichment (Injection Time, Intake Temp) | medium | uint8 | 6×5 | 0 … 0.101562 | ratio | Injection Time and Intake Temp | `FFFF78FC` |

## Fueling - Tip-in Enrichment

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C5814` | Tip-in Enrichment Compensation (RPM)\* | high | uint8 | 1×9 | 1 … 1 | ratio | Engine Speed |  |
| `0x0C5840` | Tip-in Enrichment Compensation (MRP)\* | high | uint8 | 1×8 | 0.351562 … 1 | ratio | Manifold Vacuum |  |
| `0x0C5848` | Tip-in Enrichment Compensation A (ECT)\* | high | uint8 | 1×16 | 1 … 1 | ratio | Coolant Temp | `FFFF7A48` |
| `0x0C5EFC` | Throttle Tip-in Enrichment A\* | high | uint16 | 1×5 | 500 … 6804 | us | Throttle Angle Change |  |
| `0x0C5F1C` | Throttle Tip-in Enrichment B\* | high | uint16 | 1×5 | 500 … 6804 | us | Throttle Angle Change | `FFFF7A38` |
| `0x0C5F26` | Tip-in Enrichment Compensation B (ECT)\* | high | uint16 | 1×16 | 1 … 2.22803 | ratio | Coolant Temp |  |
| `0x0C5F46` | Tip-in Enrichment Compensation D (ECT)\* | high | uint16 | 1×16 | 1 … 12 | ratio | Coolant Temp at Start | `FFFF7A3C`, `FFFF7A40` |

## Fueling - Transmission Torque Reduction

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C6072` | Torque Reduction - Minimum RPM for Cylinder Cut | high | uint16 | 1×16 | 1300 … 2300 | rpm | Coolant Temp | `FFFF7B14` |
| `0x0C60C8` | Torque Reduction - Cylinder Cut Pattern (Cylinder Count) | high | uint16 | 1×13 | 0 … 4095 | counter | Cylinder Count | `FFFF7B0C` |
| `0x0C6A24` | Torque Reduction - Number of Cylinders Cut | high | uint8 | 2×8 | 6 … 12 | count | Input (RAM FFFF6560) and Input (RAM FFFF6470) | `FFFF7B18` |

## Fueling - Valve Lift Change

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C5EAC` | Valve Lift Fuel - Compensation Delay, Switch to High Lift | high | uint16 | 1×7 | 25 … 38 | counter | Engine Speed | `FFFF7A2C` |
| `0x0C5ED8` | Valve Lift Fuel - Compensation Delay, Return to Low Lift | high | uint16 | 1×7 | 25 … 50 | counter | Engine Speed | `FFFF7A2E` |
| `0x0C66F8` | Valve Lift Fuel - Compensation Multiplier (Pressure Ratio) | high | float | 1×8 | 0 … 0.92 | multiplier | Pressure Ratio | `FFFF7A28` |

## Fueling - Wall Film (Transient)

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C59A1` | Wall Film - Multiplier (Coolant Temp) | high | uint8 | 1×16 | 1 … 2.5 | multiplier | Coolant Temp | `FFFF72B8` |
| `0x0C62D0` | Wall Film - Multiplier 72C0 (Coolant Temp) - Load Rising | high | uint16 | 1×16 | 1 … 6 | multiplier | Coolant Temp | `FFFF72C0` |
| `0x0C62F0` | Wall Film - Multiplier 72C4 (Coolant Temp) - Load Rising | high | uint16 | 1×16 | 1 … 9 | multiplier | Coolant Temp | `FFFF72C4` |
| `0x0C6310` | Wall Film - Multiplier 72C0 (Coolant Temp) - Load Falling | high | uint16 | 1×16 | 1 … 3.2998 | multiplier | Coolant Temp | `FFFF72C0` |
| `0x0C6330` | Wall Film - Multiplier 72C4 (Coolant Temp) - Load Falling | high | uint16 | 1×16 | 1 … 15.5 | multiplier | Coolant Temp |  |
| `0x0C6384` | Wall Film - Pulse Width (Load Change) | high | uint16 | 1×13 | -0.25 … 0.799988 | g/rev | Engine Load Change | `FFFF72A0` |
| `0x0C63CC` | Wall Film - Load Multiplier - Rising | high | uint16 | 1×11 | 0.25 … 5 | multiplier | Input (RAM FFFF72D4) |  |
| `0x0C6410` | Wall Film - Load Multiplier - Falling | high | uint16 | 1×11 | 1 … 3.5 | multiplier | Input (RAM FFFF72D4) |  |
| `0x0C6426` | Wall Film - Minimum Load Change (RPM) | high | uint16 | 1×8 | 0.00323486 … 0.00561523 | g/rev | Engine Speed |  |
| `0x0C6436` | Wall Film - Multiplier 72C8 (RPM) - Load Rising | high | uint16 | 1×8 | 0.742188 … 2 | multiplier | Engine Speed | `FFFF72C8` |
| `0x0C6446` | Wall Film - Multiplier 72C8 (RPM) - Load Falling | high | uint16 | 1×8 | 1 … 3.39014 | multiplier | Engine Speed | `FFFF72C8` |
| `0x0C6456` | Wall Film - Multiplier 72CC (RPM) - Load Rising | high | uint16 | 1×8 | 0.132812 … 1.27979 | multiplier | Engine Speed | `FFFF72CC` |
| `0x0C6466` | Wall Film - Multiplier 72CC (RPM) - Load Falling | high | uint16 | 1×8 | 0.410156 … 4 | multiplier | Engine Speed |  |
| `0x0C6476` | Wall Film - After-start Multiplier (Start Coolant Temp) A | high | uint16 | 1×16 | 1 … 2.2002 | multiplier | Coolant Temp at Start | `FFFF72B0` |
| `0x0C6496` | Wall Film - After-start Multiplier (Start Coolant Temp) B | high | uint16 | 1×16 | 1.2998 … 1.2998 | multiplier | Coolant Temp at Start | `FFFF72B0` |
| `0x0C64B6` | Wall Film - After-start Offset (Start Coolant Temp) A | high | uint16 | 1×16 | 0 … 2.5 | ECU units | Coolant Temp at Start | `FFFF72B4` |
| `0x0C64D6` | Wall Film - After-start Offset (Start Coolant Temp) B | high | uint16 | 1×16 | 0 … 1.5 | ECU units | Coolant Temp at Start | `FFFF72AC`, `FFFF72B4` |
| `0x0C6520` | Wall Film - Load Filter (Coolant Temp) A | high | uint16 | 1×10 | 0.200012 … 0.200012 | factor | Coolant Temp |  |
| `0x0C655C` | Wall Film - Load Filter (Coolant Temp) B | high | uint16 | 1×10 | 0.200012 … 0.200012 | factor | Coolant Temp |  |

## Idle - After-start Airflow

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CA9A4` | After-start Airflow - Decay Multiplier (Coolant Temp) A | high | uint16 | 1×16 | 0.999451 … 0.999451 | multiplier | Coolant Temp | `FFFF850C` |
| `0x0CA9C4` | After-start Airflow - Decay Multiplier (Coolant Temp) B | high | uint16 | 1×16 | 1.19934 … 1.19934 | multiplier | Coolant Temp |  |
| `0x0CAAFA` | After-start Airflow - Initial Offset (Coolant Temp) A | high | uint16 | 1×16 | 2.49939 … 8.99963 | g/s | Coolant Temp | `FFFF8588` |
| `0x0CAB24` | After-start Airflow - Offset (Intake Temp) A (zeros) | high | uint16 | 1×2 | 0 … 0 | g/s | Intake Temp | `FFFF858C` |
| `0x0CAB28` | After-start Airflow - Initial Offset (Coolant Temp) B | high | uint16 | 1×16 | 2.00043 … 8.99963 | g/s | Coolant Temp | `FFFF8590` |
| `0x0CAB50` | After-start Airflow - Offset (Intake Temp) B (zeros) | high | uint16 | 1×2 | 0 … 0 | g/s | Intake Temp | `FFFF857C`, `FFFF8594` |
| `0x0CAB54` | After-start Airflow - Decay Rate (Coolant Temp) A | high | uint16 | 1×16 | 0.0106812 … 0.0198364 | g/s per step | Coolant Temp | `FFFF8584` |
| `0x0CAB74` | After-start Airflow - Decay Rate (Coolant Temp) B | high | uint16 | 1×16 | 0.0198364 … 0.19989 | g/s per step | Coolant Temp |  |
| `0x0CAB9C` | After-start Airflow - Second Offset - Decay Rate A (zeros) | high | uint16 | 1×2 | 0 … 0 | g/s per step | Coolant Temp | `FFFF85A4` |
| `0x0CABA0` | After-start Airflow - Second Offset (Coolant Temp) (zeros) | high | uint16 | 1×16 | 0 … 0 | g/s | Coolant Temp | `FFFF859C` |
| `0x0CABC8` | After-start Airflow - Second Offset (Intake Temp) (zeros) | high | uint16 | 1×2 | 0 … 0 | g/s | Intake Temp | `FFFF85A0` |
| `0x0CABCC` | After-start Airflow - Second Offset - Decay Rate B (zeros) | high | uint16 | 1×16 | 0 … 0 | g/s per step | Coolant Temp | `FFFF8598` |
| `0x0CAC00` | After-start Airflow - Decay Delay (Start Coolant Temp) | high | uint16 | 1×5 | 0 … 94 | counter | Coolant Temp at Start | `FFFF85AE` |

## Idle - Airflow

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CA420` | Idle Airflow - Multiplier (Accelerator Pedal) | medium | uint8 | 1×2 | 1 … 1 | multiplier | Accelerator Pedal | `FFFF8390` |
| `0x0CA422` | Idle Airflow - Minimum Airflow Multiplier (Coolant Temp) | high | uint8 | 1×16 | 0.351562 … 1 | multiplier | Coolant Temp | `FFFF8410` |
| `0x0CA4FC` | Idle Airflow - Transmission Drag Compensation (Intake Temp) | high | uint8 | 1×16 | 0.722656 … 1.18164 | g/s | Intake Temp | `FFFF8728` |
| `0x0CA694` | Idle Airflow - Minimum Airflow (Coolant Temp) | high | uint16 | 1×2 | 1.49994 … 1.49994 | g/s | Coolant Temp | `FFFF8074` |
| `0x0CA6A0` | Idle Airflow - Maximum Airflow (Coolant Temp) | high | uint16 | 1×2 | 22.0001 … 47.9996 | g/s | Coolant Temp | `FFFF8078` |
| `0x0CA6AC` | Idle Airflow - Limit 83A4 (Accelerator Pedal) | medium | uint16 | 1×2 | 25 … 25 | g/s | Accelerator Pedal | `FFFF83A4` |
| `0x0CA6B0` | Idle Airflow - Base Airflow (Coolant Temp) - States 1-3 | high | uint16 | 1×16 | 3.91998 … 19.9997 | g/s | Coolant Temp | `FFFF83B4` |
| `0x0CA6D0` | Idle Airflow - Base Airflow (Coolant Temp) - State 4 | high | uint16 | 1×16 | 3.91998 … 16.0004 | g/s | Coolant Temp |  |
| `0x0CA6F0` | Idle Airflow - Base Airflow (Coolant Temp) - State 5 | high | uint16 | 1×16 | 11.0001 … 19.9997 | g/s | Coolant Temp |  |
| `0x0CA710` | Idle Airflow - Base Airflow (Coolant Temp) - State 6 | high | uint16 | 1×16 | 6.39954 … 13.0005 | g/s | Coolant Temp |  |
| `0x0CA780` | Idle Airflow - Minimum Airflow With Pedal Released (RPM) | high | uint16 | 1×20 | 0.300598 … 25.5005 | g/s | Engine Speed | `FFFF840C` |
| `0x0CA7D8` | Idle Airflow - Airflow Offset (Vehicle Speed) | high | uint16 | 1×12 | 0 … 2.74963 | g/s | Vehicle Speed | `FFFF83FC` |
| `0x0CAA08` | Idle Airflow - Airflow Offset for Raised Idle (zeros) | high | uint16 | 1×9 | -2.048e-07 … -2.048e-07 | g/s | Input (RAM FFFF8568) | `FFFF8508` |
| `0x0CAA1A` | Idle Airflow - Airflow Offset in Gear (Coolant Temp) A | medium | uint16 | 1×16 | 0.39978 … 8.0307 | g/s | Coolant Temp | `FFFF855C` |
| `0x0CAA3A` | Idle Airflow - Initial Reduction of In-gear Offset After Shift | medium | uint16 | 1×16 | 1.49994 … 9.53064 | g/s | Coolant Temp | `FFFF8564` |
| `0x0CAA5A` | Idle Airflow - In-gear Offset Ramp Rate | medium | uint16 | 1×16 | 0.00305176 … 0.00762939 | g/s per step | Coolant Temp |  |
| `0x0CAA90` | Idle Airflow - Airflow Offset for Radiator Fan | high | uint16 | 1×5 | 0 … 0.439453 | g/s | Radiator Fan Duty | `FFFF854C` |
| `0x0CAAB0` | Idle Airflow - Airflow Offset for Electrical Load (63F4) | medium | uint16 | 1×5 | 0 … 0.700378 | g/s | Electrical Load | `FFFF853C` |
| `0x0CAADA` | Idle Airflow - Airflow Offset in Gear (Coolant Temp) B | medium | uint16 | 1×16 | 0.39978 … 8.0307 | g/s | Coolant Temp |  |
| `0x0CAD18` | Idle Airflow - Airflow Offset (Ignition Retard) (zeros) | high | uint16 | 1×2 | 0 … 0 | g/s | Ignition Retard | `FFFF8618` |
| `0x0CAEF4` | Idle Airflow - Delay (Coolant Temp), Function 0x4E498 | high | uint16 | 1×16 | 24 … 55 | counter | Coolant Temp |  |
| `0x0CAF30` | Idle Airflow - Transmission Drag (Turbine RPM) | medium | uint16 | 1×7 | 0 … 36.8195 | g/s | Turbine Speed | `FFFF8720` |
| `0x0CAF3E` | Idle Airflow - Transmission Drag (Coolant Temp) | medium | uint16 | 1×16 | 0 … 7.32803 | g/s | Coolant Temp | `FFFF8720` |
| `0x0CB2F8` | Idle Airflow - Time After Shift - Limit A | medium | float | 1×16 | 50 … 60 | counter | Coolant Temp |  |
| `0x0CB338` | Idle Airflow - Time After Shift - Limit B | medium | float | 1×16 | 800 … 1000 | counter | Coolant Temp |  |
| `0x0DBA18` | Idle Airflow - Multiplier (Atmospheric Pressure) | high | uint16 | 1×5 | 1 … 1.69 | multiplier | Atmospheric Pressure | `FFFF8084` |
| `0x0DBAD0` | Idle Airflow - Throttle Angle for Airflow | high | float | 1×39 | 0.061 … 12.543 | deg | Idle Airflow | `FFFF83A8` |

## Idle - Catalyst Heating Airflow

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CAF80` | Catalyst Heating Airflow - Offset for Ignition Retard | high | uint16 | 1×8 | 0 … 3.99933 | g/s | Ignition Retard | `FFFF85C0` |
| `0x0CAFB4` | Catalyst Heating Airflow - Multiplier (Start Coolant Temp) | high | uint16 | 1×9 | 0.700012 … 1.89999 | multiplier | Coolant Temp at Start | `FFFF85C4` |

## Idle - Controller

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CA920` | Idle Controller - Airflow Offset (Expected RPM) | medium | uint16 | 1×6 | 2.56042 … 9.05151 | g/s | Expected Engine Speed | `FFFF84BC` |
| `0x0CB284` | Idle Controller - Expected RPM Filter (Error) | medium | float | 1×9 | 0.93 … 1 | factor | Error | `FFFF8454` |
| `0x0CB2D0` | Idle Controller - Limit 841C (RPM) | medium | float | 1×10 | 0 … 3 | ECU units | Engine Speed | `FFFF841C` |
| `0x0CB578` | Idle Controller - Correction Above Target RPM | high | uint16 | 9×5 | -24 … 30 | ECU units | Engine Speed Error and Input (RAM FFFF6C08) |  |
| `0x0CB60C` | Idle Controller - Correction Below Target RPM | high | uint16 | 9×5 | -20 … 117.188 | ECU units | Engine Speed Error and Input (RAM FFFF6C08) | `FFFF845C` |

## Idle - Cranking Airflow

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CB184` | Cranking Airflow - Maximum Airflow (Coolant Temp) | medium | float | 1×11 | 50 … 50 | g/s | Coolant Temp | `FFFF83EC` |
| `0x0CB1DC` | Cranking Airflow - RPM 83DC (Coolant Temp) | medium | float | 1×11 | 1050 … 1200 | rpm | Coolant Temp | `FFFF83DC` |
| `0x0CB234` | Cranking Airflow - Initial Airflow (Coolant Temp) | medium | float | 1×11 | 2.5 … 4.7 | g/s | Coolant Temp | `FFFF83C8` |
| `0x0CB910` | Cranking Airflow - Airflow Change (Coolant Temp, RPM Error) | medium | float | 11×8 | -0.546154 … 3.27692 | g/s | Coolant Temp and Engine Speed Error | `FFFF83CC` |

## Idle - Learning

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CB440` | Idle Learning - Learning Step (Time) A | high | float | 1×6 | 0.002 … 0.1 | ECU units | Time |  |
| `0x0CB470` | Idle Learning - Learning Step (Time) B | high | float | 1×6 | 0.001 … 0.001 | ECU units | Time | `FFFF86B8` |
| `0x0CB4A0` | Idle Learning - Learning Step (Attempt Count) | high | float | 1×6 | 0.001 … 0.1 | counter | Attempt Count | `FFFF86B8` |
| `0x0CB4D8` | Idle Learning - Offset (Vehicle Speed) | medium | float | 1×8 | -0.7 … 3 | ECU units | Vehicle Speed |  |
| `0x0CB510` | Idle Learning - Offset 86A8 (Function 0x4DDC2) | medium | float | 1×6 | -0.2 … 0.2 | ECU units | Input | `FFFF86A8` |

## Idle - Pedal Release Airflow

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CAC14` | Pedal Release Airflow - Offset (RPM) A | high | uint16 | 1×2 | 0.500488 … 0.500488 | g/s | Engine Speed |  |
| `0x0CAC3C` | Pedal Release Airflow - Offset (RPM) B | high | uint16 | 1×9 | 0 … 1.49994 | g/s | Engine Speed | `FFFF85D0` |
| `0x0CAC90` | Pedal Release Airflow - Final Offset (RPM) (zeros) | high | uint16 | 1×16 | 0 … 0 | g/s | Engine Speed |  |
| `0x0CACF0` | Pedal Release Airflow - Decay Rate (RPM) | high | uint16 | 1×16 | 0.0198364 … 0.0198364 | g/s per step | Engine Speed | `FFFF85E0` |

## Idle - Stall Protection

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CB390` | Stall Protection - RPM Margin (RPM) A | medium | float | 1×6 | 10 … 100 | rpm | Engine Speed | `FFFF867C` |
| `0x0CB3C0` | Stall Protection - RPM Margin (RPM) B | medium | float | 1×6 | 10 … 50 | rpm | Engine Speed | `FFFF8680` |
| `0x0CB400` | Stall Protection - Airflow Offset (RPM Drop) | medium | float | 1×10 | 0 … 10 | g/s | Engine Speed Change | `FFFF8684` |

## Idle - Supervision

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C2724` | Idle Supervision - Low RPM Counter | low | uint16 | 1×11 | 0 … 125 | counter | Engine Speed Below Target |  |

## Idle - Target RPM

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CA484` | Idle RPM - Gain Multiplier (Time Since Entry) A | medium | uint8 | 1×20 | 0.101562 … 1 | multiplier | Time Since Entry | `FFFF8464` |
| `0x0CA4E8` | Idle RPM - Gain Multiplier (Time Since Entry) B | medium | uint8 | 1×20 | 0.101562 … 1 | multiplier | Time Since Entry | `FFFF8470`, `FFFF8D07` |
| `0x0CA8CC` | Idle RPM - Offset 84A0 (Cam Angle Error) (zeros) | medium | uint16 | 1×7 | 0 … 0 | ECU units | Cam Angle Error | `FFFF84A0` |
| `0x0CA8E4` | Idle RPM - Battery Charging RPM | high | uint16 | 1×2 | 1000 … 1000 | rpm | Coolant Temp at Start | `FFFF8438` |
| `0x0CA8E8` | Idle RPM - Step With Weak Battery | high | uint16 | 1×16 | 0.976562 … 9.96094 | rpm | Coolant Temp at Start | `FFFF84A8` |
| `0x0CA97C` | Idle RPM - Allowed Error (Time Since Entry) | medium | uint16 | 1×20 | 50 … 400 | rpm | Time Since Entry | `FFFF8478` |

## Idle - Transmission Load Airflow

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CAD40` | Transmission Load Airflow - Offset (Converter Slip) A | medium | uint16 | 1×9 | 0 … 2.99988 | g/s | Converter Slip |  |
| `0x0CAD78` | Transmission Load Airflow - Offset (Converter Slip) B | medium | uint16 | 1×9 | 0 … 2.99988 | g/s | Converter Slip | `FFFF862C` |
| `0x0CADB4` | Transmission Load Airflow - Offset (RPM Drop) A | medium | uint16 | 1×10 | 0 … 0.0198364 | g/s | Engine Speed Change |  |
| `0x0CADF0` | Transmission Load Airflow - Offset (RPM Drop) B | medium | uint16 | 1×10 | 0 … 3.99933 | g/s | Engine Speed Change | `FFFF863C` |
| `0x0CAE2C` | Transmission Load Airflow - Maximum Offset (Converter Slip) | medium | uint16 | 1×10 | 99.9985 … 99.9985 | g/s | Converter Slip | `FFFF8688` |

## Idle Control

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CA7F0` | Idle Speed Target A\* | high | uint16 | 1×16 | 650 … 1600 | rpm | Coolant Temp | `FFFF8424` |
| `0x0CA810` | Idle Speed Target B\* | high | uint16 | 1×16 | 650 … 1600 | rpm | Coolant Temp |  |
| `0x0CA830` | Idle Speed Target C\* | high | uint16 | 1×16 | 650 … 1600 | rpm | Coolant Temp |  |
| `0x0CA850` | Idle Speed Target D\* | high | uint16 | 1×16 | 650 … 1350 | rpm | Coolant Temp |  |
| `0x0CA870` | Idle Speed Target E\* | high | uint16 | 1×16 | 900 … 1100 | rpm | Coolant Temp |  |
| `0x0CA890` | Idle Speed Target F\* | high | uint16 | 1×16 | 900 … 1425 | rpm | Coolant Temp | `FFFF8424` |

## Ignition Coils

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CC89C` | Ignition Coil - Dwell Time (RPM, Battery Voltage) | medium | uint16 | 15×5 | 384 … 1248 | counter | Engine Speed and Battery Voltage | `FFFF5E78` |

## Ignition Timing - Advance

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C809E` | Base Timing Idle (Above Speed Threshold)\* | high | uint8 | 1×9 | 16.9141 … 16.9141 | deg | Engine Speed | `FFFF7D34` |
| `0x0C80A7` | Base Timing Idle (Below Speed Threshold)\* | high | uint8 | 1×9 | 15.1562 … 15.1562 | deg | Engine Speed | `FFFF7D34` |
| `0x0C80B0` | Base Timing Idle\* | high | uint8 | 1×9 | 15.1562 … 15.1562 | deg | Engine Speed | `FFFF7D34` |
| `0x0C8E0C` | Base Timing A\* | high | uint8 | 15×14 | -17.5391 … 38.0078 | deg | Engine Load and Engine Speed | `FFFF7D44` Base Timing A after lookup |
| `0x0C8F18` | Base Timing B\* | high | uint8 | 15×14 | -17.5391 … 41.1719 | deg | Engine Load and Engine Speed | `FFFF7D48` |
| `0x0C903C` | Base Timing C\* | high | uint8 | 15×20 | -10.1562 … 45.0391 | deg | Engine Load and Engine Speed | `FFFF7D4C` |
| `0x0C91B8` | Base Timing D\* | high | uint8 | 15×20 | -10.1562 … 45.0391 | deg | Engine Load and Engine Speed | `FFFF7D50` |
| `0x0C931C` | Base Timing E\* | high | uint8 | 15×14 | -17.5391 … 38.0078 | deg | Engine Load and Engine Speed | `FFFF7D54` |
| `0x0C9428` | Base Timing F\* | high | uint8 | 15×14 | -17.5391 … 41.1719 | deg | Engine Load and Engine Speed | `FFFF7D58` |
| `0x0C954C` | Base Timing G\* | high | uint8 | 15×20 | -10.1562 … 45.0391 | deg | Engine Load and Engine Speed | `FFFF7D5C` |
| `0x0C96C8` | Base Timing H\* | high | uint8 | 15×20 | -10.1562 … 45.0391 | deg | Engine Load and Engine Speed | `FFFF7D60` |
| `0x0C9868` | Knock Correction Advance Max A\* | high | uint8 | 15×14 | 0 … 18.6328 | deg | Engine Load and Engine Speed | `FFFF7EC4` Maximum advance read from the Knock Correction Advance Max map |
| `0x0C99C8` | Knock Correction Advance Max B\* | high | uint8 | 15×20 | 0 … 21.0938 | deg | Engine Load and Engine Speed | `FFFF7EC4` Maximum advance read from the Knock Correction Advance Max map |

## Ignition Timing - Cam Angle

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C876C` | Cam Angle Timing - Retard While Cam Angle Lags A | high | uint8 | 1×9 | -4.92188 … 0 | deg | Cam Angle Error |  |
| `0x0C879C` | Cam Angle Timing - Retard While Cam Angle Lags B | high | uint8 | 1×9 | -4.92188 … 0 | deg | IAM | `FFFF7E90` |
| `0x0C87BC` | Cam Angle Timing - Multiplier (IAM) A | high | uint8 | 1×5 | 0.796875 … 1 | multiplier | IAM |  |
| `0x0C87D8` | Cam Angle Timing - Multiplier (IAM) B | high | uint8 | 1×5 | 0.796875 … 1 | multiplier | IAM |  |

## Ignition Timing - Catalyst Heating

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C89E4` | Catalyst Heating Timing - Retard (RPM) A (zeros) | high | uint8 | 1×8 | 0 … 0 | deg | Engine Speed |  |
| `0x0C8A0C` | Catalyst Heating Timing - Retard (RPM) B (zeros) | high | uint8 | 1×8 | 0 … 0 | deg | Engine Speed | `FFFF7DBC` |
| `0x0C8A48` | Catalyst Heating Timing - Multiplier Percent (Start Coolant Temp) | high | uint8 | 1×13 | 0 … 100 | % | Coolant Temp at Start | `FFFF7DC0` |
| `0x0C8AD0` | Catalyst Heating Timing - Duration (Start Coolant Temp) | high | uint16 | 1×13 | 312 … 7500 | counter | Coolant Temp at Start | `FFFF7DCC` |

## Ignition Timing - Compensation

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C812E` | Timing Compensation A (ECT)\* | high | uint8 | 1×16 | 0 … 9.84375 | deg | Coolant Temp |  |
| `0x0C813E` | Timing Compensation B (ECT)\* | high | uint8 | 1×16 | 0 … 15.1172 | deg | Coolant Temp | `FFFF7DA8` |
| `0x0C814E` | Timing Compensation C (ECT)\* | high | uint8 | 1×16 | -4.92188 … 15.1172 | deg | Coolant Temp |  |
| `0x0C815E` | Timing Compensation D (ECT)\* | high | uint8 | 1×16 | -4.92188 … 15.1172 | deg | Coolant Temp | `FFFF7DA8` |
| `0x0C818C` | Timing Compensation (IAT)\* | high | uint8 | 1×7 | -5.97656 … 0 | deg | Intake Temp | `FFFF7DAC` |

## Ignition Timing - Cylinder Balance

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C8514` | Cylinder Balance - Compensation (Crank Speed Difference) - Cylinder 1 | high | uint8 | 1×21 | -4.92188 … 15.1172 | deg | Crank Speed Difference | `FFFF7E70` |
| `0x0C8580` | Cylinder Balance - Compensation (Crank Speed Difference) - Cylinder 2 | high | uint8 | 1×21 | -4.92188 … 15.1172 | deg | Crank Speed Difference | `FFFF7E70` |
| `0x0C85EC` | Cylinder Balance - Compensation (Crank Speed Difference) - Cylinder 3 | high | uint8 | 1×21 | -4.92188 … 15.1172 | deg | Crank Speed Difference | `FFFF7E70` |
| `0x0C8658` | Cylinder Balance - Compensation (Crank Speed Difference) - Cylinder 4 | high | uint8 | 1×21 | -4.92188 … 15.1172 | deg | Crank Speed Difference | `FFFF7E70` |
| `0x0C86C4` | Cylinder Balance - Compensation (Crank Speed Difference) - Cylinder 5 | high | uint8 | 1×21 | -4.92188 … 15.1172 | deg | Crank Speed Difference | `FFFF7E70` |
| `0x0C8730` | Cylinder Balance - Compensation (Crank Speed Difference) - Cylinder 6 | high | uint8 | 1×21 | -4.92188 … 15.1172 | deg | Crank Speed Difference | `FFFF7E70` |
| `0x0C8818` | Cylinder Balance - Compensation (RPM) - Cylinder 1 (zeros) (unused) | medium | uint8 | 1×14 | 0 … 0 | deg | Engine Speed |  |
| `0x0C8860` | Cylinder Balance - Compensation (RPM) - Cylinder 2 (zeros) (unused) | medium | uint8 | 1×14 | 0 … 0 | deg | Engine Speed |  |
| `0x0C88A8` | Cylinder Balance - Compensation (RPM) - Cylinder 3 (zeros) (unused) | medium | uint8 | 1×14 | 0 … 0 | deg | Engine Speed |  |
| `0x0C88F0` | Cylinder Balance - Compensation (RPM) - Cylinder 4 (zeros) (unused) | medium | uint8 | 1×14 | 0 … 0 | deg | Engine Speed |  |
| `0x0C8938` | Cylinder Balance - Compensation (RPM) - Cylinder 5 (zeros) (unused) | medium | uint8 | 1×14 | 0 … 0 | deg | Engine Speed |  |
| `0x0C8980` | Cylinder Balance - Compensation (RPM) - Cylinder 6 (zeros) (unused) | medium | uint8 | 1×14 | 0 … 0 | deg | Engine Speed |  |

## Ignition Timing - Fuel Resume

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C825C` | Fuel Resume Timing - Retard (Coolant Temp) | medium | uint8 | 1×2 | -9.84375 … -9.84375 | deg | Coolant Temp | `FFFF7D4E`, `FFFF7DDC`, `FFFF7DE0` |

## Ignition Timing - Idle

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C8090` | Idle Timing - Retard (Atmospheric Pressure) | high | uint8 | 1×2 | 0.0390625 … 0.0390625 | deg | Atmospheric Pressure | `FFFF7D8C` |
| `0x0C809C` | Idle Timing - Timing (Coolant Temp) | high | uint8 | 1×2 | 15.1562 … 15.1562 | deg | Coolant Temp | `FFFF7D30` |
| `0x0C80E0` | Idle Timing - Retard (Load) | high | uint8 | 1×9 | 0.0390625 … 9.88281 | deg | Engine Load |  |
| `0x0C80F8` | Idle Timing - Minimum Timing (Coolant Temp) | high | uint8 | 1×3 | -20 … 0.0390625 | deg | Coolant Temp |  |
| `0x0C8124` | Idle Timing - Compensation (Start Coolant Temp) | high | uint8 | 1×10 | -15.0781 … 0.0390625 | deg | Coolant Temp at Start |  |
| `0x0C9B4C` | Idle Timing - Maximum Timing (Load, RPM) | high | float | 2×2 | 44 … 44 | deg | Engine Load and Engine Speed | `FFFF7D90` |
| `0x0C9B98` | Idle Timing - Timing (Load, RPM) | high | float | 9×6 | 15 … 15 | deg | Engine Load and Engine Speed |  |

## Ignition Timing - Knock Control

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C89B8` | Rough Correction Learning Delay (Increasing)\* | high | uint8 | 1×10 | 255 … 255 | counter | Engine Speed | `FFFF7ECF` |
| `0x0C8A98` | Feedback Correction Minimum Load\* | high | uint16 | 1×2 | 0.599976 … 0.599976 | g/rev | Engine Speed |  |
| `0x0C8DA0` | Fine Correction Retard Value\* | high | float | 1×13 | 0.35 … 0.35 | deg | Engine Speed | `FFFF7EE8` |

## Ignition Timing - Limits

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C7FF8` | Timing Limits - Minimum Timing (RPM) | high | uint8 | 1×8 | -9.10156 … 0.0390625 | deg | Engine Speed |  |
| `0x0C8020` | Timing Limits - Minimum Timing (Coolant Temp) | high | uint8 | 1×8 | -10.1562 … -1.01562 | deg | Coolant Temp | `FFFF7D14` Minimum allowed ignition timing |
| `0x0C8030` | Timing Limits - Maximum Timing (RPM) - Automatic (disabled, 69.65 deg) | high | uint8 | 1×2 | 69.6484 … 69.6484 | deg | Engine Speed | `FFFF7CF8`, `FFFF7CFC` |
| `0x0C8048` | Timing Limits - Maximum Timing (RPM) - 1st Gear, Manual (disabled) | high | uint8 | 1×5 | 69.6484 … 69.6484 | deg | Engine Speed |  |
| `0x0C8064` | Timing Limits - Maximum Timing (RPM) - 2nd Gear, Manual (disabled) | high | uint8 | 1×5 | 69.6484 … 69.6484 | deg | Engine Speed |  |
| `0x0C8080` | Timing Limits - Maximum Timing (RPM) - 3rd Gear, Manual (disabled) | high | uint8 | 1×5 | 69.6484 … 69.6484 | deg | Engine Speed |  |

## Ignition Timing - RPM Damping

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C81B8` | RPM Damping - Compensation (RPM Error) A | high | uint8 | 1×9 | -3.86719 … 3.86719 | deg | Engine Speed Error |  |
| `0x0C81E8` | RPM Damping - Compensation (RPM Error) B | high | uint8 | 1×9 | -5.97656 … 2.10938 | deg | Engine Speed Error |  |
| `0x0C8218` | RPM Damping - Compensation (RPM Error) C | high | uint8 | 1×9 | -3.86719 … 3.86719 | deg | Engine Speed Error |  |
| `0x0C8248` | RPM Damping - Compensation (RPM Error) D | high | uint8 | 1×9 | -5.97656 … 2.10938 | deg | Engine Speed Error |  |

## Ignition Timing - Tip-in Damping

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C8370` | Tip-in Damping - Retard (Throttle) - 1st Gear, Automatic (zeros) | high | uint8 | 1×2 | 0 … 0 | deg | Throttle Opening |  |
| `0x0C8394` | Tip-in Damping - Retard (Throttle) - 1st Gear, Manual | high | uint8 | 1×8 | -20.0391 … -9.84375 | deg | Throttle Opening |  |
| `0x0C83A4` | Tip-in Damping - Retard (Throttle) - 2nd Gear, Automatic (zeros) | high | uint8 | 1×2 | 0 … 0 | deg | Throttle Opening |  |
| `0x0C83C8` | Tip-in Damping - Retard (Throttle) - 2nd Gear, Manual | high | uint8 | 1×8 | -20.0391 … -20.0391 | deg | Throttle Opening |  |
| `0x0C83D8` | Tip-in Damping - Retard (Throttle) - 3rd Gear, Automatic (zeros) | high | uint8 | 1×2 | 0 … 0 | deg | Throttle Opening |  |
| `0x0C83FC` | Tip-in Damping - Retard (Throttle) - 3rd Gear, Manual | high | uint8 | 1×8 | -20.0391 … -20.0391 | deg | Throttle Opening |  |
| `0x0C840C` | Tip-in Damping - Retard (Throttle) - 4th Gear, Automatic (zeros) | high | uint8 | 1×2 | 0 … 0 | deg | Throttle Opening |  |
| `0x0C8430` | Tip-in Damping - Retard (Throttle) - 4th Gear, Manual | high | uint8 | 1×8 | -29.8828 … -20.0391 | deg | Throttle Opening |  |
| `0x0C8440` | Tip-in Damping - Retard (Throttle) - 5th Gear, Automatic (zeros) | high | uint8 | 1×2 | 0 … 0 | deg | Throttle Opening |  |
| `0x0C8464` | Tip-in Damping - Retard (Throttle) - 5th Gear, Manual | high | uint8 | 1×8 | -20.0391 … -20.0391 | deg | Throttle Opening |  |
| `0x0C8474` | Tip-in Damping - Retard (Throttle) - Unknown Gear, Automatic (zeros) | high | uint8 | 1×2 | 0 … 0 | deg | Throttle Opening | `FFFF7E38` |
| `0x0C8498` | Tip-in Damping - Retard (Throttle) - Unknown Gear, Manual | high | uint8 | 1×8 | 0 … 0 | deg | Throttle Opening | `FFFF7E38` |
| `0x0C84A0` | Tip-in Damping - Multiplier (Coolant Temp) A | high | uint8 | 1×16 | 29.6875 … 100 | multiplier | Coolant Temp | `FFFF7E40` |
| `0x0C84B0` | Tip-in Damping - Multiplier (Coolant Temp) B | high | uint8 | 1×16 | 29.6875 … 100 | multiplier | Coolant Temp | `FFFF7E40` |
| `0x0C8B3C` | Tip-in Damping - Share Percent (Step) - 1st Gear, Automatic (read directly by address) | high | float | 1×4 | 0 … 100 | % | Step |  |
| `0x0C8B5C` | Tip-in Damping - Share Percent (Step) - 1st Gear, Manual Below 3000 RPM (read directly by address) | high | float | 1×4 | 0 … 100 | % | Step |  |
| `0x0C8B7C` | Tip-in Damping - Share Percent (Step) - 1st Gear, Manual From 3000 RPM (read directly by address) | high | float | 1×4 | 0 … 100 | % | Step |  |
| `0x0C8B9C` | Tip-in Damping - Share Percent (Step) - 2nd Gear, Automatic (read directly by address) | high | float | 1×4 | 0 … 100 | % | Step |  |
| `0x0C8BBC` | Tip-in Damping - Share Percent (Step) - 2nd Gear, Manual Below 3000 RPM (read directly by address) | high | float | 1×4 | 0 … 100 | % | Step |  |
| `0x0C8BDC` | Tip-in Damping - Share Percent (Step) - 2nd Gear, Manual From 3000 RPM (read directly by address) | high | float | 1×4 | 0 … 100 | % | Step |  |
| `0x0C8BFC` | Tip-in Damping - Share Percent (Step) - 3rd Gear, Automatic (read directly by address) | high | float | 1×4 | 0 … 100 | % | Step |  |
| `0x0C8C1C` | Tip-in Damping - Share Percent (Step) - 3rd Gear, Manual Below 3000 RPM (read directly by address) | high | float | 1×4 | 0 … 100 | % | Step |  |
| `0x0C8C3C` | Tip-in Damping - Share Percent (Step) - 3rd Gear, Manual From 3000 RPM (read directly by address) | high | float | 1×4 | 0 … 100 | % | Step |  |
| `0x0C8C5C` | Tip-in Damping - Share Percent (Step) - 4th Gear, Automatic (read directly by address) | high | float | 1×4 | 0 … 100 | % | Step |  |
| `0x0C8C7C` | Tip-in Damping - Share Percent (Step) - 4th Gear, Manual Below 3000 RPM (read directly by address) | high | float | 1×4 | 0 … 75 | % | Step |  |
| `0x0C8C9C` | Tip-in Damping - Share Percent (Step) - 4th Gear, Manual From 3000 RPM (read directly by address) | high | float | 1×4 | 0 … 100 | % | Step |  |
| `0x0C8CBC` | Tip-in Damping - Share Percent (Step) - 5th Gear, Automatic (read directly by address) | high | float | 1×4 | 0 … 100 | % | Step |  |
| `0x0C8CDC` | Tip-in Damping - Share Percent (Step) - 5th Gear, Manual Below 3000 RPM (read directly by address) | high | float | 1×4 | 0 … 75 | % | Step |  |
| `0x0C8CFC` | Tip-in Damping - Share Percent (Step) - 5th Gear, Manual From 3000 RPM (read directly by address) | high | float | 1×4 | 0 … 100 | % | Step |  |
| `0x0C8D1C` | Tip-in Damping - Share Percent (Step) - Unknown Gear, Automatic (read directly by address) | high | float | 1×4 | 0 … 100 | % | Step |  |
| `0x0C8D3C` | Tip-in Damping - Share Percent (Step) - Unknown Gear, Manual Below 3000 RPM (read directly by address) | high | float | 1×4 | 0 … 100 | % | Step |  |
| `0x0C8D5C` | Tip-in Damping - Share Percent (Step) - Unknown Gear, Manual From 3000 RPM (read directly by address) | high | float | 1×4 | 0 … 100 | % | Step |  |

## Ignition Timing - Transmission Request

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C8278` | Shift Timing - Retard (Requested Torque Reduction) | high | uint8 | 1×6 | -45 … 0 | deg | Requested Torque Reduction | `FFFF7DEC` |
| `0x0C82B4` | Shift Timing - Retard Limit (Throttle) A | high | uint8 | 1×13 | 40.0781 … 40.0781 | deg | Throttle Angle Above Closed | `FFFF7DF8` |
| `0x0C82F8` | Shift Timing - Retard Limit (Throttle) B | high | uint8 | 1×13 | 40.0781 … 40.0781 | deg | Throttle Angle Above Closed | `FFFF7DFC` |
| `0x0C833C` | Shift Timing - Recovery Rate (Throttle) | high | uint8 | 1×13 | 1.05469 … 1.05469 | deg | Throttle Angle Above Closed | `FFFF7E00` |
| `0x0C8AEC` | Shift Timing - Multiplier (Coolant Temp) | high | float | 1×16 | 1 … 1 | multiplier | Coolant Temp |  |

## Ignition Timing - Vacuum

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C8358` | Vacuum Timing - Low Vacuum Retard (RPM) | high | uint8 | 1×3 | -9.84375 … 0 | deg | Engine Speed | `FFFF7E10` |
| `0x0C8364` | Vacuum Timing - Retard Multiplier (Manifold Vacuum) | high | uint8 | 1×2 | 0 … 1 | multiplier | Manifold Vacuum | `FFFF7E14` |

## Ignition Timing - Valve Lift Change

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C8A7C` | Valve Lift Timing - Timing Map Change Delay After Switch to High Lift | high | uint16 | 1×9 | 13 … 63 | counter | Engine Speed |  |

## Ignition Timing - Warm-up

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C9B20` | Warm-up Timing - Retard (Coolant Temp, Load) | high | uint8 | 7×4 | 0 … 15.1172 | deg | Coolant Temp and Engine Load | `FFFF7DD4` |

## Knock Sensor

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CBEE0` | Knock Sensor - Knock Window Delay (RPM) | high | uint16 | 1×4 | 63 … 282 | counter | Engine Speed | `FFFF5F4E` |
| `0x0CBEF0` | Knock Sensor - Knock Window Length (RPM) | medium | uint16 | 1×2 | 256 … 256 | counter | Engine Speed | `FFFF5F4C` |
| `0x0CC4B4` | Knock Sensor - Detection Threshold Multiplier (RPM) | high | float | 1×18 | 3.5 … 3.9 | multiplier | Engine Speed | `FFFF5F24` |
| `0x0CC5E4` | Knock Sensor - Signal to Level Conversion | high | float | 1×58 | 0 … 288 | ECU units | Sensor Voltage | `FFFF5EBC` |
| `0x0CC6F4` | Knock Sensor - Minimum Background Level (RPM) | high | float | 1×10 | 16.375 … 25 | ECU units | Engine Speed | `FFFF5F14` |

## Mass Airflow / Engine Load

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C2628` | MAF Limit (Maximum)\* | high | uint16 | 1×2 | 299.995 … 299.995 | g/s | Engine Speed | `FFFF6A70` |
| `0x0C266C` | MAF - Failsafe Airflow (Coolant Temp) | high | uint16 | 1×16 | 1.24969 … 4.99878 | g/s | Coolant Temp | `FFFF6A60` Mass airflow, `FFFF6A64`, `FFFF6A68`, `FFFF6A6C`, `FFFF6A70`, `FFFF6A74`, `FFFF6A78`, `FFFF6A9C`, `FFFF6AB0`, `FFFF6AB4` |
| `0x0C26CC` | MAF - Failsafe Engine Load (Coolant Temp) | high | uint16 | 1×16 | 1 … 1.70001 | g/rev | Coolant Temp | `FFFF6A7C`, `FFFF6A80`, `FFFF6A84` Engine load after pressure compensation, `FFFF6A8C` Engine load, `FFFF6A94`, `FFFF7294` |
| `0x0C26F4` | MAF - Engine Load Limit (RPM) | high | uint16 | 1×2 | 4 … 4 | g/rev | Engine Speed |  |
| `0x0C2878` | Engine Load Compensation (MP)\* | high | uint8 | 9×12 | 1 … 1 | multiplier | Manifold Pressure and Engine Speed | `FFFF6A88` |
| `0x0C2918` | MAF Compensation (IAT)\* | high | uint8 | 5×8 | 0.949219 … 1.0625 | multiplier | Intake Temp and Airflow | `FFFF6AA4` |
| `0x0C2950` | MAF - Second Intake Temp Compensation | high | uint8 | 2×2 | 1 … 1 | multiplier | Intake Temp and Airflow | `FFFF6AA8` |
| `0x0CC194` | MAF Sensor Scaling\* | high | float | 1×44 | 0.84039 … 297.693 | g/s | Sensor Voltage | `FFFF5CE4` |

## Miscellaneous - Sensor Scalings

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C03C0` | Intake Temp Sensor Scaling\* | high | float | 1×30 | -40 … 119.998 | degC | Sensor Voltage | `FFFF5CAC` |
| `0x0CBF34` | Coolant Temp Sensor Scaling\* | high | float | 1×16 | -40 … 120 | degC | Sensor Voltage | `FFFF5CBC` |

## Miscellaneous - Thresholds

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CCB74` | Radiator Fan Duty (ECT)\* | high | uint8 | 1×5 | 40 … 70 | % | Coolant Temp | `FFFF8804` |

## O2 Sensors - Front

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CC958` | Front O2 - Signal Filter (Airflow, Load) - Bank 1 | high | float | 6×3 | 0.9 … 0.9 | factor | Airflow and Engine Load | `FFFF87F8` |
| `0x0CC9C4` | Front O2 - Signal Filter (Airflow, Load) - Bank 2 | high | float | 6×3 | 0.9 … 0.9 | factor | Airflow and Engine Load | `FFFF87FC` |

## O2 Sensors - Front Heater

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C0518` | Front O2 Heater - Duty Battery Voltage Factor | medium | uint8 | 1×2 | 0.765625 … 1 | factor | Battery Voltage | `FFFF63CC` |
| `0x0C0524` | Front O2 Heater - Turn-on Delay (Start Coolant Temp) | medium | uint16 | 1×2 | 0 … 0 | counter | Coolant Temp at Start | `FFFF63E0` |
| `0x0C053C` | Front O2 Heater - Duty (Element Resistance) | medium | uint16 | 1×5 | 60.0006 … 100 | % | Element Resistance |  |
| `0x0C055C` | Front O2 Heater - Duty Limit (Element Resistance) | medium | uint16 | 1×5 | 0 … 75 | % | Element Resistance |  |
| `0x0C0590` | Front O2 Heater - Duty Ramp (Time) - Very Cold Start | medium | uint16 | 1×10 | 7.00073 … 100 | % | Time | `FFFF6394` |
| `0x0C05CC` | Front O2 Heater - Duty Ramp (Time) - Cold Start | medium | uint16 | 1×10 | 29.9988 … 100 | % | Time | `FFFF6394` |
| `0x0C0608` | Front O2 Heater - Duty Ramp (Time) - Warm Start | medium | uint16 | 1×10 | 75 … 100 | % | Time | `FFFF6394` |
| `0x0C064C` | Front O2 Heater - Base Duty | medium | uint16 | 6×6 | 39.9994 … 75 | % | Engine Speed and Engine Load | `FFFF63C8` |

## O2 Sensors - Rear Heater

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C2604` | Rear O2 Heater - Sensor Ready Threshold (Start Coolant Temp) | medium | uint16 | 1×13 | 5000 … 12000 | ECU units | Coolant Temp at Start | `FFFF6A54` |
| `0x0CBAAC` | Rear O2 Heater - Battery Voltage Factor | medium | uint8 | 1×5 | 0.761719 … 2.42188 | factor | Battery Voltage | `FFFF87B8` |
| `0x0CBAC8` | Rear O2 Heater - Heater Cutoff Load Threshold (RPM) | medium | uint16 | 1×5 | 0 … 1 | g/rev | Engine Speed | `FFFF87A4` |
| `0x0CBAEC` | Rear O2 Heater - Turn-on Delay (Start Coolant Temp) | medium | uint16 | 1×6 | 0 … 39 | counter | Coolant Temp at Start | `FFFF87BC` |
| `0x0CBB24` | Rear O2 Heater - Duty Right After Start | medium | uint16 | 1×11 | 59.7687 … 99.2004 | % | Coolant Temp at Start | `FFFF87A8` |
| `0x0CBB68` | Rear O2 Heater - Steady State Duty | medium | uint16 | 1×11 | 39.9994 … 70.0012 | % | Coolant Temp at Start | `FFFF87AC` |
| `0x0CBBAC` | Rear O2 Heater - Intermediate Duty | medium | uint16 | 1×11 | 29.9988 … 39.9994 | % | Coolant Temp at Start | `FFFF87B0` |
| `0x0CBBF4` | Rear O2 Heater - Duty Reduction (RPM, Load) | medium | uint16 | 6×6 | 0 … 20.9991 | % | Engine Speed and Engine Load | `FFFF87B4` |

## OBD Reported Values

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CBD18` | OBD Data - Maximum Airflow for Calculated Load | high | float | 1×18 | 197.691 … 197.691 | g/s | Engine Speed | `FFFF9A8C` |
| `0x0CBDA4` | OBD Data - Air Density Compensation | medium | float | 1×17 | 0.870632 … 1.13093 | ratio | Input | `FFFF9A88` |
| `0x0CBDF8` | OBD Data - Rear O2 Voltage at Stoichiometric | medium | float | 1×4 | 0.65 … 0.684 | V | Rear O2 Voltage | `FFFF9A7C`, `FFFF9A80` |

## Radiator Fans

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CCB8C` | Radiator Fan - Duty (Coolant Temp) - State 7 | high | uint8 | 1×4 | 45 … 70 | % | Coolant Temp | `FFFF8808` |

## Sensor Scalings and Filters

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CBFEC` | Sensor - Temperature Sensor Scaling (5EA8) | medium | float | 1×30 | -40 … 119.998 | degC | Sensor Voltage | `FFFF5EA8` |
| `0x0CC0A4` | Sensor - Pressure Signal Scaling 6A18 | low | float | 1×16 | 0 … 64 | ECU units | Input | `FFFF6A18` |
| `0x0CC25C` | Sensor - Filter (Airflow) A (unused) | low | float | 1×6 | 0.9 … 0.9 | factor | Airflow |  |
| `0x0CC28C` | Sensor - Filter (Airflow) B (unused) | low | float | 1×6 | 0.9 … 0.9 | factor | Airflow |  |
| `0x0CC3F0` | Sensor - Oil Temp Sensor Scaling | high | float | 1×31 | -40 … 150 | degC | Sensor Voltage | `FFFF6218` |

## Throttle - Position

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C2C44` | Throttle - Actual Opening Percent (RPM, Throttle Angle) | high | uint16 | 9×16 | 0 … 100 | % | Engine Speed and Throttle Angle | `FFFF6988`, `FFFF6990` |

## Torque Model

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C0888` | Torque Model - Atmospheric Pressure Factor (unused) | low | uint8 | 1×5 | 1 … 1 | factor | Atmospheric Pressure |  |
| `0x0C0924` | Torque Model - Engine Friction Torque | medium | uint16 | 1×16 | 27 … 61 | ECU torque units | Engine Speed | `FFFF656C`, `FFFF661C` |
| `0x0C0ACC` | Torque Model - Torque (RPM, Airflow) (unused) | low | uint16 | 16×14 | 0 … 333 | ECU torque units | Engine Speed and Airflow |  |
| `0x0C0D00` | Torque Model - Manifold Vacuum Reference (Pumping Loss) | medium | uint16 | 16×13 | -600.006 … -4.096e-06 | mmHg | Engine Speed and Input (RAM FFFF8048) | `FFFF6618` |
| `0x0C0F28` | Torque Model - Torque (RPM, Throttle Angle) (unused) | low | uint16 | 18×16 | 27 … 334.773 | ECU torque units | Engine Speed and Throttle Angle |  |
| `0x0C11E8` | Torque Model - Estimated Engine Torque | medium | uint16 | 14×18 | 0 … 372.867 | ECU torque units | Engine Load and Engine Speed | `FFFF6558` Estimated engine torque |

## Transmission / Torque

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C08A8` | Transmission - Flag 65D8 RPM Threshold | low | uint8 | 1×6 | 8000 … 8000 | rpm | Vehicle Speed | `FFFF6624` |
| `0x0C08D8` | Transmission - Flag 65D8 Load Threshold | low | uint8 | 1×10 | 3 … 3 | g/rev | Engine Speed | `FFFF6628` |
| `0x0C0974` | Transmission - RPM Margin Above Fuel Resume (RPM Rate of Change) | medium | float | 1×12 | 17.5 … 175 | rpm | RPM Rate of Change | `FFFF6620` |
| `0x0C09E4` | Transmission - Target RPM (Load), Scaled by Gear | low | float | 1×16 | 1400 … 2400 | rpm | Engine Load | `FFFF6634` |
| `0x0C0A3C` | Transmission - Target RPM Hysteresis | low | float | 1×6 | 150 … 750 | rpm | Engine Speed | `FFFF65F4`, `FFFF6638` |
| `0x0C145C` | Transmission - Flag 65D8 Threshold (Load, RPM) | low | uint16 | 15×16 | 200 … 500 | ECU torque units | Engine Load and Engine Speed | `FFFF65EC` |
| `0x0C2DA8` | Transmission - Steady State Load Threshold (Vehicle Speed, RPM) | low | uint16 | 10×7 | 0.900024 … 1.59998 | g/rev | Vehicle Speed and Engine Speed | `FFFF6E60` |

## Unidentified - Combustion (module 0x3C)

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C778C` | Combustion 0x3C - Map 7C92 - Low Valve Lift | low | uint16 | 12×16 | 0 … 52 | ECU units | Engine Load and Engine Speed |  |
| `0x0C797C` | Combustion 0x3C - Map 7C92 - Other States | low | int16 | 12×16 | 0 … 52 | ECU units | Engine Load and Engine Speed |  |

## Unidentified - Electrical Load (module 0x17)

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C071C` | Electrical Load - Minimum Battery Voltage (Run Time) | low | uint8 | 1×4 | 11.5625 … 12.5781 | V | Run Time | `FFFF642C` |
| `0x0C0730` | Electrical Load - Manifold Pressure Threshold, Throttle Closed | low | uint16 | 1×4 | 160 … 240 | mmHg | Engine Speed |  |
| `0x0C0750` | Electrical Load - Delay After Start (Coolant Temp) | low | uint16 | 1×6 | 2271 … 2271 | counter | Coolant Temp at Start | `FFFF644C` |

## Unidentified - Misc (module 0x24)

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C25CC` | Misc 0x24 - Constant 60 (Vehicle Speed) (unused) | low | uint16 | 1×2 | 60.0006 … 60.0006 | ECU units | Vehicle Speed |  |

## Unidentified - Misc (module 0x2B)

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C3E34` | Misc 0x2B - Manifold Pressure Offset (6FE8) | low | uint16 | 1×8 | 80 … 220 | mmHg | Input (RAM FFFF6FE4) | `FFFF6FE8` |

## Unidentified - Misc (module 0x4E)

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CAEB0` | Misc 0x4E - Limit 870C (RPM) | low | uint16 | 1×2 | 1.49918 … 1.49918 | ECU units | Engine Speed |  |

## Unidentified - PWM Output (module 0x56)

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CCC70` | PWM Output 0x56 - Duty After Start (Start Coolant Temp) | low | uint16 | 1×4 | 0.5 … 0.9375 | ECU units | Coolant Temp at Start | `FFFF8A8C` |
| `0x0CCCA0` | PWM Output 0x56 - Duty (RPM, Throttle Angle) | low | uint16 | 5×5 | 0.019989 … 1 | ECU units | Engine Speed and Throttle Angle | `FFFF8A8C` |

## Valve Lift - Oil Valve Control

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CCE78` | Lift Oil Valve - Integral Term (Current Error) - Bank 1 | medium | uint16 | 1×13 | 0 … 0.00469971 | ECU units | Current Error |  |
| `0x0CCEC8` | Lift Oil Valve - Integral Term (Current Error) - Bank 2 | medium | uint16 | 1×13 | 0 … 0.00469971 | ECU units | Current Error |  |
| `0x0CCF10` | Lift Oil Valve - Expected Current (Duty) - Bank 1 | medium | uint16 | 1×11 | 0 … 1.14301 | A | Valve Duty | `FFFF8AE4` |
| `0x0CCF54` | Lift Oil Valve - Expected Current (Duty) - Bank 2 | medium | uint16 | 1×11 | 0 … 1.14301 | A | Valve Duty | `FFFF8AE8` |

## Valve Lift - Switching

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CCF90` | Valve Lift - Throttle Angle Threshold (RPM) - Condition 3 | medium | float | 1×9 | 0 … 84 | deg | Engine Speed | `FFFF8AA0` |
| `0x0CCFD8` | Valve Lift - Throttle Angle Threshold (RPM) - Condition 4A | medium | float | 1×9 | 0 … 84 | deg | Engine Speed | `FFFF8AA4` |
| `0x0CD020` | Valve Lift - Throttle Angle Threshold (RPM) - Condition 4B | medium | float | 1×9 | 0 … 84 | deg | Engine Speed |  |
| `0x0CD064` | Valve Lift - Throttle Angle Threshold (RPM) - Condition 5 | medium | float | 1×8 | 0 … 84 | deg | Engine Speed | `FFFF8AA8` |
| `0x0CD0A4` | Valve Lift - Throttle Angle Threshold (RPM) - Condition 6 | medium | float | 1×8 | 0 … 84 | deg | Engine Speed | `FFFF8AAC` |

## Variable Valve Timing (AVCS)

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0CD2A0` | AVCS - Minimum Operating Temperature | medium | uint8 | 1×2 | -40 … -40 | degC | Input (RAM FFFFBED0) | `FFFF8C00` |
| `0x0CD2A2` | AVCS - Controller Gain Multiplier (Oil Temp) A | high | uint8 | 1×16 | 1 … 1 | multiplier | Oil Temp | `FFFF8C14` |
| `0x0CD2BC` | AVCS - Controller Gain Multiplier (Oil Temp) B | high | uint8 | 1×2 | 1 … 1 | multiplier | Oil Temp | `FFFF8C18` |
| `0x0CD2C8` | AVCS - Derivative Term Multiplier (Angle Error) - Bank 1 | high | uint8 | 1×2 | 1 … 1 | multiplier | Cam Angle Error | `FFFF8BE8`, `FFFF8C1C` |
| `0x0CD2D4` | AVCS - Derivative Term Multiplier (Angle Error) - Bank 2 | high | uint8 | 1×2 | 1 … 1 | multiplier | Cam Angle Error | `FFFF8C20` |
| `0x0CD2D6` | AVCS - Target Angle Multiplier (Oil Temp) | high | uint8 | 1×16 | 0.101562 … 1 | multiplier | Oil Temp | `FFFF8C4C` |
| `0x0CD2F0` | AVCS - Target Angle Multiplier (Throttle) | high | uint8 | 1×2 | 1 … 1 | multiplier | Throttle Opening |  |
| `0x0CD330` | AVCS - Learning Multiplier (RPM) | medium | uint8 | 1×15 | 1 … 1 | multiplier | Engine Speed | `FFFF8C78` |
| `0x0CD370` | AVCS - Learning Multiplier (Target Angle) | medium | uint8 | 1×12 | 1 … 1 | multiplier | Target Cam Angle | `FFFF8C7C`, `FFFF8C80` |
| `0x0CD37C` | AVCS - Learning Multiplier (Oil Temp) | medium | uint8 | 1×16 | 1 … 1 | multiplier | Oil Temp | `FFFF8C84` |
| `0x0CD394` | AVCS - Duty Learning Multiplier (Oil Temp) | medium | uint8 | 1×2 | 1 … 1 | multiplier | Oil Temp | `FFFF8CB4` |
| `0x0CD3B6` | AVCS - Maximum Valve Duty (Oil Temp) | high | uint16 | 1×16 | 56.7993 … 56.7993 | % | Oil Temp |  |
| `0x0CD3D6` | AVCS - Minimum Valve Duty (Oil Temp) | high | uint16 | 1×16 | 15.8493 … 15.8493 | % | Oil Temp |  |
| `0x0CD400` | AVCS - Position Compensation (Coolant Temp) A (zeros) | medium | uint16 | 1×2 | 0 … 0 | deg | Coolant Temp |  |
| `0x0CD40C` | AVCS - Position Compensation (Coolant Temp) B (zeros) | medium | uint16 | 1×2 | 0 … 0 | deg | Coolant Temp |  |
| `0x0CD450` | AVCS - Turn-on Delay After Start | high | uint16 | 1×16 | 250 … 3125 | counter | Coolant Temp at Start |  |
| `0x0CD49C` | AVCS - Target Angle at Idle (zeros) | medium | uint16 | 1×11 | 0 … 0 | deg | Engine Speed | `FFFF8C38` |
| `0x0CD4F0` | AVCS - Duty Learning Multiplier (RPM) | medium | uint16 | 1×15 | 0.5 … 1 | multiplier | Engine Speed | `FFFF8CB0` |
| `0x0CD544` | AVCS - Valve Current Integral Term - Bank 1 | high | uint16 | 1×13 | 0 … 0.00469971 | ECU units | Current Error | `FFFF8CC8` |
| `0x0CD594` | AVCS - Valve Current Integral Term - Bank 2 | high | uint16 | 1×13 | 0 … 0.00469971 | ECU units | Current Error | `FFFF8CCC` |
| `0x0CD5DC` | AVCS - Valve Current (Duty) | high | uint16 | 1×11 | 0 … 1.14301 | A | Valve Duty | `FFFF8CE0`, `FFFF8CE4`, `FFFF8CE8`, `FFFF8CEC` |
| `0x0CD63C` | AVCS - Duty (Angle Error, RPM) - Bank 1 | high | uint16 | 9×9 | -10.5499 … 5.99976 | % | Cam Angle Error and Engine Speed | `FFFF8BE4`, `FFFF8C04` |
| `0x0CD728` | AVCS - Duty (Angle Error, RPM) - Bank 2 | high | uint16 | 9×9 | -10.5499 … 5.99976 | % | Cam Angle Error and Engine Speed | `FFFF8BF0`, `FFFF8C0C` |
| `0x0CD7DC` | AVCS - Derivative Term - Bank 1 (zeros) | high | uint16 | 2×2 | -4.096e-07 … -4.096e-07 | ECU units | Cam Angle Error and Engine Speed | `FFFF8C08` |
| `0x0CD7F4` | AVCS - Derivative Term - Bank 2 (zeros) | high | uint16 | 2×2 | -4.096e-07 … -4.096e-07 | ECU units | Cam Angle Error and Engine Speed |  |
| `0x0CD860` | Intake Cam Advance Angle Cruise (AVCS)\* | high | uint16 | 14×11 | 0 … 49.9988 | deg | Engine Load and Engine Speed | `FFFF7E98`, `FFFF8C38` |
| `0x0CDA14` | Intake Cam Advance Angle Non-Cruise (AVCS)\* | high | uint16 | 14×18 | 0 … 49.9988 | deg | Engine Load and Engine Speed | `FFFF8C38` |

## Vehicle Speed Limiter

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C25C0` | Speed Limiter - Throttle Multiplier - 185-190 km/h Limit | high | uint8 | 1×2 | 0.101562 … 1 | multiplier | Vehicle Speed |  |
| `0x0DB83C` | Speed Limiter - Throttle Multiplier - 255-260 km/h Limit | high | uint8 | 1×2 | 0.101562 … 1 | multiplier | Vehicle Speed |  |
| `0x0DB854` | Speed Limiter - Throttle Multiplier - 225-230 km/h Limit | high | uint8 | 1×2 | 0.101562 … 1 | multiplier | Vehicle Speed | `FFFF6B2C` |

## Volumetric Efficiency

| Address | Name | Confidence | Type | Size | Range | Unit | Depends on | Result |
|---|---|---|---|---|---|---|---|---|
| `0x0C71A4` | Cylinder Filling - Volumetric Efficiency - Low Valve Lift | high | float | 13×11 | 0.63998 … 1.00266 | multiplier | Manifold Pressure and Engine Speed | `FFFF7A08` |
| `0x0C7440` | Cylinder Filling - Volumetric Efficiency - High Valve Lift | high | float | 13×11 | 0.555501 … 1.04216 | multiplier | Manifold Pressure and Engine Speed | `FFFF7A0C` |
