# -*- coding: utf-8 -*-
"""Post-apply verification samples. Read-only."""
import json
import hashlib
from pathlib import Path
from collections import Counter

ROOT = Path(r"D:\xinWuLin")
PROBE = ROOT / ".workbuddy" / "_probe"
PKG = Path(r"D:\temp-fix")
BACKUP = ROOT / ".cumulative-source-backup-20261008T052652Z-00e75475"

def sha256(b):
    return hashlib.sha256(b).hexdigest()

def eol_info(d):
    crlf = d.count(b"\r\n")
    lf = d.count(b"\n") - crlf
    return "crlf=%d lf=%d" % (crlf, lf)

def main():
    out = []
    def p(s=""):
        out.append(s)

    # 1) tscn (the previously disputed file)
    tscn = ROOT / "client/SkillVisual/QA/LuohanUnityVisualAcceptance.tscn"
    d = tscn.read_bytes()
    p("== tscn after apply ==")
    p("  %dB sha=%s %s" % (len(d), sha256(d)[:16], eol_info(d)))
    for line in d.decode("utf-8").splitlines():
        p("  | " + line)
    p("")

    # 2) README.md
    rd = (ROOT / "README.md").read_bytes()
    p("== README.md ==")
    p("  %dB sha=%s %s  (final expected 11126B sha 842b299e2e)" % (len(rd), sha256(rd)[:16], eol_info(rd)))
    p("")

    # 3) samples: new files vs payload; updated file vs payload
    p("== samples vs payload ==")
    samples = [
        "client/Business/ActiveSkillEnvelope.cs",
        "server-business/Online/StarterStory/StarterStoryService.cs",
        "docs/active-skill/gs35-source/original/script/skill/少林武僧/罗汉拳.lua",
        "deliverables/filter-r3/final-source-ssim.log",
        "client/Business/BusinessMain.cs",  # updated file
    ]
    for s in samples:
        t = ROOT / s
        pl = PKG / "payload" / s
        if not t.is_file():
            p("  MISSING: %s" % s)
            continue
        td = t.read_bytes()
        ok = pl.is_file() and td == pl.read_bytes()
        p("  %-70s %dB payload-equal=%s %s" % (s, len(td), ok, eol_info(td)[:24]))
    p("")

    # 4) untouched required file sample (should keep CRLF as-is)
    p("== untouched required samples ==")
    for s in ["client/Business/Business.tscn", "client/Business/StationView.cs"]:
        t = ROOT / s
        if t.is_file():
            d = t.read_bytes()
            p("  %-50s %dB %s" % (s, len(d), eol_info(d)))
    p("")

    # 5) new file distribution by extension
    plan = json.loads((BACKUP / "PLAN.json").read_text(encoding="utf-8"))
    new_files = [it["path"] for it in plan if not it["before"]["exists"]]
    ext = Counter(Path(f).suffix.lower() for f in new_files)
    p("== new files by extension (top 40) ==")
    for k, v in ext.most_common(40):
        p("  %-12s %d" % (k or "(none)", v))
    p("")

    sensitive_ext = (".png", ".jpg", ".jpeg", ".gif", ".zip", ".log", ".db", ".pak", ".sav", ".key", ".pem", ".pfx", ".cer", ".crt", ".token", ".secret")
    sensitive = [f for f in new_files if Path(f).suffix.lower() in sensitive_ext]
    p("== sensitive-type new files: %d ==" % len(sensitive))
    sc = Counter(Path(f).suffix.lower() for f in sensitive)
    p("  " + json.dumps(dict(sc), ensure_ascii=False))
    for f in sensitive[:50]:
        p("   %s" % f)

    OUT = PROBE / "verify_apply.txt"
    OUT.write_text("\n".join(out), encoding="utf-8")
    print("written", OUT)

if __name__ == "__main__":
    main()
