# -*- coding: utf-8 -*-
"""Diagnose the LegacyWarehouseForm.json check failure. Read-only."""
import sys
import json
import hashlib
import subprocess
from pathlib import Path

sys.path.insert(0, r"D:\xinWuLin\tools")

ROOT = Path(r"D:\xinWuLin")
SRC = Path(r"D:\temp-fix\source-audit\ordinary-storage-ui-20261008\source")
CUR = ROOT / "client/assets/ui/source/LegacyWarehouseForm.json"
PAY = Path(r"D:\temp-fix\payload\client\assets\ui\source\LegacyWarehouseForm.json")
OUT = ROOT / ".workbuddy" / "_probe" / "warehouse_diag.txt"

def main():
    out = []
    def p(s=""):
        out.append(str(s))

    import convert_warehouse_ui as cw
    data = cw.convert(SRC.resolve(), ROOT.resolve())
    encoded = (json.dumps(data, ensure_ascii=False, separators=(',', ':')) + '\n').encode()
    cur = CUR.read_bytes() if CUR.is_file() else None

    p("generated: %d bytes sha=%s" % (len(encoded), hashlib.sha256(encoded).hexdigest()))
    if cur is not None:
        p("current  : %d bytes sha=%s" % (len(cur), hashlib.sha256(cur).hexdigest()))
        p("byte-equal: %s" % (encoded == cur))
    else:
        p("current: MISSING")

    if PAY.is_file():
        pj = PAY.read_bytes()
        p("payload  : %d bytes sha=%s" % (len(pj), hashlib.sha256(pj).hexdigest()))
        if cur is not None:
            p("payload == current: %s" % (pj == cur))
        p("payload == generated: %s" % (pj == encoded))
    else:
        p("payload json: NOT PRESENT in package")

    if cur is not None:
        n = min(len(encoded), len(cur))
        found = False
        for i in range(n):
            if encoded[i] != cur[i]:
                p("")
                p("first byte diff at offset %d" % i)
                p("gen: %r" % encoded[max(0, i - 80):i + 240])
                p("cur: %r" % cur[max(0, i - 80):i + 240])
                found = True
                break
        if not found and len(encoded) != len(cur):
            p("prefix equal up to %d; tail of longer side:" % n)
            if len(encoded) > len(cur):
                p("gen tail: %r" % encoded[n:n + 300])
            else:
                p("cur tail: %r" % cur[n:n + 300])

    # semantic comparison
    try:
        g = json.loads(encoded)
        c = json.loads(cur)
        p("")
        p("semantic equal: %s" % (g == c))
        if g != c:
            def flat(o, prefix=""):
                if isinstance(o, dict):
                    for k in sorted(o):
                        yield from flat(o[k], prefix + "/" + str(k))
                elif isinstance(o, list):
                    for idx, v in enumerate(o):
                        yield from flat(v, prefix + "[%d]" % idx)
                else:
                    yield (prefix, repr(o))
            gf = dict(flat(g))
            cf = dict(flat(c))
            keys = set(gf) | set(cf)
            diffs = [k for k in sorted(keys) if gf.get(k) != cf.get(k)]
            p("semantic diffs: %d" % len(diffs))
            for k in diffs[:60]:
                p("  %s" % k)
                p("    gen: %s" % str(gf.get(k, "(missing)"))[:160])
                p("    cur: %s" % str(cf.get(k, "(missing)"))[:160])
    except Exception as e:
        p("json parse error: %r" % e)

    r = subprocess.run(["git", "-C", str(ROOT), "status", "--porcelain", "--",
                        "client/assets/ui/source/LegacyWarehouseForm.json"], capture_output=True)
    p("")
    p("git status of json: %s" % (r.stdout.decode().strip() or "(no change)"))
    r2 = subprocess.run(["git", "-C", str(ROOT), "log", "--oneline", "-3", "--",
                         "client/assets/ui/source/LegacyWarehouseForm.json"], capture_output=True)
    p("git log:")
    p(r2.stdout.decode("utf-8", errors="replace"))

    OUT.write_text("\n".join(out), encoding="utf-8")
    print("written", OUT)

if __name__ == "__main__":
    main()
