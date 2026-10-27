# -*- coding: utf-8 -*-
"""Final classification of conflicts + tscn diff. Read-only."""
import json
import hashlib
import subprocess
from pathlib import Path

ROOT = Path(r"D:\xinWuLin")
PROBE = ROOT / ".workbuddy" / "_probe"

def sha1_blob(data):
    return hashlib.sha1(b"blob " + str(len(data)).encode() + b"\0" + data).hexdigest()

def git_raw(args):
    r = subprocess.run(["git", "-C", str(ROOT)] + args, capture_output=True)
    return r.stdout if r.returncode == 0 else None

def main():
    out = []
    def p(s=""):
        out.append(s)

    txt = (PROBE / "preflight.txt").read_text(encoding="utf-8-sig")
    pre = json.loads("\n".join(l for l in txt.splitlines() if not l.startswith("EXITCODE=")))
    conflicts = {c["path"]: c for c in pre["conflicts"]}

    man = json.loads(Path(r"D:\temp\CUMULATIVE_MANIFEST.json").read_text(encoding="utf-8"))
    files_by_path = {e["path"]: e for e in man["files"]}

    # ---- classify the 68 'unknown local value' conflicts ----
    order = ["final", "delivered1104", "delivered1063", "delivered973", "stable785", "main1961"]
    rows = []
    hist = {}
    odd = []
    for c in pre["conflicts"]:
        if c["reason"] != "unknown local value":
            continue
        rel = c["path"]
        e = files_by_path.get(rel, {})
        d = (ROOT / rel).read_bytes()
        lfified = d.replace(b"\r\n", b"\n")
        h = sha1_blob(lfified)
        cands = {"final": e}
        for k in ("delivered1104", "delivered1063", "delivered973", "stable785", "main1961"):
            v = e.get(k)
            if isinstance(v, dict):
                cands[k] = v
        matched = None
        for k in order:
            v = cands.get(k)
            if isinstance(v, dict) and v.get("gitBlob") and v["gitBlob"] == h:
                matched = k
                break
        hist[matched or "NONE"] = hist.get(matched or "NONE", 0) + 1
        rows.append((rel, matched, len(d), len(lfified)))
        if matched is None:
            odd.append(rel)

    p("== 68 'unknown local value' conflicts: which baseline does the LF-normalized disk match? ==")
    for k in order + ["NONE"]:
        if hist.get(k):
            p("  %-14s: %d" % (k, hist[k]))
    p("")
    p("== detail ==")
    for rel, matched, rawlen, lflen in rows:
        p("  %-60s -> %s  (disk %dB, lf %dB)" % (rel, matched, rawlen, lflen))
    p("")

    # ---- tscn deep dive ----
    rel = "client/SkillVisual/QA/LuohanUnityVisualAcceptance.tscn"
    e = files_by_path.get(rel, {})
    disk = (ROOT / rel).read_bytes()
    lfified = disk.replace(b"\r\n", b"\n")
    p("== tscn deep dive: %s ==" % rel)
    p("  disk bytes=%d crlf=%d lf=%d" % (len(disk), disk.count(b"\r\n"), disk.count(b"\n") - disk.count(b"\r\n")))
    p("  disk lf-normalized sha1blob = %s" % sha1_blob(lfified))
    p("")
    for k in ("main1961", "stable785", "delivered973", "delivered1063", "delivered1104"):
        v = e.get(k)
        if isinstance(v, dict):
            p("  %s: %s" % (k, json.dumps(v, ensure_ascii=False)))
        else:
            p("  %s: %s" % (k, v))
    p("  final: bytes=%s sha=%s blob=%s" % (e.get("bytes"), e.get("sha256"), e.get("gitBlob")))
    p("")
    # fetch the expected delivered blob (may be missing from odb; check)
    exp_blob = None
    for k in ("delivered1104", "delivered1063", "delivered973"):
        v = e.get(k)
        if isinstance(v, dict) and v.get("gitBlob"):
            exp_blob = v["gitBlob"]
            break
    p("  expected delivered blob: %s" % exp_blob)
    exp_data = git_raw(["cat-file", "blob", exp_blob]) if exp_blob else None
    if exp_data is not None:
        p("  expected blob present in odb: yes, %dB" % len(exp_data))
        p("  ---- expected (delivered) content ----")
        for line in exp_data.decode("utf-8", errors="replace").splitlines():
            p("  | " + line)
    else:
        p("  expected blob NOT in local odb (cannot diff locally)")
    p("")
    # payload copy of the file
    pay = Path(r"D:\temp\payload") / rel
    if pay.is_file():
        pd = pay.read_bytes()
        p("  payload copy: %dB sha1blob=%s" % (len(pd), sha1_blob(pd)))
        p("  payload == expected blob: %s" % (sha1_blob(pd) == exp_blob))
        p("  ---- payload content ----")
        for line in pd.decode("utf-8", errors="replace").splitlines():
            p("  | " + line)
    p("")
    p("  ---- current disk (lf-normalized) content ----")
    for line in lfified.decode("utf-8", errors="replace").splitlines():
        p("  | " + line)
    p("")

    # ---- also check: was this tscn in HEAD? and which commit introduced it ----
    hb = git_raw(["rev-parse", "HEAD:%s" % rel])
    p("  HEAD blob: %s" % (hb.decode().strip() if hb else "N/A"))
    log = git_raw(["log", "--oneline", "--follow", "-5", "--", rel])
    p("  git log --follow (last 5):")
    if log:
        for line in log.decode("utf-8", errors="replace").splitlines():
            p("    " + line)

    PROBE.joinpath("conflict_classify.txt").write_text("\n".join(out), encoding="utf-8")
    print("written conflict_classify.txt")

if __name__ == "__main__":
    main()
