# -*- coding: utf-8 -*-
"""Independent check of D:\temp-fix manifest windows checkout alternates. Read-only."""
import json
import hashlib
from pathlib import Path
from collections import Counter

ROOT = Path(r"D:\xinWuLin")
PKG = Path(r"D:\temp-fix")
OUT = ROOT / ".workbuddy" / "_probe" / "tempfix_manifest_check.txt"

def sha256(b):
    return hashlib.sha256(b).hexdigest()

def gitblob(b):
    return hashlib.sha1(b"blob " + str(len(b)).encode() + b"\0" + b).hexdigest()

def ident(b):
    return {"exists": True, "bytes": len(b), "sha256": sha256(b), "gitBlob": gitblob(b)}

def main():
    man = json.loads((PKG / "CUMULATIVE_MANIFEST.json").read_text(encoding="utf-8"))
    out = []
    def p(s=""):
        out.append(s)

    meta = man.get("windowsCheckoutCompatibility")
    p("== windowsCheckoutCompatibility metadata ==")
    if meta:
        for k, v in meta.items():
            if isinstance(v, (str, int)):
                p("  %s = %s" % (k, v))
            else:
                p("  %s = <%s>" % (k, type(v).__name__))
    else:
        p("  MISSING")
    p("")

    file_alts = Counter()
    req_alts = Counter()
    files_with_alts = 0
    req_with_alts = 0
    for e in man["files"]:
        alts = e.get("windowsCheckoutAlternates", [])
        if alts:
            files_with_alts += 1
        for a in alts:
            file_alts[a["state"]] += 1
    for e in man.get("requiredBaselineFiles", []):
        alts = e.get("windowsCheckoutAlternates", [])
        if alts:
            req_with_alts += 1
        for a in alts:
            req_alts[a["state"]] += 1
    p("files: %d entries with alternates; by state: %s" % (files_with_alts, dict(file_alts)))
    p("required: %d entries with alternates; by state: %s" % (req_with_alts, dict(req_alts)))
    p("")

    samples = [
        "README.md",
        "client/Business/BusinessMain.cs",
        "client/Business/AdventureCreationController.cs",
        "client/SkillVisual/QA/LuohanUnityVisualAcceptance.tscn",
        "server-business/Online/BusinessServer.cs",
        "tests/StarterStory/Program.cs",
    ]
    by_path = {e["path"]: e for e in man["files"]}

    def verify_entry(e, s, tag):
        p("== [%s] %s ==" % (tag, s))
        for k in ("bytes", "sha256", "gitBlob"):
            p("  final.%-7s = %s" % (k, e.get(k)))
        for st in ("delivered1104", "delivered1063", "delivered973", "stable785", "main1961"):
            v = e.get(st)
            if v is None:
                p("  %-13s = (absent field)" % st)
            elif isinstance(v, dict):
                p("  %-13s = exists=%s bytes=%s sha=%s blob=%s" % (
                    st, v.get("exists"), v.get("bytes"),
                    (v.get("sha256") or "")[:12], (v.get("gitBlob") or "")[:12]))
            else:
                p("  %-13s = %r" % (st, v))
        alts = e.get("windowsCheckoutAlternates", [])
        p("  alternates: %d" % len(alts))
        disk = ROOT / s
        di = li = None
        if disk.is_file():
            d = disk.read_bytes()
            di = ident(d)
            li = ident(d.replace(b"\r\n", b"\n"))
            p("  disk          bytes=%d sha=%s blob=%s" % (di["bytes"], di["sha256"][:12], di["gitBlob"][:12]))
            p("  disk lfified  bytes=%d sha=%s blob=%s" % (li["bytes"], li["sha256"][:12], li["gitBlob"][:12]))
        else:
            p("  disk: MISSING")
        for a in alts:
            src = a["source"]
            chk = a["checkout"]
            src_vs = "source==lfified" if (li and src == li) else "source!=lfified"
            chk_vs = "checkout==disk" if (di and chk == di) else "checkout!=disk"
            # recompute the pure LF->CRLF transform from lfified disk for full independence
            if li:
                d = (ROOT / s).read_bytes()
                crlf = d.replace(b"\r\n", b"\n").replace(b"\n", b"\r\n")
                ci = ident(crlf)
                transform_ok = "lf->crlf(disk-lfified)==checkout" if ci == chk else "transform mismatch"
            else:
                transform_ok = "n/a"
            p("  alt[%s]: %s | %s | %s" % (a["state"], src_vs, chk_vs, transform_ok))
        p("")

    for s in samples:
        e = by_path.get(s)
        if e is None:
            p("== %s : NOT in manifest.files ==" % s)
            p("")
            continue
        verify_entry(e, s, "payload")

    # some required samples with alternates
    reqs = [e for e in man.get("requiredBaselineFiles", []) if e.get("windowsCheckoutAlternates")]
    p("required samples with alternates (first 8):")
    for e in reqs[:8]:
        verify_entry(e, e["path"], "required")

    # sanity: any required WITHOUT alternates that we previously flagged as CRLF conflict?
    # cross-check against old preflight conflict list
    try:
        txt = (ROOT / ".workbuddy" / "_probe" / "preflight.txt").read_text(encoding="utf-8-sig")
        old = json.loads("\n".join(l for l in txt.splitlines() if not l.startswith("EXITCODE=")))
        old_req_conf = [c["path"] for c in old["conflicts"] if c["reason"].startswith("required")]
        req_by_path = {e["path"]: e for e in man.get("requiredBaselineFiles", [])}
        no_alt = [x for x in old_req_conf if not req_by_path.get(x, {}).get("windowsCheckoutAlternates")]
        p("")
        p("old required conflicts: %d; of these WITHOUT new alternates: %d" % (len(old_req_conf), len(no_alt)))
        for x in no_alt[:20]:
            p("  NO-ALT: %s" % x)
        old_file_conf = [c["path"] for c in old["conflicts"] if c["reason"] == "unknown local value"]
        fbp = {e["path"]: e for e in man["files"]}
        no_alt2 = [x for x in old_file_conf if not fbp.get(x, {}).get("windowsCheckoutAlternates")]
        p("old payload conflicts: %d; of these WITHOUT new alternates: %d" % (len(old_file_conf), len(no_alt2)))
        for x in no_alt2[:20]:
            p("  NO-ALT: %s" % x)
    except Exception as err:
        p("cross-check vs old preflight failed: %r" % err)

    OUT.write_text("\n".join(out), encoding="utf-8")
    print("written", OUT)

if __name__ == "__main__":
    main()
