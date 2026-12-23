#!/usr/bin/env python3
"""Compares definitions/tables.csv with the table descriptors in your own ROM file.

  python tools/check_definitions.py rom.bin              check all 605 tables
  python tools/check_definitions.py rom.bin 0C8E0C       also print the values of one table

The ROM describes each table itself: size, axis addresses, data address, storage type and scale.
The check fails if tables.csv disagrees with any of them.
"""
import csv, os, struct, sys

HERE = os.path.dirname(os.path.abspath(__file__))
TYPES = {0x04: "uint8", 0x08: "uint16", 0x0C: "int8", 0x10: "int16"}       # 0 = no scale stored in the ROM
FORMAT = {"uint8": "B", "int8": "b", "uint16": "H", "int16": "h", "float": "f"}


def main(args):
    if not args or args[0] in ("-h", "--help"):
        print(__doc__); return 2
    d = open(args[0], "rb").read()
    if len(d) != 0x100000 or d[0x2000:0x2008] != b"D2UH003R":
        print("STOP: this is not a full D2UH003R ROM"); return 2
    with open(os.path.join(HERE, "..", "definitions", "tables.csv"), encoding="utf-8", newline="") as f:
        tables = list(csv.DictReader(f))
    u16 = lambda a: struct.unpack_from(">H", d, a)[0]; u32 = lambda a: struct.unpack_from(">I", d, a)[0]
    wrong = changed = 0
    for t in tables:
        at, cols, rows = int(t["descriptor"], 16), int(t["columns"]), int(t["rows"]); h = lambda k: int(t[k], 16)
        if cols > 1:    # 3D: columns, rows, x axis, y axis, data, type, scale, offset
            same = (u16(at), u16(at + 2), u32(at + 4), u32(at + 8), u32(at + 12)) == (cols, rows, h("x_address"), h("y_address"), h("address")); kind, sc = d[at + 16], at + 20
        else:           # 2D: size, type, axis, data, scale, offset
            same = (u16(at), u32(at + 4), u32(at + 8)) == (rows, h("y_address"), h("address")); kind, sc = d[at + 2], at + 12
        storage = t["storage_type"].split(" ")[0]
        if kind:
            same = same and TYPES.get(kind) == storage
            same = same and all(abs(float(t[k]) - v) <= 1e-6 * max(1e-3, abs(v)) for k, v in zip(("scale", "offset"), struct.unpack_from(">2f", d, sc)))
        if not same:
            wrong += 1; print("MISMATCH 0x%06X %s" % (h("address"), t["name"]))
        raw = struct.unpack_from(">%d%s" % (cols * rows, FORMAT[storage]), d, h("address"))
        val = [eval(t["expression"], {"__builtins__": {}}, {"x": x}) for x in raw]
        if any(abs(float(t[k]) - v) > 1e-4 * max(1, abs(v)) for k, v in (("min", min(val)), ("max", max(val)))): changed += 1
        if len(args) > 1 and int(args[1], 16) == h("address"):
            print("\n%s [%s], %s" % (t["name"], t["unit"], t["storage_type"]))
            axis = lambda k, n: struct.unpack_from(">%df" % n, d, h(k + "_address"))
            print("rows: %s [%s]%s" % (t["y_name"], t["y_unit"], ", columns: %s [%s]" % (t["x_name"], t["x_unit"]) if cols > 1 else ""))
            if cols > 1: print(" " * 9 + "".join("%9.4g" % v for v in axis("x", cols)))
            for i, y in enumerate(axis("y", rows)): print("%9.4g" % y + "".join("%9.4g" % v for v in val[i * cols:(i + 1) * cols]))
            print()
    print("%d tables, %d mismatches with the ROM descriptors, %d with a value range different from stock" % (len(tables), wrong, changed))
    return 1 if wrong else 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
