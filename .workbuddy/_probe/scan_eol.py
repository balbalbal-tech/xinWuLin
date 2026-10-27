# -*- coding: utf-8 -*-
"""Deep scan: are conflicts pure CRLF/LF differences? Read-only."""
import json
import hashlib
import subprocess
from pathlib import Path

ROOT = Path(r"D:\xinWuLin")
PROBE = ROOT / ".workbuddy" / "_probe"

def sha1_blob(data):
    return hashlib.sha1(b"blob " + str(len(data)).encode() + b"\0" + data).hexdigest()

def git(args, binary=False):
    r = subprocess.run(["git", "-C", str(ROOT)] + args, capture_output=True)
    return r.stdout if binary else r.stdout.decode("utf-8", errors="replace")

def main():
    out = []
    def p(s=""):
        out.append(s)

    txt = (PROBE / "preflight.txt").read_text(encoding="utf-8-sig")
    pre = json.loads("\n".join(l for l in txt.splitlines() if not l.startswith("EXITCODE=")))
    conflicts = {c["path"] for c in pre["conflicts"]}

    p("== GIT EOL CONFIG ==")
    for k in ("core.autocrlf", "core.eol", "core.safecrlf", "core.quotepath"):
        v = git(["config", "--get", k]).strip()
        p("  %s = %s" % (k, v or "(unset)"))
    ga = ROOT / ".gitattributes"
    p("  .gitattributes exists: %s" % ga.exists())
    if ga.exists():
        p("  ---- .gitattributes ----")
        for line in ga.read_text(encoding="utf-8", errors="replace").splitlines():
            p("  " + line)
        p("  ------------------------")
    p("")

    man = json.loads(Path(r"D:\temp\CUMULATIVE_MANIFEST.json").read_text(encoding="utf-8"))

    def scan(entries, label, expected_of):
        stats = {"conf_crlf": 0, "conf_lf": 0, "conf_bin": 0, "conf_missing": 0,
                 "ok_crlf": 0, "ok_lf": 0, "ok_bin": 0, "ok_missing": 0}
        lfify_ok, lfify_tested = 0, 0
        lfify_fail = []
        crlf_ok_samples = []
        for e in entries:
            rel = e["path"]
            pf = ROOT / rel
            in_conf = rel in conflicts
            if not pf.is_file():
                stats[("conf_missing" if in_conf else "ok_missing")] += 1
                continue
            d = pf.read_bytes()
            is_bin = b"\0" in d
            has_crlf = b"\r\n" in d
            if is_bin:
                k = "bin"
            elif has_crlf:
                k = "crlf"
            else:
                k = "lf"
            stats[("conf_" if in_conf else "ok_") + k] += 1
            if not in_conf and k == "crlf" and len(crlf_ok_samples) < 10:
                crlf_ok_samples.append(rel)
            if in_conf and not is_bin:
                lfify_tested += 1
                h = sha1_blob(d.replace(b"\r\n", b"\n"))
                # also raw
                hr = sha1_blob(d)
                if hr == expected_of(e):
                    # raw already matches (shouldn't happen for conflicts)
                    lfify_ok += 1
                    continue
                if h == expected_of(e):
                    lfify_ok += 1
                else:
                    lfify_fail.append((rel, hr[:10], h[:10], expected_of(e)[:10]))
        p("== SCAN: %s (n=%d) ==" % (label, len(entries)))
        p("  conflicts: crlf=%d lf=%d bin=%d missing=%d" % (
            stats["conf_crlf"], stats["conf_lf"], stats["conf_bin"], stats["conf_missing"]))
        p("  matched  : crlf=%d lf=%d bin=%d missing=%d" % (
            stats["ok_crlf"], stats["ok_lf"], stats["ok_bin"], stats["ok_missing"]))
        p("  lf-normalization test on conflicting text files: %d/%d matched expected blob" % (
            lfify_ok, lfify_tested))
        if lfify_fail:
            p("  lfify FAILURES (raw-10 / lf-10 / expect-10):")
            for r, hr, hl, ex in lfify_fail[:20]:
                p("    %s  %s / %s / %s" % (r, hr, hl, ex))
        if crlf_ok_samples:
            p("  sample of MATCHED but CRLF-on-disk files:")
            for r in crlf_ok_samples:
                p("    %s" % r)
        p("")

    # For payload files the expected baseline: find which candidate the raw file matched before.
    # For the lfify test we only need "does lfify(disk) equal ANY baseline blob recorded for this entry".
    def exp_any(e):
        cands = []
        for k in ("main1961", "stable785", "delivered973", "delivered1063", "delivered1104"):
            v = e.get(k)
            if isinstance(v, dict) and v.get("gitBlob"):
                cands.append(v["gitBlob"])
        if e.get("gitBlob"):
            cands.append(e["gitBlob"])
        return cands

    def exp_first(e):
        cands = exp_any(e)
        return cands[0] if cands else ""

    # payload scan with "match any" semantics
    stats = {"conf_crlf": 0, "conf_lf": 0, "conf_bin": 0, "conf_missing": 0,
             "ok_crlf": 0, "ok_lf": 0, "ok_bin": 0, "ok_missing": 0}
    lfify_ok, lfify_tested = 0, 0
    lfify_fail = []
    crlf_ok_samples = []
    for e in man["files"]:
        rel = e["path"]
        pf = ROOT / rel
        in_conf = rel in conflicts
        if not pf.is_file():
            stats[("conf_missing" if in_conf else "ok_missing")] += 1
            continue
        d = pf.read_bytes()
        is_bin = b"\0" in d
        has_crlf = b"\r\n" in d
        if is_bin:
            k = "bin"
        elif has_crlf:
            k = "crlf"
        else:
            k = "lf"
        stats[("conf_" if in_conf else "ok_") + k] += 1
        if not in_conf and k == "crlf" and len(crlf_ok_samples) < 10:
            crlf_ok_samples.append(rel)
        if in_conf and not is_bin:
            lfify_tested += 1
            h = sha1_blob(d.replace(b"\r\n", b"\n"))
            hr = sha1_blob(d)
            cands = exp_any(e)
            if hr in cands or h in cands:
                lfify_ok += 1
            else:
                lfify_fail.append((rel, hr[:10], h[:10], ",".join(c[:10] for c in cands[:3])))
    p("== SCAN: payload files (n=%d) ==" % len(man["files"]))
    p("  conflicts: crlf=%d lf=%d bin=%d missing=%d" % (
        stats["conf_crlf"], stats["conf_lf"], stats["conf_bin"], stats["conf_missing"]))
    p("  matched  : crlf=%d lf=%d bin=%d missing=%d" % (
        stats["ok_crlf"], stats["ok_lf"], stats["ok_bin"], stats["ok_missing"]))
    p("  lf-normalization test on conflicting text files: %d/%d matched a baseline blob" % (
        lfify_ok, lfify_tested))
    if lfify_fail:
        p("  lfify FAILURES (raw-10 / lf-10 / expected-candidates):")
        for r, hr, hl, ex in lfify_fail[:30]:
            p("    %s  %s / %s / %s" % (r, hr, hl, ex))
    if crlf_ok_samples:
        p("  sample of MATCHED but CRLF-on-disk files:")
        for r in crlf_ok_samples:
            p("    %s" % r)
    p("")

    # required scan
    req = man.get("requiredBaselineFiles", [])
    def req_exp(e):
        return e.get("gitBlob") or ""
    stats = {"conf_crlf": 0, "conf_lf": 0, "conf_bin": 0, "conf_missing": 0,
             "ok_crlf": 0, "ok_lf": 0, "ok_bin": 0, "ok_missing": 0}
    lfify_ok, lfify_tested = 0, 0
    lfify_fail = []
    crlf_ok_samples = []
    raw_ok = 0
    for e in req:
        rel = e["path"]
        pf = ROOT / rel
        in_conf = rel in conflicts
        if not pf.is_file():
            stats[("conf_missing" if in_conf else "ok_missing")] += 1
            continue
        d = pf.read_bytes()
        is_bin = b"\0" in d
        has_crlf = b"\r\n" in d
        if is_bin:
            k = "bin"
        elif has_crlf:
            k = "crlf"
        else:
            k = "lf"
        stats[("conf_" if in_conf else "ok_") + k] += 1
        if not in_conf and k == "crlf" and len(crlf_ok_samples) < 10:
            crlf_ok_samples.append(rel)
        if in_conf and not is_bin:
            lfify_tested += 1
            h = sha1_blob(d.replace(b"\r\n", b"\n"))
            hr = sha1_blob(d)
            ex = req_exp(e)
            if hr == ex:
                raw_ok += 1
                lfify_ok += 1
            elif h == ex:
                lfify_ok += 1
            else:
                lfify_fail.append((rel, hr[:10], h[:10], ex[:10]))
    p("== SCAN: required baseline files (n=%d) ==" % len(req))
    p("  conflicts: crlf=%d lf=%d bin=%d missing=%d" % (
        stats["conf_crlf"], stats["conf_lf"], stats["conf_bin"], stats["conf_missing"]))
    p("  matched  : crlf=%d lf=%d bin=%d missing=%d" % (
        stats["ok_crlf"], stats["ok_lf"], stats["ok_bin"], stats["ok_missing"]))
    p("  lf-normalization test on conflicting text files: %d/%d matched expected blob (raw_ok=%d)" % (
        lfify_ok, lfify_tested, raw_ok))
    if lfify_fail:
        p("  lfify FAILURES:")
        for r, hr, hl, ex in lfify_fail[:30]:
            p("    %s  %s / %s / %s" % (r, hr, hl, ex))
    if crlf_ok_samples:
        p("  sample of MATCHED but CRLF-on-disk files:")
        for r in crlf_ok_samples:
            p("    %s" % r)
    p("")

    PROBE.joinpath("conflict_scan.txt").write_text("\n".join(out), encoding="utf-8")
    print("written conflict_scan.txt")

if __name__ == "__main__":
    main()
