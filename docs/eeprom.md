# EEPROM

> **Emulator only.** Nothing on this page was tried on a real ECU. The test uses the original program from the ROM and a virtual EEPROM chip.
> Reading a real chip and writing to one can fail in ways that the emulator does not show.

## Short answers

| Question | Answer |
|---|---|
| Can a scan tool read the EEPROM with normal SSM or OBD requests? | No. `A8` stops at address 34F and has no EEPROM access. Only the VIN comes out, over OBD 09 02 |
| Is a modified ROM needed? | No. The stock ROM accepts a small program into RAM over CAN and runs it |
| Can such a program read the chip? | Yes, all 256 words (emulator) |
| Can it write? | Yes, one word was changed and the other 255 stayed the same (emulator) |

## What is in it

At start-up the program reads 108 of the 256 words.

| Words (hex) | Contents |
|---|---|
| 00-16, even | a block of 6 bytes and its state, each three times. The program part that talks to another chip over SCI4 uses them, so they are probably immobiliser data |
| 18-32 | the VIN, three times |
| 33-35 | one word, three times |
| 36-74 | stored fault and learned data with a checksum |
| 7B-7D | one word, three times |

Important values are stored three times. The meaning of the words at 00-16 is not decoded here, and this project does not cover pairing keys.
The full table: [definitions/eeprom.csv](../definitions/eeprom.csv).

## The way in

```mermaid
sequenceDiagram
    participant PC
    participant ECU as ECU program
    participant RAM as program in RAM
    participant EE as EEPROM
    PC->>ECU: 10 43 programming session
    PC->>ECU: 27 01, 27 02 seed and key
    PC->>ECU: 10 42
    PC->>ECU: 34 download to FFFF3000
    loop blocks of 128 bytes
        PC->>ECU: B6 address and scrambled data
    end
    PC->>ECU: 37 end
    PC->>ECU: 31 01 02 02 02 start
    ECU->>RAM: checks the sum, jumps to FFFF3000
    RAM->>EE: 0x10A94 read word, 0x10B18 write word
```

- The words of the downloaded program must add up to 0x5AA5A55A, otherwise the ECU does not start it.
- The program can use the EEPROM functions that are already in the ROM.
- The normal engine program stops at this point. The ignition has to be switched off and on afterwards.

## Run the test

```
./out/sh7058emu eeprom ../rom/stock.bin
```

It starts the stock ROM with a virtual chip, reads the VIN back over OBD, sends the test program over the emulated CAN bus, reads all words, writes
one and reads everything again. All 15 checks pass with the stock ROM. The test cannot talk to a real ECU.

## On a real car

[FastECU](https://github.com/miikasyvanen/FastECU) has a protocol called `sub_ecu_eeprom_denso_sh7058_can` that reads the EEPROM of Denso SH7058
ECUs in the same way. It does not write. It was not tried on this ECU.

- Read first, twice, and compare the two files. Keep them before you change anything.
- A wrong word in the immobiliser block can stop the engine from starting.
- The dump holds the VIN. Do not post it.
