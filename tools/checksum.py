#!/usr/bin/env python3
"""Checks and corrects the checksums of a D2UH003R ROM file.

  python tools/checksum.py rom.bin                    check only, writes nothing
  python tools/checksum.py rom.bin --fix fixed.bin    writes a corrected copy

The input file is never changed and an existing file is never overwritten.
A correct checksum does not mean that the values in the maps are safe.

Exit code: 0 = all checksums are correct, 1 = at least one is wrong, 2 = not a D2UH003R ROM.
"""
import argparse, hashlib, os, struct, sys

ROM_ID, SIZE = b"D2UH003R", 0x100000
TABLE, ENTRIES = 0xFFB80, 17                 # 17 entries of 12 bytes: first address, last address, checksum
TARGET = 0x5AA5A55A                          # sum of the block as 32-bit words + checksum
STOCK_MD5 = "03f95f9cba08759570f0af58f5a0114d"


def stop(text):
    print("STOP: " + text)
    raise SystemExit(2)


def load(path):
    data = bytearray(open(path, "rb").read())
    if len(data) != SIZE or data[0x2000:0x2008] != ROM_ID:
        stop("%s is not a full D2UH003R ROM (%d bytes, ID at 0x2000: %r)" % (path, len(data), bytes(data[0x2000:0x2008])))
    return data


def blocks(data):
    """Yields (entry address, first, last, stored checksum, correct checksum) for every used entry."""
    for at in range(TABLE, TABLE + 12 * ENTRIES, 12):
        first, last, stored = struct.unpack_from(">3I", data, at)
        if first == 0 and last == 0:
            continue                         # empty entry, or a block that was switched off
        if first % 4 or (last + 1) % 4 or not first < last < SIZE:
            stop("damaged checksum table at 0x%05X" % at)
        words = struct.unpack(">%dI" % ((last + 1 - first) // 4), data[first:last + 1])
        yield at, first, last, stored, (TARGET - sum(words)) & 0xFFFFFFFF


def main():
    p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    p.add_argument("rom"); p.add_argument("--fix", metavar="OUTPUT")
    a = p.parse_args(); data = load(a.rom); found = list(blocks(data)); md5 = hashlib.md5(data).hexdigest()
    print("MD5 %s%s" % (md5, " (the stock file this project was made from)" if md5 == STOCK_MD5 else " (not the stock file this project was made from)"))
    for at, first, last, stored, good in found:
        print("  0x%05X-0x%05X  stored %08X  %s" % (first, last, stored, "OK" if stored == good else "WRONG, should be %08X" % good))
    wrong = [b for b in found if b[3] != b[4]]
    print("%d blocks, %d wrong" % (len(found), len(wrong)))
    if len(found) != 14:
        print("NOTE: a stock ROM has 14 blocks. Some checksums may have been switched off.")
    if not a.fix:
        return 1 if wrong else 0
    if os.path.exists(a.fix):
        stop("%s already exists" % a.fix)
    for _ in range(len(found) + 1):          # blocks may overlap, so repeat until every sum is correct
        wrong = [b for b in blocks(data) if b[3] != b[4]]
        if not wrong: break
        for at, _, _, _, good in wrong: struct.pack_into(">I", data, at + 8, good)
    else:
        stop("the checksums do not settle")
    with open(a.fix, "xb") as f: f.write(data)
    print("Written: %s" % a.fix); return 0


if __name__ == "__main__":
    sys.exit(main())
