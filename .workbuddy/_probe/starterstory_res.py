# -*- coding: utf-8 -*-
"""Compare StarterStory Resources: disk vs payload. Read-only."""
import json
import hashlib
from pathlib import Path

ROOT = Path(r"D:\xinWuLin")
PAY = Path(r"D:\temp-fix\payload")
REL = "server-business/Online/StarterStory/Resources"
OUT = ROOT / ".workbuddy" / "_probe" / "starterstory_res.txt"

def eol(d):
    crlf = d.count(b"\r\n")
    lf = d.count(b"\n") - crlf
    return "crlf=%d lf=%d" % (crlf, lf)

def main():
    out = []
    def p(s=""):
        out.append(str(s))

    disk_dir = ROOT / REL
    pay_dir = PAY / REL
    files = sorted(f for f in disk_dir.rglob("*") if f.is_file()) if disk_dir.is_dir() else []
    p("disk files under Resources: %d" % len(files))
    p("")
    mismatches = []
    for f in files:
        rel = f.relative_to(disk_dir).as_posix()
        d = f.read_bytes()
        pf = pay_dir / rel
        pchars = None
        if pf.is_file():
            pb = pf.read_bytes()
            same = pb == d
            pchars = len(pb)
        else:
            same = None
        line = "%-70s disk=%7d %s" % (rel, len(d), eol(d))
        if pchars is not None:
            line += " | payload=%d same=%s" % (pchars, same)
        else:
            line += " | payload=(absent)"
        p(line)
        if same is not True:
            mismatches.append(rel)
    p("")
    p("mismatches vs payload: %d" % len(mismatches))
    for m in mismatches:
        p("  MISMATCH: %s" % m)

    # expected lengths from code: manifest.json=3878, first-slice-source-contract.json=13324
    for name, exp in (("manifest.json", 3878), ("first-slice-source-contract.json", 13324)):
        f = disk_dir / name
        if f.is_file():
            d = f.read_bytes()
            p("")
            p("%s: disk=%d expected=%d match=%s %s" % (name, len(d), exp, len(d) == exp, eol(d)))
            p("  sha256=%s" % hashlib.sha256(d).hexdigest())

    # also: is this tree in the payload list at all / tracked / new?
    import subprocess
    r = subprocess.run(["git", "-C", str(ROOT), "status", "--porcelain", "--", REL],
                       capture_output=True)
    p("")
    p("git status of Resources dir:")
    p(r.stdout.decode("utf-8", errors="replace") or "(clean / tracked-no-change)")
    r2 = subprocess.run(["git", "-C", str(ROOT), "ls-files", "--", REL], capture_output=True)
    tracked = r2.stdout.decode("utf-8", errors="replace").splitlines()
    p("tracked files in dir: %d" % len(tracked))
    for t in tracked[:30]:
        p("  T: %s" % t)

    OUT.write_text("\n".join(out), encoding="utf-8")
    print("written", OUT)

if __name__ == "__main__":
    main()
