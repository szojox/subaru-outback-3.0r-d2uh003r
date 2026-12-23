"""Checks the emulator's FPU vectors with exact arithmetic (Fraction), truncation towards zero as in the SH7058 hardware manual, section 3.

  sh7058emu fpvectors vectors.txt 100000
  python check_fpu.py vectors.txt
"""
import sys, collections
from fractions import Fraction as Fr
QN, INF, MAX = 0x7FBFFFFF, 0x7F800000, 0x7F7FFFFF
nan = lambda x: (x & 0x7FFFFFFF) > INF
snan = lambda x: nan(x) and x & 0x400000
inf = lambda x: (x & 0x7FFFFFFF) == INF
fl = lambda x: x if x & 0x7F800000 else x & 0x80000000
sg = lambda x: x >> 31
def val(x):
    x = fl(x); e = x >> 23 & 255
    if e == 0: return Fr(0)
    v = Fr(x & 0x7FFFFF | 0x800000) * Fr(2) ** (e - 150)
    return -v if sg(x) else v
def rz(v, zs=0):
    if v == 0: return zs << 31
    s = v < 0; v = abs(v); e = 0
    import math
    e = v.numerator.bit_length() - v.denominator.bit_length()
    if v < Fr(2) ** e: e -= 1
    m = int(v / Fr(2) ** (e - 23))
    if e > 127: return s << 31 | MAX
    if e < -126: return s << 31
    return s << 31 | (e + 127) << 23 | m & 0x7FFFFF
def expect(op, a, b, d):
    if op == 'sub':
        if nan(a) or nan(b): return QN
        a ^= 1 << 31; op = 'add'
    if op in ('eq', 'gt'):
        if nan(a) or nan(b): return 0
        key = lambda x: (1 if not sg(x) else -1) * Fr(10) ** 60 if inf(x) else val(x)
        return int(key(b) == key(a)) if op == 'eq' else int(key(b) > key(a))
    if op == 'flt': return rz(Fr(a - (1 << 32) if a >> 31 else a))
    if op == 'ftrc':
        if nan(a): return 0x80000000
        if inf(a) or abs(val(a)) >= 1 << 31: return 0x80000000 if sg(a) else 0x7FFFFFFF
        return int(val(a)) & 0xFFFFFFFF
    if nan(a) or nan(b) or op == 'mac' and nan(d): return QN
    a, b, d = fl(a), fl(b), fl(d); s = sg(a) ^ sg(b)
    if op == 'add':
        if inf(a) and inf(b): return a if a == b else QN
        if a == 0xFF800000 and b == MAX: return INF              # erratum 3.6
        if inf(a): return a
        if inf(b): return b
        return rz(val(a) + val(b), sg(a) & sg(b) if val(a) == val(b) == 0 else 0)
    if op == 'mul':
        if inf(a) or inf(b): return QN if val(a) == 0 and not inf(a) or val(b) == 0 and not inf(b) else s << 31 | INF
        return rz(val(a) * val(b), s)
    if op == 'div':                                             # b / a
        za, zb = not inf(a) and val(a) == 0, not inf(b) and val(b) == 0
        if za and zb or inf(a) and inf(b): return QN
        if inf(b) or za: return s << 31 | INF
        if inf(a): return s << 31
        return rz(val(b) / val(a), s)
    if op == 'mac':
        if inf(a) or inf(b):
            if not inf(a) and val(a) == 0 or not inf(b) and val(b) == 0: return QN
            return QN if inf(d) and sg(d) != s else s << 31 | INF
        if inf(d): return d
        p = val(a) * val(b); zs = s & sg(d) if p == 0 and val(d) == 0 else 0
        return rz(p + val(d), zs)
bad = collections.Counter(); n = collections.Counter()
for l in open(sys.argv[1]):
    op, a, b, d, r, c = l.split(); a, b, d, r = (int(x, 16) for x in (a, b, d, r)); n[op] += 1
    e = expect(op, a, b, d)
    if e != r:
        bad[op] += 1
        if bad[op] <= 3: print(f'DIFFERENCE {op} {a:08x} {b:08x} {d:08x}: emu {r:08x}, expected {e:08x}')
print('checked', dict(n)); print('errors:', dict(bad) or 'none'); sys.exit(bool(bad))
