# -*- coding: utf-8 -*-
"""Quick stats: the 1046 'missing' payload files + HEAD hash. Read-only."""
import json
import subprocess
from pathlib import Path
from collections import Counter

ROOT = Path(r"D:\xinWuLin")
PROBE = ROOT / ".workbuddy" / "_probe"

def main():
    txt = (PROBE / "preflight.txt").read_text(encoding="utf-8-sig")
    pre = json.loads("\n".join(l for l in txt.splitlines() if not l.startswith("EXITCODE=")))
    conflicts = {c["path"] for c in pre["conflicts"]}
    man = json.loads(Path(r"D:\temp\CUMULATIVE_MANIFEST.json").read_text(encoding="utf-8"))

    out = []
    def p(s=""):
        out.append(s)

    r = subprocess.run(["git", "-C", str(ROOT), "rev-parse", "HEAD"], capture_output=True)
    p("HEAD full hash: %s" % r.stdout.decode().strip())
    p("README claims baseline: 1961fd433e99ada95a0215d9f5e63dc72e88d398")
    p()

    missing = []
    existing = []
    for e in man["files"]:
        rel = e["path"]
        if rel in conflicts:
            continue
        if (ROOT / rel).is_file():
            existing.append(rel)
        else:
            missing.append(rel)

    p("non-conflict payload: existing on disk=%d, missing on disk=%d" % (len(existing), len(missing)))
    p()
    p("== missing: top-level dir distribution ==")
    c1 = Counter(m.split("/")[0] for m in missing)
    for k, v in c1.most_common():
        p("  %5d  %s" % (v, k))
    p()
    p("== missing: second-level distribution ==")
    c2 = Counter("/".join(m.split("/")[:2]) for m in missing)
    for k, v in c2.most_common(50):
        p("  %5d  %s" % (v, k))
    p()
    p("== missing: first 40 samples ==")
    for m in missing[:40]:
        p("  " + m)
    p()
    p("== existing: all (non-conflict) ==")
    for m in existing:
        p("  " + m)

    PROBE.joinpath("missing_stats.txt").write_text("\n".join(out), encoding="utf-8")
    print("written missing_stats.txt")

if __name__ == "__main__":
    main()
