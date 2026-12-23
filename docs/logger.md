# CAN logger

A small Windows program that records 34 values from the ECU to a CSV file while you drive. It only reads. It changes nothing in the ECU.

## You need

- Windows. Nothing has to be installed except the driver of your interface.
- A J2534 interface with CAN (ISO 15765). The program lists all J2534 drivers on the computer and lets you choose. It was used with a Scanmatik SM2.

## Build and run

```
powershell -ExecutionPolicy Bypass -File logger/build.ps1
logger/Logger.exe
```

The script uses the C# compiler that comes with Windows. It makes a 32-bit program because J2534 drivers are 32-bit.

1. Plug in the interface and switch the ignition on.
2. Start `Logger.exe`. With several interfaces it asks once and remembers the answer. **C** changes the choice.
3. Drive. To stop, switch the ignition off or close the window.

Every ignition cycle makes a new file in `logger/logs/`. The files use commas and decimal points, UTF-8. `sessions.txt` lists the files with the ROM ID and
the stored fault codes. The number of samples per second depends on the interface.

## What it records

Engine and vehicle speed, pedal, throttle, air flow and sensor voltage, manifold and atmospheric pressure, lambda for both banks, commanded
lambda, fuel corrections and learned values, injection time, ignition timing, IAM, knock correction, valve lift, cam angles and valve duty,
coolant, oil and intake temperature, battery voltage, rear oxygen sensors. The last two columns are engine load in g/rev and notes.

The program beeps and writes a note when

- the mixture is leaner than lambda 0.95 after 2 seconds of full throttle (`LEAN`),
- IAM falls (`IAM DROPPED`), which means that the ECU has heard knock and takes ignition timing back.

`sound=0` in `logger/logger.ini` turns the sound off. If the ECU refuses SSM requests, the logger records a shorter list over OBD.

Do not run it while you flash a ROM.

## Options

| Option | Meaning |
|---|---|
| `--list` | print the installed J2534 drivers |
| `--dll <file>` | use this driver file |
| `--seconds <n>` | stop after n seconds |

## Test without a car

`logger/test/` holds a fake J2534 interface that passes the requests to the emulated ECU. Build the emulator and the logger first, then:

```
powershell -ExecutionPolicy Bypass -File logger/test/build.ps1
python -X utf8 logger/test/test.py rom/stock.bin values
```

| Test | Result with the stock ROM |
|---|---|
| `values` | 28 values put into the ECU memory come out in the right CSV columns |
| `obd` | the same with 9 values when the ECU refuses SSM |
| `dropout` | the ECU disappears and comes back; the logger opens a new file |
| `choice` | list of interfaces, wrong input, remembered choice. Adds two test entries to the registry of the current user and removes them |
