# -*- coding: utf-8 -*-
"""Analyze overlay preflight conflicts vs git HEAD. Read-only."""
import json
import subprocess
from pathlib import Path
from collections import Counter

ROOT = Path(r"D:\xinWuLin")
PROBE = ROOT / ".workbuddy" / "_probe"
OUT = PROBE / "conflict_analysis.txt"

def main():
    lines_out = []
    def p(s=""):
        lines_out.append(s)

    txt = (PROBE / "preflight.txt").read_text(encoding="utf-8-sig")
    json_text = "\n".join(l for l in txt.splitlines() if not l.startswith("EXITCODE="))
    pre = json.loads(json_text)
    conflicts = pre["conflicts"]

    p("== SUMMARY ==")
    p("status=%s payload=%s required=%s alreadyFinal=%s wouldWrite=%s" % (
        pre["status"], pre["payloadFiles"], pre["requiredBaselineFiles"],
        pre["alreadyFinal"], pre["wouldWrite"]))
    p("conflicts total=%d" % len(conflicts))
    for reason, n in Counter(c["reason"] for c in conflicts).items():
        p("  %s: %d" % (reason, n))
    p("")

    man = json.loads(Path(r"D:\temp\CUMULATIVE_MANIFEST.json").read_text(encoding="utf-8"))
    files_by_path = {e["path"]: e for e in man["files"]}
    req_by_path = {e["path"]: e for e in man.get("requiredBaselineFiles", [])}

    res = subprocess.run(["git", "-C", str(ROOT), "ls-tree", "-r", "-z", "HEAD"],
                         capture_output=True, check=True)
    head_blob = {}
    for e in res.stdout.split(b"\0"):
        if not e:
            continue
        meta, path = e.split(b"\t", 1)
        head_blob[path.decode("utf-8")] = meta.split()[2].decode("ascii")
    p("HEAD tracked files: %d" % len(head_blob))
    p("")

    def has_objects(blobs):
        blobs = sorted(set(b for b in blobs if b))
        if not blobs:
            return {}
        inp = ("\n".join(blobs) + "\n").encode()
        r = subprocess.run(["git", "-C", str(ROOT), "cat-file", "--batch-check"],
                           input=inp, capture_output=True)
        d = {}
        for line in r.stdout.decode().splitlines():
            parts = line.split()
            if len(parts) >= 2:
                d[parts[0]] = parts[1]
        return d

    def ident_short(i):
        if i is None:
            return "-"
        if not i.get("exists"):
            return "absent"
        sha = i.get("sha256") or ""
        blob = i.get("gitBlob") or "-"
        return "%sB sha=%s blob=%s" % (i.get("bytes"), sha[:10], blob[:10])

    cand = []
    for c in conflicts:
        path = c["path"]
        if c["reason"] == "unknown local value":
            e = files_by_path.get(path, {})
            for k in ("main1961", "stable785", "delivered973", "delivered1063", "delivered1104"):
                v = e.get(k)
                if isinstance(v, dict) and v.get("gitBlob"):
                    cand.append(v["gitBlob"])
            if e.get("gitBlob"):
                cand.append(e["gitBlob"])
        else:
            e = req_by_path.get(path, {})
            if e.get("gitBlob"):
                cand.append(e["gitBlob"])
    existence = has_objects(cand)

    head_eq = 0
    head_missing = []
    details = []
    for c in conflicts:
        path = c["path"]
        act = c["actual"]
        act_blob = act.get("gitBlob")
        hb = head_blob.get(path)
        tag = "U" if c["reason"] == "unknown local value" else "R"
        rows = ["[%s] %s" % (tag, path)]
        rows.append("    actual : %s" % ident_short(act))
        rows.append("    HEAD   : blob=%s" % (hb or "NOT-IN-HEAD"))
        if hb and act_blob and hb == act_blob:
            head_eq += 1
        if hb is None:
            head_missing.append(path)
        if tag == "U":
            e = files_by_path.get(path, {})
            rows.append("    final  : %s" % ident_short({
                "exists": True, "bytes": e.get("bytes"),
                "sha256": e.get("sha256", ""), "gitBlob": e.get("gitBlob", "")}))
            for k in ("main1961", "stable785", "delivered973", "delivered1063", "delivered1104"):
                v = e.get(k)
                if isinstance(v, dict):
                    rows.append("    %-13s: %s  odb=%s" % (k, ident_short(v),
                                existence.get(v.get("gitBlob", ""), "?")))
        else:
            e = req_by_path.get(path, {})
            rows.append("    expect : %s  odb=%s" % (ident_short({
                "exists": True, "bytes": e.get("bytes"),
                "sha256": e.get("sha256", ""), "gitBlob": e.get("gitBlob", "")}),
                existence.get(e.get("gitBlob", ""), "?")))
        details.append("\n".join(rows))

    p("rows: conflicts whose ACTUAL blob == HEAD blob: %d / %d" % (head_eq, len(conflicts)))
    p("conflict paths NOT tracked in HEAD: %d" % len(head_missing))
    if head_missing:
        p("  " + "\n  ".join(head_missing[:20]))
    p("")
    p("== DETAIL (first 30) ==")
    p("\n".join(details[:30]))
    p("")
    p("== FULL LIST ==")
    for c in conflicts:
        p("%s | %s" % (c["reason"], c["path"]))

    OUT.write_text("\n".join(lines_out), encoding="utf-8")
    print("written to", OUT)

if __name__ == "__main__":
    main()
