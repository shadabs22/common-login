"""Tiny adb UI driver for the AuthWireframeKit smoke tests: python ui.py <cmd> [args]
Finds elements by text, accessibility description or hint (UI Automator dump).
cmds: dump | tap "<text>" [index] | has "<text>" | texts | shot <name> | type "<text>" | key <code> | taptxt-field "<hint>"
"""
import subprocess, sys, re, time, xml.etree.ElementTree as ET
sys.stdout.reconfigure(encoding="utf-8")
import os, shutil
ADB = os.environ.get("ADB") or shutil.which("adb") or os.path.join(os.environ.get("ANDROID_HOME", ""), "platform-tools", "adb")
SHOTS = os.path.join(os.path.dirname(os.path.abspath(__file__)), "screenshots")
os.makedirs(SHOTS, exist_ok=True)
def adb(*a, binary=False):
    r = subprocess.run([ADB, *a], capture_output=True)
    return r.stdout if binary else r.stdout.decode("utf-8", "replace")
def nodes():
    x = ""
    for _ in range(6):
        adb("shell", "rm", "-f", "/sdcard/ui.xml")
        adb("shell", "uiautomator", "dump", "/sdcard/ui.xml")
        x = adb("shell", "cat", "/sdcard/ui.xml")
        if x.strip().startswith("<?xml"):
            break
        time.sleep(1)  # dump fails while animations run; never reuse a stale file
    root = ET.fromstring(x[x.index("<?xml"):])
    out = []
    for n in root.iter("node"):
        label = " | ".join(v for v in (n.get("text"), n.get("content-desc"), n.get("hint")) if v)
        b = list(map(int, re.findall(r"\d+", n.get("bounds"))))
        out.append((label, b, n))
    return out
def kb_shown():
    return "mInputShown=true" in adb("shell", "dumpsys", "input_method")
def hidekb():
    if kb_shown():
        adb("shell", "input", "keyevent", "4"); time.sleep(0.6)
def find(text, index=0, scroll=True):
    for attempt in range(6):
        ns = nodes()
        exact = [(l, b, n) for l, b, n in ns if text in [p.strip() for p in l.split(" | ")]]
        exact.sort(key=lambda t: 0 if any(c in t[2].get("class", "") for c in ("EditText", "Button")) else 1)
        m = [(l, b) for l, b, n in exact]
        if not m:
            m = [(l, b) for l, b, n in ns if text in l]
        if len(m) > index:
            return m[index][1]
        if not scroll: break
        hidekb()
        # swipe up, then (after 3 tries) down
        W, H = max(b[2] for l, b, n in ns), max(b[3] for l, b, n in ns)
        x, lo, hi = str(W // 2), str(int(H * 0.75)), str(int(H * 0.40))
        if attempt < 3: adb("shell", "input", "swipe", x, lo, x, hi, "300")
        else: adb("shell", "input", "swipe", x, hi, x, lo, "300")
        time.sleep(0.8)
    raise SystemExit(f"NOT FOUND: {text!r}")
cmd = sys.argv[1]
if cmd == "tap":
    b = find(sys.argv[2], int(sys.argv[3]) if len(sys.argv) > 3 else 0)
    adb("shell", "input", "tap", str((b[0]+b[2])//2), str((b[1]+b[3])//2)); print("tapped", sys.argv[2])
elif cmd == "hidekb":
    hidekb()
elif cmd == "has":
    hidekb()
    labels = [l for l, b, n in nodes()]
    ok = any(sys.argv[2] in l for l in labels)
    if not ok:
        try: find(sys.argv[2]); ok = True
        except SystemExit: pass
    print(("PASS" if ok else "FAIL") + f": has {sys.argv[2]!r}")
    if not ok: print("   screen:", [l for l, b, n in nodes() if l.strip()])
elif cmd == "hasnot":
    labels = [l for l, b, n in nodes()]
    ok = not any(sys.argv[2] in l for l in labels)
    print(("PASS" if ok else "FAIL") + f": absent {sys.argv[2]!r}")
    if not ok: print("   screen:", labels)
elif cmd == "enabled":  # enabled <label> [true|false]: prints the state; with an expected value, PASS/FAIL
    want = sys.argv[3] if len(sys.argv) > 3 else None
    states = [n.get("enabled") for l, b, n in nodes() if sys.argv[2] in [p.strip() for p in l.split(" | ")]]
    if want is None:
        print(f"{sys.argv[2]!r} enabled={states}")
    else:
        ok = bool(states) and all(s == want for s in states)
        print(("PASS" if ok else "FAIL") + f": {sys.argv[2]!r} enabled={states} (expected {want})")
elif cmd == "ispassword":
    for l, b, n in nodes():
        if "EditText" in n.get("class","") and sys.argv[2] in (n.get("content-desc") or ""):
            want = sys.argv[3]
            got = n.get("password")
            print(("PASS" if got == want else "FAIL") + f": {sys.argv[2]} password={got} (expected {want})"); break
elif cmd == "texts":
    print([l for l, b, n in nodes() if l.strip()])
elif cmd == "shot":
    open(os.path.join(SHOTS, f"{sys.argv[2]}.png"), "wb").write(adb("exec-out", "screencap", "-p", binary=True)); print("shot", sys.argv[2])
elif cmd == "type":
    adb("shell", "input", "text", sys.argv[2].replace(" ", "%s")); print("typed")
elif cmd == "pushphoto":  # pushphoto <name.png> [w] [h]: writes a test PNG (no Pillow needed), copies it to Pictures and indexes it
    import struct, zlib
    name = sys.argv[2]; w = int(sys.argv[3]) if len(sys.argv) > 3 else 1200; h = int(sys.argv[4]) if len(sys.argv) > 4 else 900
    rows = b"".join(b"\x00" + bytes(c for x in range(w) for c in ((x * 255 // w), (y * 255 // h), 160)) for y in range(h))
    chunk = lambda t, d: struct.pack(">I", len(d)) + t + d + struct.pack(">I", zlib.crc32(t + d) & 0xffffffff)
    png = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", w, h, 8, 2, 0, 0, 0)) + chunk(b"IDAT", zlib.compress(rows, 6)) + chunk(b"IEND", b"")
    local = os.path.join(SHOTS, name); open(local, "wb").write(png)
    adb("push", local, f"/sdcard/Pictures/{name}")
    adb("shell", "content", "call", "--uri", "content://media", "--method", "scan_volume", "--arg", "external_primary")
    print(f"pushed {name} ({w}x{h}, {len(png)} bytes)")
elif cmd == "key":
    adb("shell", "input", "keyevent", sys.argv[2])
elif cmd == "clear":  # select-all + delete in focused field
    adb("shell", "input", "keyevent", "KEYCODE_MOVE_END"); adb("shell", "input", "keyevent", "--longpress", *["67"]*1)
    for _ in range(40): adb("shell", "input", "keyevent", "67")
