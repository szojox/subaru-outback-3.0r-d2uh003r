# RAM variables

64 addresses, generated from [ram_variables.csv](ram_variables.csv). `float` values are big-endian.

The ECU does not return these addresses over CAN. They are useful in the emulator and when reading the code. For logging in the car use the [logger parameters](LOGGER.md).

| Address | Type | Meaning | Unit | Confidence | Evidence |
|---|---|---|---|---|---|
| `FFFF3018` | float | IAM (ignition advance multiplier): 1 = full knock advance map, 0 = withdrawn after knock | 0-1 | high | code + emulator |
| `FFFF302C` | float[] | Stored fine knock learning, next cells every 8 bytes (FFFF302C + 8n) | deg | high | code + emulator |
| `FFFF7EA8` | float | Feedback knock correction (current retard) | deg | high | code + emulator |
| `FFFF7ED8` | float | Fine knock learning applied now | deg | high | code + emulator |
| `FFFF7EC4` | float | Maximum advance read from the Knock Correction Advance Max map | deg | high | code + emulator |
| `FFFF7EC8` | float | Knock advance after multiplication by IAM | deg | high | code + emulator |
| `FFFF7EA4` | float | Total knock correction (7EA8 + 7EC8 + 7ED8) | deg | high | code + emulator |
| `FFFF6BF0` | float | Engine speed | rpm | high | code + emulator |
| `FFFF7D74` | float | Engine speed used for the timing maps | rpm | high | code + emulator |
| `FFFF6A8C` | float | Engine load | g/rev | high | code + emulator |
| `FFFF6A84` | float | Engine load after pressure compensation | g/rev | high | code |
| `FFFF6A60` | float | Mass airflow | g/s | high | code |
| `FFFF69FC` | float | Coolant temperature | degC | high | code + emulator |
| `FFFF6A00` | float | Coolant temperature (second variable, used as start temperature) | degC | high | code |
| `FFFF6A08` | float | Intake air temperature | degC | high | code |
| `FFFF6BB0` | float | Oil temperature | degC | high | code |
| `FFFF6B04` | float | Accelerator pedal | % | high | code + emulator |
| `FFFF6970` | float | Throttle angle | deg | high | code |
| `FFFF698C` | float | Throttle angle above the closed position | deg | high | code |
| `FFFF68C8` | float | Manifold absolute pressure | mmHg | high | code |
| `FFFF68CC` | float | Manifold pressure relative to atmosphere | mmHg | high | code |
| `FFFF6ED4` | float | Atmospheric pressure | mmHg | high | code |
| `FFFF6BDC` | float | Vehicle speed | km/h | high | code |
| `FFFF5CB4` | float | Battery voltage | V | high | code |
| `FFFF785C` | float | Commanded open loop enrichment (lambda = 1 / (1 + x)) | - | high | code + drive log |
| `FFFF786C` | float | Minimum enrichment from the accelerator pedal (table 0x0C57CC) | - | high | code + drive log |
| `FFFF7884` | float | Enrichment from Primary Open Loop Fueling A (used when IAM = 0) | - | high | code + emulator |
| `FFFF7888` | float | Enrichment from Primary Open Loop Fueling B (used when IAM = 1) | - | high | code + emulator |
| `FFFF7200` | float | Injector pulse width | us | medium | code |
| `FFFF7F94` | float | Fuel flow used by the fuel pump control | - | high | code + emulator |
| `FFFF7F9C` | byte | Fuel pump stage, bits 0-1: 3 = 100 %, 2 = 67 %, 1 = 33 % | - | high | code + emulator |
| `FFFF7D44` | float | Base Timing A after lookup (B-H follow every 4 bytes, up to FFFF7D60) | deg | high | code + emulator |
| `FFFF7CF4` | float | Maximum allowed ignition timing | deg | high | code |
| `FFFF7D14` | float | Minimum allowed ignition timing | deg | high | code |
| `FFFF7DC4` | float | Ignition retard after start | deg | medium | code |
| `FFFF7E94` | float | Cam angle error used by the timing compensation | deg | high | code |
| `FFFF8C28` | float | Target AVCS angle, bank 1 | deg | high | code |
| `FFFF8C2C` | float | Target AVCS angle, bank 2 | deg | high | code |
| `FFFF8CD8` | float | AVCS valve current error (expected FFFF8CE0 - measured FFFF8CD0), bank 1 | A | high | code |
| `FFFF8CDC` | float | AVCS valve current error (expected FFFF8CE4 - measured FFFF8CD4), bank 2 | A | high | code |
| `FFFF8A92` | byte | Valve lift state: 1 = low, 3 = high | - | high | code |
| `FFFF6E48` | byte | Gear | - | high | code |
| `FFFF6478` | float | Transmission turbine speed (from CAN) | rpm | medium | code |
| `FFFF6500` | float | Requested torque | Nm | medium | code |
| `FFFF6558` | float | Estimated engine torque | Nm | medium | code |
| `FFFF82A4` | float | Requested torque from the pedal | Nm | high | code + emulator |
| `FFFF8428` | float | Target idle speed | rpm | high | code |
| `FFFF8394` | float | Requested idle airflow | g/s | medium | code |
| `FFFF8837` | byte | Radiator fan stage from coolant temperature (0-2) | - | high | code + emulator |
| `FFFF6698` | float | Vehicle speed used by the cruise control | km/h | high | code |
| `FFFF6858` | float | Cruise control set speed | km/h | high | code |
| `FFFF67FC` | byte | Cruise control active | - | medium | code |
| `FFFF659B` | byte | SI-DRIVE mode (1 = S, 2 = S#, 3 = I) | - | high | code + emulator |
| `FFFF81D4` | float | Requested torque from the pedal after mode selection | ECU torque units | high | code + emulator |
| `FFFF8240` | float | Requested torque limit in mode I (stock 200-250) | ECU torque units | high | code + emulator + drive log |
| `FFFF6488` | byte | State from the transmission CAN frame (0/1/2/4), meaning unknown | - | medium | code |
| `FFFF6482` | uint16 | Counter since the last change of FFFF6488 | cycles | high | code |
| `FFFF8B6C` | float | Actual AVCS angle, bank 1 | deg | high | code + emulator |
| `FFFF8B70` | float | Actual AVCS angle, bank 2 | deg | high | code + emulator |
| `FFFF7CDC` | float | Final ignition timing (next cylinders every 4 bytes) | deg | medium | code + emulator |
| `FFFF71F0` | float | Injector pulse width after all multipliers, bank 1 | us | medium | code + emulator |
| `FFFF7240` | float | Injector pulse width from airflow only | us | high | code + emulator |
| `FFFF8BC8` | float | AVCS valve duty, bank 2 (bank 1: FFFF8BC4) | % | high | code + emulator |
| `FFFF8C5C` | float | Learned AVCS holding duty, bank 2 (bank 1: FFFF8C58), starts at 40 | % | high | code + emulator |
