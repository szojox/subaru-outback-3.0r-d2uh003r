"""Logger test without a car: a real ROM in the emulator plus a fake J2534 interface.
  python -X utf8 test.py <rom> [values|obd|dropout|choice]     (first build.ps1 here, it fills out/; the emulator must be built too)
values: numbers put into the ECU memory must come out in the CSV columns; obd: the same when the ECU refuses SSM;
dropout: the ECU disappears and returns = a new file; choice: list of interfaces from the registry, remembered choice."""
import csv, glob, os, shutil, socket, subprocess, sys, tempfile, threading, time
HERE = os.path.dirname(os.path.abspath(__file__)); M = os.path.join(HERE, "..", ".."); W = os.path.join(HERE, "out")
sys.argv[1:] or sys.exit(__doc__); rom = os.path.abspath(sys.argv[1]); mm = 7.500635
# variable, value in RAM, column, expected value, tolerance
P = [("FFFF6BE0", 77, "vehicle speed [km/h]", 77, 0), ("FFFF6BF0", 3456.75, "engine speed [rpm]", 3456.75, .5), ("FFFF6B04", 81, "pedal [%]", 81, .3), ("FFFF6968", 62, "throttle [deg]", 62, .2), ("FFFF6A70", 87.65, "air flow [g/s]", 87.65, .02),
     ("FFFF68C8", 93 * mm, "manifold pressure [kPa]", 93, .6), ("FFFF6ED8", 95 * mm, "atmospheric pressure [kPa]", 95, .6), ("FFFF6B80", .93, "lambda B1 SSM", .93, .006), ("FFFF6B84", 1.07, "lambda B2 SSM", 1.07, .006),
     ("FFFF72F0", 1.05, "fuel correction B1 [%]", 5, .5), ("FFFF76E0", -.08, "fuel learning B1 [%]", -8, .5), ("FFFF72F4", 1.1, "fuel correction B2 [%]", 10, .5), ("FFFF76E4", .02, "fuel learning B2 [%]", 2, .5),
     ("FFFF7CDC", 31.5, "ignition timing [deg]", 31.5, .3), ("FFFF3018", .75, "IAM (1 = no knock)", .75, .001), ("FFFF7ED8", -1.5, "learned knock correction [deg]", -1.5, .01), ("FFFF7EC8", 9, "timing advance with learning [deg]", 7.5, .3),
     ("FFFF8A92b", 3, "valve lift (1 = low; 3 = high)", 3, 0), ("FFFF8B6C", 48, "cam angle B1 [deg]", 48, .6), ("FFFF8B70", 47, "cam angle B2 [deg]", 47, .6), ("FFFF8BC4", 40, "cam valve duty B1 [%]", 40, .3), ("FFFF8BC8", 45, "cam valve duty B2 [%]", 45, .3),
     ("FFFF5CBC", 88, "coolant [C]", 88, .6), ("FFFF6218", 92, "oil [C]", 92, .6), ("FFFF5CAC", 21, "intake air [C]", 21, .6), ("FFFF5CB4", 13.84, "battery [V]", 13.84, .06), ("FFFF5CCC", .62, "rear O2 B1 [V]", .62, .006), ("FFFF5CD0", .71, "rear O2 B2 [V]", .71, .006)]

what = sys.argv[2] if len(sys.argv) > 2 else "values"
T = tempfile.mkdtemp(prefix="logger_"); [shutil.copy(f, T) for f in glob.glob(os.path.join(W, "*.*"))]; EXE = os.path.join(T, "Logger.exe"); DLL = os.path.join(T, "FakeJ2534.dll")
s = socket.socket(); s.bind(("127.0.0.1", 0)); port = s.getsockname()[1]; s.close()
def server(p=port, pins=P):
    srv = subprocess.Popen([os.path.join(M, "emulator", "out", "sh7058emu.exe"), "diagserver", rom, str(p)] + ["%s=%s" % (x[0], x[1]) for x in pins], stdout=subprocess.PIPE, text=True)
    while "ready" not in (l := srv.stdout.readline()):
        if srv.poll() is not None: sys.exit("the emulator did not start")
    srv.notes = []; threading.Thread(target=lambda: [srv.notes.append(x.rstrip()) for x in srv.stdout], daemon=True).start(); return srv
def start(*a, we=None, **env): return subprocess.Popen([EXE, *a], env=dict(os.environ, FAKE_J2534_PORT=str(port), **env), stdin=subprocess.PIPE if we is not None else subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
def text_of(p, we=None, t=70): return p.communicate(we, timeout=t)[0].decode("cp852", "replace")
def files(): return sorted(glob.glob(os.path.join(T, "logs", "*.csv")))
def load(f):
    R = list(csv.reader(open(f, encoding="utf-8-sig"), delimiter=",")); assert len(R) > 1 and all(len(x) == len(R[0]) for x in R), "wrong number of columns"; return R[0], R[1:]
def compare(H, D, ma=lambda k: True):
    errors = 0
    for z, _, k, o, tol in P:
        v = [float(x[H.index(k)]) for x in D if x[H.index(k)] != ""]
        if not ma(k):
            if what == "obd" and k.startswith(OTHER): errors += len(v) < len(D); print("other", k, v[-1:], len(v), "of", len(D))
            else: errors += bool(v)
            continue
        wrong = len(v) < len(D) or max(abs(x - o) for x in v) > tol + 1e-9; errors += wrong; print("%-5s %-36s %-9s %8g  CSV %s" % ("FAIL" if wrong else "ok", k, z, o, "%g..%g (%d of %d)" % (min(v), max(v), len(v), len(D)) if v else "empty"))
    return errors
srv = None; errors = 0
try:
    if what in ("values", "obd"):
        srv = server(); out = text_of(start("--dll", DLL, "--seconds", "20", **({"FAKE_NO_SSM": "1"} if what == "obd" else {}))); H, D = load(files()[0]); print("\n".join(x for x in out.replace("\r", "\n").split("\n") if "|" not in x and x.strip()))
        OBD = "engine_speed vehicle_speed ignition_timing fuel_correction fuel_learning coolant intake_air".split(); OTHER = ("air flow [", "manifold pressure", "pedal")   # OTHER: OBD takes them from other variables than the pinned ones
        errors = compare(H, D[1:] if what == "obd" else D, (lambda k: any(k.replace(" ", "_").startswith(x) for x in OBD)) if what == "obd" else (lambda k: True))
        for k in ("commanded lambda", "lambda B1", "lambda B2"): v = [x[H.index(k)] for x in D]; errors += "" in v; print(k, sorted(set(v)), "empty:", v.count(""))
        print("rows:", len(D), "| no reply in the emulator:", srv.notes[:3])
    elif what == "dropout":
        srv = server(); p = start("--dll", DLL); o = []; threading.Thread(target=lambda: o.append(p.stdout.read()), daemon=True).start(); time.sleep(6); srv.kill(); time.sleep(5); n1 = len(files()); l1 = len(load(files()[0])[1])
        srv = server(); time.sleep(8); p.kill(); time.sleep(.5); f = files(); errors += n1 != 1 or len(f) != 2 or l1 < 5; print("files after the dropout:", n1, "rows:", l1, "| after the return:", len(f), "rows (program killed while running):", len(open(f[-1], encoding="utf-8-sig").readlines()) - 1); print(o[0].decode("cp852", "replace").replace("\r", "\n")[-1500:] if o else "")
    elif what == "choice":
        import winreg as w
        K = r"SOFTWARE\PassThruSupport.04.04"; H = w.HKEY_CURRENT_USER
        try: w.CloseKey(w.OpenKey(H, K)); sys.exit("the registry key already exists, not touching it")
        except FileNotFoundError: pass
        def add(n):
            with w.CreateKey(H, K + "\\" + n) as k: w.SetValueEx(k, "Name", 0, w.REG_SZ, n); w.SetValueEx(k, "FunctionLibrary", 0, w.REG_SZ, DLL); w.SetValueEx(k, "ISO15765", 0, w.REG_DWORD, 1)
        added = []
        try:
            srv = server()
            added.append("Test A"); add("Test A"); a = text_of(start("--seconds", "2")); ok1 = "Number and Enter" not in a and "Connected: Test A" in a
            added.append("Test B"); add("Test B"); b = text_of(start("--seconds", "2", we=b""), b"9\r\n2\r\n"); ok2 = "1. Test A" in b and "Connected: Test B" in b
            c = text_of(start("--seconds", "2")); ok3 = "Number and Enter" not in c and "Connected: Test B" in c; errors = 3 - ok1 - ok2 - ok3
            print("one interface, no question:", ok1, "| two, chosen from the list (wrong number first):", ok2, "| next start remembers:", ok3); print(b[:900] if errors else "")
        finally:
            for n in added:
                try: w.DeleteKey(H, K + "\\" + n)
                except OSError: pass
            try: w.DeleteKey(H, K)
            except OSError: pass
finally:
    if srv: srv.kill()
    time.sleep(.3); shutil.rmtree(T, ignore_errors=True)
print(what, "ERRORS:", errors); sys.exit(errors > 0)
